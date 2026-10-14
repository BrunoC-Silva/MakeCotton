using MakeCotton.Data;
using Npgsql;
using NpgsqlTypes;

namespace Make_Cotton
{
    /// <summary>
    /// Todo o acesso ao banco referente aos relatórios de inconformidade/devolução.
    /// Somente grava o que o usuário envia (parâmetros), nunca concatena SQL.
    /// </summary>
    internal static class RelatorioRepository
    {
        private const string ColunasSelect =
            "a.id, a.produtor, a.tipo, a.data_pqab, a.hora_pqab, a.fardo_inicial, a.fardo_final, " +
            "a.resumo_divergencia, a.criado_em, a.atualizado_em, COUNT(i.id) AS total_imagens";

        private const string DeTabela =
            "FROM recebimento_amostras a LEFT JOIN recebimento_imagens i ON i.recebimento_id = a.id";

        // ---------- leitura de tipos "chatos" ----------

        private static DateTime? LerData(NpgsqlDataReader r, int i)
        {
            if (r.IsDBNull(i)) return null;
            return r.GetValue(i) switch
            {
                DateOnly d => d.ToDateTime(TimeOnly.MinValue),
                DateTime dt => dt,
                _ => Convert.ToDateTime(r.GetValue(i)),
            };
        }

        private static TimeSpan? LerHora(NpgsqlDataReader r, int i)
        {
            if (r.IsDBNull(i)) return null;
            return r.GetValue(i) switch
            {
                TimeSpan ts => ts,
                TimeOnly t => t.ToTimeSpan(),
                DateTime dt => dt.TimeOfDay,
                _ => TimeSpan.Parse(r.GetValue(i).ToString()!),
            };
        }

        private static string LerTexto(NpgsqlDataReader r, int i)
            => r.IsDBNull(i) ? string.Empty : r.GetString(i);

        private static RelatorioRegistro LerRegistro(NpgsqlDataReader r) => new()
        {
            Id = r.GetInt32(0),
            Produtor = LerTexto(r, 1),
            Tipo = r.IsDBNull(2) ? RelatorioTipo.Inconformidade : r.GetString(2),
            Data = LerData(r, 3),
            Hora = LerHora(r, 4),
            FardoInicial = LerTexto(r, 5),
            FardoFinal = LerTexto(r, 6),
            Resumo = LerTexto(r, 7),
            CriadoEm = r.IsDBNull(8) ? null : r.GetDateTime(8),
            AtualizadoEm = r.IsDBNull(9) ? null : r.GetDateTime(9),
            TotalImagens = Convert.ToInt32(r.GetValue(10)),
        };

        // ---------- escrita ----------

        public static async Task<int> InserirAsync(RelatorioRegistro r, IReadOnlyList<ImagemAnexo> imagens)
        {
            await using var conn = await DatabaseHelper.GetConnectionAsync().ConfigureAwait(false);
            await using var tx = await conn.BeginTransactionAsync().ConfigureAwait(false);
            try
            {
                int id;
                await using (var cmd = new NpgsqlCommand(
                    "INSERT INTO recebimento_amostras " +
                    "(produtor, data_pqab, hora_pqab, fardo_inicial, fardo_final, modo, resumo_divergencia, tipo) " +
                    "VALUES (@produtor, @data::date, @hora::time, @fi, @ff, 'INCONFORME', @resumo, @tipo) RETURNING id;",
                    conn, tx))
                {
                    cmd.Parameters.AddWithValue("produtor", r.Produtor.Trim());
                    cmd.Parameters.AddWithValue("data", (object?)TextoData(r.Data) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("hora", (object?)TextoHora(r.Hora) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("fi", r.FardoInicial.Trim());
                    cmd.Parameters.AddWithValue("ff", r.FardoFinal.Trim());
                    cmd.Parameters.AddWithValue("resumo", r.Resumo.Trim());
                    cmd.Parameters.AddWithValue("tipo", r.Tipo);
                    id = Convert.ToInt32(await cmd.ExecuteScalarAsync().ConfigureAwait(false));
                }

                int ordem = 0;
                foreach (var imagem in imagens)
                {
                    await InserirImagemCoreAsync(conn, tx, id, imagem, ordem++).ConfigureAwait(false);
                }

                await tx.CommitAsync().ConfigureAwait(false);
                return id;
            }
            catch
            {
                await tx.RollbackAsync().ConfigureAwait(false);
                throw;
            }
        }

        public static async Task AtualizarAsync(RelatorioRegistro r, IReadOnlyList<int> imagensRemovidas,
                                                IReadOnlyList<ImagemAnexo> imagensNovas)
        {
            await using var conn = await DatabaseHelper.GetConnectionAsync().ConfigureAwait(false);
            await using var tx = await conn.BeginTransactionAsync().ConfigureAwait(false);
            try
            {
                await using (var cmd = new NpgsqlCommand(
                    "UPDATE recebimento_amostras SET produtor=@produtor, data_pqab=@data::date, hora_pqab=@hora::time, " +
                    "fardo_inicial=@fi, fardo_final=@ff, resumo_divergencia=@resumo, tipo=@tipo, atualizado_em=now() " +
                    "WHERE id=@id;", conn, tx))
                {
                    cmd.Parameters.AddWithValue("produtor", r.Produtor.Trim());
                    cmd.Parameters.AddWithValue("data", (object?)TextoData(r.Data) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("hora", (object?)TextoHora(r.Hora) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("fi", r.FardoInicial.Trim());
                    cmd.Parameters.AddWithValue("ff", r.FardoFinal.Trim());
                    cmd.Parameters.AddWithValue("resumo", r.Resumo.Trim());
                    cmd.Parameters.AddWithValue("tipo", r.Tipo);
                    cmd.Parameters.AddWithValue("id", r.Id);
                    await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                }

                if (imagensRemovidas.Count > 0)
                {
                    await using var cmd = new NpgsqlCommand(
                        "DELETE FROM recebimento_imagens WHERE recebimento_id=@id AND id = ANY(@ids);", conn, tx);
                    cmd.Parameters.AddWithValue("id", r.Id);
                    var p = cmd.Parameters.Add("ids", NpgsqlDbType.Array | NpgsqlDbType.Integer);
                    p.Value = imagensRemovidas.ToArray();
                    await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
                }

                int ordem = 0;
                await using (var cmd = new NpgsqlCommand(
                    "SELECT COALESCE(MAX(ordem), -1) FROM recebimento_imagens WHERE recebimento_id=@id;", conn, tx))
                {
                    cmd.Parameters.AddWithValue("id", r.Id);
                    var valor = await cmd.ExecuteScalarAsync().ConfigureAwait(false);
                    if (valor != null && valor != DBNull.Value)
                        ordem = Convert.ToInt32(valor) + 1;
                }

                foreach (var imagem in imagensNovas)
                {
                    await InserirImagemCoreAsync(conn, tx, r.Id, imagem, ordem++).ConfigureAwait(false);
                }

                await tx.CommitAsync().ConfigureAwait(false);
            }
            catch
            {
                await tx.RollbackAsync().ConfigureAwait(false);
                throw;
            }
        }

        public static async Task ExcluirAsync(int id)
        {
            // ON DELETE CASCADE na tabela de imagens apaga os anexos junto.
            await using var conn = await DatabaseHelper.GetConnectionAsync().ConfigureAwait(false);
            await using var cmd = new NpgsqlCommand("DELETE FROM recebimento_amostras WHERE id=@id;", conn);
            cmd.Parameters.AddWithValue("id", id);
            await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        private static async Task InserirImagemCoreAsync(NpgsqlConnection conn, NpgsqlTransaction tx,
                                                        int recebimentoId, ImagemAnexo imagem, int ordem)
        {
            await using var cmd = new NpgsqlCommand(
                "INSERT INTO recebimento_imagens (recebimento_id, nome, content_type, tamanho, ordem, conteudo) " +
                "VALUES (@rid, @nome, @ct, @tam, @ordem, @conteudo);", conn, tx);
            cmd.Parameters.AddWithValue("rid", recebimentoId);
            cmd.Parameters.AddWithValue("nome", imagem.Nome);
            cmd.Parameters.AddWithValue("ct", imagem.ContentType);
            cmd.Parameters.AddWithValue("tam", imagem.Dados.Length);
            cmd.Parameters.AddWithValue("ordem", ordem);
            var conteudo = cmd.Parameters.Add("conteudo", NpgsqlDbType.Bytea);
            conteudo.Value = imagem.Dados;
            await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        // ---------- consulta ----------

        public static async Task<List<RelatorioRegistro>> ListarAsync(string? filtro = null, string? tipo = null)
        {
            var condicoes = new List<string>();
            if (!string.IsNullOrWhiteSpace(filtro))
                condicoes.Add("(a.produtor ILIKE @filtro OR COALESCE(a.resumo_divergencia, '') ILIKE @filtro)");
            if (!string.IsNullOrWhiteSpace(tipo))
                condicoes.Add("a.tipo = @tipo");

            string where = condicoes.Count > 0 ? "WHERE " + string.Join(" AND ", condicoes) : "";
            string sql = $"SELECT {ColunasSelect} {DeTabela} {where} GROUP BY a.id ORDER BY a.criado_em DESC NULLS LAST, a.id DESC;";

            var lista = new List<RelatorioRegistro>();
            await using var conn = await DatabaseHelper.GetConnectionAsync().ConfigureAwait(false);
            await using var cmd = new NpgsqlCommand(sql, conn);
            if (!string.IsNullOrWhiteSpace(filtro))
                cmd.Parameters.AddWithValue("filtro", "%" + filtro.Trim() + "%");
            if (!string.IsNullOrWhiteSpace(tipo))
                cmd.Parameters.AddWithValue("tipo", tipo);

            await using var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
                lista.Add(LerRegistro(reader));
            return lista;
        }

        public static async Task<RelatorioRegistro?> ObterAsync(int id)
        {
            await using var conn = await DatabaseHelper.GetConnectionAsync().ConfigureAwait(false);
            await using var cmd = new NpgsqlCommand(
                $"SELECT {ColunasSelect} {DeTabela} WHERE a.id = @id GROUP BY a.id;", conn);
            cmd.Parameters.AddWithValue("id", id);
            await using var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false);
            return await reader.ReadAsync().ConfigureAwait(false) ? LerRegistro(reader) : null;
        }

        public static async Task<List<ImagemRegistro>> ListarImagensAsync(int recebimentoId)
        {
            var lista = new List<ImagemRegistro>();
            await using var conn = await DatabaseHelper.GetConnectionAsync().ConfigureAwait(false);
            await using var cmd = new NpgsqlCommand(
                "SELECT id, nome, content_type, ordem, conteudo FROM recebimento_imagens " +
                "WHERE recebimento_id=@id ORDER BY ordem, id;", conn);
            cmd.Parameters.AddWithValue("id", recebimentoId);
            await using var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false);
            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                lista.Add(new ImagemRegistro
                {
                    Id = reader.GetInt32(0),
                    Nome = LerTexto(reader, 1),
                    ContentType = LerTexto(reader, 2),
                    Ordem = reader.IsDBNull(3) ? 0 : reader.GetInt32(3),
                    Dados = reader.IsDBNull(4) ? Array.Empty<byte>() : reader.GetFieldValue<byte[]>(4),
                });
            }
            return lista;
        }

        public static async Task<(int inconformidades, int devolucoes, int total)> ContarRegistrosAsync()
        {
            await using var conn = await DatabaseHelper.GetConnectionAsync().ConfigureAwait(false);
            await using var cmd = new NpgsqlCommand(
                "SELECT " +
                "COUNT(*) FILTER (WHERE tipo = 'INCONFORMIDADE'), " +
                "COUNT(*) FILTER (WHERE tipo = 'DEVOLUCAO'), " +
                "COUNT(*) FROM recebimento_amostras;", conn);
            await using var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false);
            if (await reader.ReadAsync().ConfigureAwait(false))
                return (Convert.ToInt32(reader.GetValue(0)),
                        Convert.ToInt32(reader.GetValue(1)),
                        Convert.ToInt32(reader.GetValue(2)));
            return (0, 0, 0);
        }

        // ---------- formatação de data/hora para o Postgres ----------

        private static string? TextoData(DateTime? data)
            => data?.Date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);

        private static string? TextoHora(TimeSpan? hora)
            => hora?.ToString(@"hh\:mm\:ss", System.Globalization.CultureInfo.InvariantCulture);
    }
}
