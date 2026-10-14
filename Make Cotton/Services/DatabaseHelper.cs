using Npgsql;
using System.IO;
using System.Text.Json;

namespace MakeCotton.Data
{
    /// <summary>
    /// Ponto único de acesso ao Postgres (Neon) do Make Cotton.
    /// A connection string vem do appsettings.local.json — nunca fica
    /// hardcoded aqui, e esse arquivo fica fora do Git (veja .gitignore).
    /// <para>
    /// Todos os métodos de I/O são assíncronos (<c>*Async</c>) para não travar
    /// a thread de UI enquanto o banco (que fica remoto, na região sa-east-1)
    /// responde. As versões síncronas foram mantidas apenas onde faz sentido
    /// como conveniência interna.
    /// </para>
    /// </summary>
    public static class DatabaseHelper
    {
        private static string? _connectionString;

        private static string ConnectionString
        {
            get
            {
                _connectionString ??= CarregarConnectionString();
                return _connectionString;
            }
        }

        private static string CarregarConnectionString()
        {
            // Procura o appsettings.local.json na pasta onde o .exe está rodando.
            string caminho = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "appsettings.local.json");

            if (!File.Exists(caminho))
                throw new FileNotFoundException(
                    "appsettings.local.json não encontrado. Crie esse arquivo na raiz do projeto " +
                    "com a connection string do Neon, e marque 'Copy to Output Directory' = 'Copy if newer' " +
                    "nas propriedades do arquivo (Visual Studio > clique no arquivo > Properties).");

            string json = File.ReadAllText(caminho);
            using var doc = JsonDocument.Parse(json);
            return doc.RootElement.GetProperty("ConnectionString").GetString()
                   ?? throw new InvalidOperationException(
                       "A propriedade 'ConnectionString' do appsettings.local.json está vazia.");
        }

        /// <summary>Abre uma nova conexão de forma síncrona (conveniência interna).</summary>
        public static NpgsqlConnection GetConnection()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        /// <summary>Abre uma nova conexão sem bloquear a thread de UI.</summary>
        public static async Task<NpgsqlConnection> GetConnectionAsync()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            await conn.OpenAsync().ConfigureAwait(false);
            return conn;
        }

        public static async Task CadastrarUsuarioAsync(string usuario, string senha)
        {
            string hash = BCrypt.Net.BCrypt.HashPassword(senha);

            await using var conn = await GetConnectionAsync().ConfigureAwait(false);
            await using var cmd = new NpgsqlCommand(
                "INSERT INTO usuarios (usuario, senha_hash) VALUES (@usuario, @hash);", conn);
            cmd.Parameters.AddWithValue("usuario", usuario);
            cmd.Parameters.AddWithValue("hash", hash);
            await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        /// <summary>
        /// Valida as credenciais no banco. Retorna <c>ok = true</c> e o nível de acesso
        /// quando o login é válido; <c>(false, null)</c> caso contrário.
        /// </summary>
        public static async Task<(bool ok, string? nivelAcesso)> ValidarLoginAsync(string usuario, string senha)
        {
            await using var conn = await GetConnectionAsync().ConfigureAwait(false);
            await using var cmd = new NpgsqlCommand(
                "SELECT senha_hash, nivel_acesso FROM usuarios WHERE usuario = @usuario;", conn);
            cmd.Parameters.AddWithValue("usuario", usuario);

            await using var reader = await cmd.ExecuteReaderAsync().ConfigureAwait(false);
            if (!await reader.ReadAsync().ConfigureAwait(false)) return (false, null); // usuário não existe

            string hashSalvo = reader.GetString(0);
            if (!BCrypt.Net.BCrypt.Verify(senha, hashSalvo)) return (false, null);

            return (true, reader.GetString(1));
        }

        /// <summary>Testa se a conexão com o Neon está funcionando.</summary>
        public static async Task<(bool ok, string mensagem)> TestConnectionAsync()
        {
            try
            {
                await using var conn = await GetConnectionAsync().ConfigureAwait(false);
                await using var cmd = new NpgsqlCommand("SELECT version();", conn);
                var versao = (await cmd.ExecuteScalarAsync().ConfigureAwait(false))?.ToString();
                return (true, $"Conectado com sucesso.\n{versao}");
            }
            catch (Exception ex)
            {
                return (false, $"Falha ao conectar: {ex.Message}");
            }
        }

        // Exemplo simples de INSERT parametrizado (evita SQL injection).
        public static async Task InserirFardoAsync(string os, string maquina)
        {
            await using var conn = await GetConnectionAsync().ConfigureAwait(false);
            await using var cmd = new NpgsqlCommand(
                "INSERT INTO fardos (os, maquina, criado_em) VALUES (@os, @maquina, now());",
                conn);
            cmd.Parameters.AddWithValue("os", os);
            cmd.Parameters.AddWithValue("maquina", maquina);
            await cmd.ExecuteNonQueryAsync().ConfigureAwait(false);
        }
    }
}
