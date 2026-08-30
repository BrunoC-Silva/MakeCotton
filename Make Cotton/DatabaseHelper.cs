using Npgsql;
using Org.BouncyCastle.Crypto.Generators;
using System;
using System.IO;
using System.Text.Json;
using BCrypt.Net;

namespace MakeCotton.Data
{
    /// <summary>
    /// Ponto único de acesso ao Postgres (Neon) do Make Cotton.
    /// A connection string vem do appsettings.local.json — nunca fica
    /// hardcoded aqui, e esse arquivo fica fora do Git (veja .gitignore).
    /// </summary>
    public static class DatabaseHelper
    {
        public static void CadastrarUsuario(string usuario, string senha)
        {
            string hash = BCrypt.Net.BCrypt.HashPassword(senha);

            using var conn = DatabaseHelper.GetConnection();
            using var cmd = new NpgsqlCommand(
                "INSERT INTO usuarios (usuario, senha_hash) VALUES (@usuario, @hash);", conn);
            cmd.Parameters.AddWithValue("usuario", usuario);
            cmd.Parameters.AddWithValue("hash", hash);
            cmd.ExecuteNonQuery();
        }

        public static bool ValidarLogin(string usuario, string senha, out string nivelAcesso)
        {
            nivelAcesso = null;
            using var conn = DatabaseHelper.GetConnection();
            using var cmd = new NpgsqlCommand(
                "SELECT senha_hash, nivel_acesso FROM usuarios WHERE usuario = @usuario;", conn);
            cmd.Parameters.AddWithValue("usuario", usuario);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read()) return false; // usuário não existe

            string hashSalvo = reader.GetString(0);
            if (!BCrypt.Net.BCrypt.Verify(senha, hashSalvo)) return false;

            nivelAcesso = reader.GetString(1);
            return true;
        }

        private static string _connectionString;

        private static string ConnectionString
        {
            get
            {
                if (_connectionString == null)
                    _connectionString = CarregarConnectionString();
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
            return doc.RootElement.GetProperty("ConnectionString").GetString();
        }

        public static NpgsqlConnection GetConnection()
        {
            var conn = new NpgsqlConnection(ConnectionString);
            conn.Open();
            return conn;
        }

        /// <summary>Testa se a conexão com o Neon está funcionando.</summary>
        public static bool TestConnection(out string mensagem)
        {
            try
            {
                using var conn = GetConnection();
                using var cmd = new NpgsqlCommand("SELECT version();", conn);
                var versao = cmd.ExecuteScalar()?.ToString();
                mensagem = $"Conectado com sucesso.\n{versao}";
                return true;
            }
            catch (Exception ex)
            {
                mensagem = $"Falha ao conectar: {ex.Message}";
                return false;
            }
        }

        // Exemplo simples de INSERT parametrizado (evita SQL injection).
        public static void InserirFardo(string os, string maquina)
        {
            using var conn = GetConnection();
            using var cmd = new NpgsqlCommand(
                "INSERT INTO fardos (os, maquina, criado_em) VALUES (@os, @maquina, now());",
                conn);
            cmd.Parameters.AddWithValue("os", os);
            cmd.Parameters.AddWithValue("maquina", maquina);
            cmd.ExecuteNonQuery();
        }
    }
}
