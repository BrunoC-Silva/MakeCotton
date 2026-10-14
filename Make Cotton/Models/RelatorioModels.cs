using System;

namespace Make_Cotton
{
    /// <summary>Tipos possíveis de um registro de relatório.</summary>
    public static class RelatorioTipo
    {
        public const string Inconformidade = "INCONFORMIDADE";
        public const string Devolucao = "DEVOLUCAO";

        public static string Rotulo(string tipo)
            => tipo == Devolucao ? "Devolução" : "Inconformidade";
    }

    /// <summary>Um registro de inconformidade/devolução (linha de recebimento_amostras).</summary>
    public sealed class RelatorioRegistro
    {
        public int Id { get; set; }
        public string Produtor { get; set; } = "";
        public string Tipo { get; set; } = RelatorioTipo.Inconformidade;
        public DateTime? Data { get; set; }
        public TimeSpan? Hora { get; set; }
        public string FardoInicial { get; set; } = "";
        public string FardoFinal { get; set; } = "";
        public string Resumo { get; set; } = "";
        public DateTime? CriadoEm { get; set; }
        public DateTime? AtualizadoEm { get; set; }
        public int TotalImagens { get; set; }

        public string TipoRotulo => RelatorioTipo.Rotulo(Tipo);
        public bool EhDevolucao => Tipo == RelatorioTipo.Devolucao;

        public string DataTexto => Data?.ToString("dd/MM/yyyy") ?? "—";
        public string HoraTexto => Hora.HasValue ? Hora.Value.ToString(@"hh\:mm") : "—";
        public string RegistradoTexto => CriadoEm?.ToString("dd/MM/yyyy HH:mm") ?? "—";

        public string FardosTexto
            => string.IsNullOrWhiteSpace(FardoInicial) && string.IsNullOrWhiteSpace(FardoFinal)
                ? "—"
                : $"{Mostrar(FardoInicial)} → {Mostrar(FardoFinal)}";

        private static string Mostrar(string valor)
            => string.IsNullOrWhiteSpace(valor) ? "?" : valor.Trim();
    }

    /// <summary>Imagem ainda não gravada (vinda do disco, já preparada/otimizada).</summary>
    public sealed class ImagemAnexo
    {
        public string Nome { get; set; } = "imagem";
        public string ContentType { get; set; } = "image/jpeg";
        public byte[] Dados { get; set; } = Array.Empty<byte>();
        public int Ordem { get; set; }
    }

    /// <summary>Imagem já gravada no banco.</summary>
    public sealed class ImagemRegistro
    {
        public int Id { get; set; }
        public string Nome { get; set; } = "imagem";
        public string ContentType { get; set; } = "image/jpeg";
        public byte[] Dados { get; set; } = Array.Empty<byte>();
        public int Ordem { get; set; }
    }
}
