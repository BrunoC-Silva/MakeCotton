using MakeCotton.Data;
using Npgsql;
using System;
using System.Data;

namespace Make_Cotton
{
    internal static class RelatorioRepository
    {
        public static void InserirProdutor(string produtor, DateTime data, TimeSpan hora,
                                            string fardoInicial, string fardoFinal, string modo,
                                            string resumoDivergencia = null)
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = new NpgsqlCommand(
                "INSERT INTO recebimento_amostras (produtor, data_pqab, hora_pqab, fardo_inicial, fardo_final, modo, resumo_divergencia) " +
                "VALUES (@produtor, @data, @hora, @fi, @ff, @modoDeEnvio, @resumo);", conn);

            cmd.Parameters.AddWithValue("produtor", produtor);
            cmd.Parameters.AddWithValue("data", data.Date);
            cmd.Parameters.AddWithValue("hora", hora);
            cmd.Parameters.AddWithValue("fi", fardoInicial);
            cmd.Parameters.AddWithValue("ff", fardoFinal);
            cmd.Parameters.AddWithValue("modoDeEnvio", modo);
            cmd.Parameters.AddWithValue("resumo", (object)resumoDivergencia ?? DBNull.Value); // trata vazio/nulo

            cmd.ExecuteNonQuery();
        }

        public static DataTable BuscarProdutores()
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = new NpgsqlCommand(
                "SELECT produtor, data_pqab, hora_pqab, fardo_inicial, fardo_final, modo, resumo_divergencia, criado_em " +
                "FROM recebimento_amostras ORDER BY criado_em DESC;", conn);   // <-- passa o conn aqui

            using var adapter = new NpgsqlDataAdapter(cmd);
            var tabela = new DataTable();
            adapter.Fill(tabela);
            return tabela;
        }

        public static (int totalPqab, int totalInconforme) ContarRegistros()
        {
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = new NpgsqlCommand(
                "SELECT " +
                "COUNT(*) FILTER (WHERE modo = 'PQAB') AS total_pqab, " +
                "COUNT(*) FILTER (WHERE modo = 'INCONFORME') AS total_inconforme " +
                "FROM recebimento_amostras;", conn);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                int totalPqab = reader.GetInt32(0);
                int totalInconforme = reader.GetInt32(1);
                return (totalPqab, totalInconforme);
            }

            return (0, 0);
        }
    }

}