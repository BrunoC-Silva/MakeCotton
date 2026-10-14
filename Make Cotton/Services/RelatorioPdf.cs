using PdfSharp;
using PdfSharp.Drawing;
using PdfSharp.Fonts;
using PdfSharp.Pdf;

namespace Make_Cotton
{
    /// <summary>
    /// Gera o PDF de um registro já enviado, incluindo as imagens anexadas.
    /// Usa o PDFsharp (licença MIT), sem dependências nativas.
    /// </summary>
    internal static class RelatorioPdf
    {
        private const double LarguraPagina = 595.28;  // A4 retrato
        private const double AlturaPagina = 841.89;
        private const double Margem = 42;
        private const double FaixaTopoAltura = 74;

        private static bool _resolverPronto;

        private static void GarantirResolver()
        {
            if (_resolverPronto) return;
            GlobalFontSettings.FontResolver = new ResolvedorFontesWindows();
            _resolverPronto = true;
        }

        public static void Gerar(string destino, RelatorioRegistro registro, IReadOnlyList<ImagemRegistro> imagens)
        {
            GarantirResolver();
            using var documento = new PdfDocument();
            documento.Info.Title = $"{registro.TipoRotulo} #{registro.Id:D4} — {registro.Produtor}";
            documento.Info.Author = "Make Cotton";
            documento.Info.Creator = $"Make Cotton {TextFormat.versaoMake}";

            var pintor = new Pintor(documento, registro.TipoRotulo.ToUpperInvariant(), $"Nº {registro.Id:D4}");
            var streams = new List<MemoryStream>();
            try
            {
                pintor.Iniciar();
                DesenharIdentificacao(pintor, registro);
                DesenharResumo(pintor, registro);
                DesenharImagens(pintor, imagens, streams);
                pintor.Finalizar();
                documento.Save(destino);
            }
            finally
            {
                foreach (var s in streams) s.Dispose();
            }
        }

        // ---------------- blocos de conteúdo ----------------

        private static void DesenharIdentificacao(Pintor p, RelatorioRegistro r)
        {
            p.PrecisarDe(150);
            p.Secao("IDENTIFICAÇÃO");

            p.Rotulo("PRODUTOR");
            p.Valor(r.Produtor);

            double larguraColuna = (p.Largura - 24) / 3;
            double topo = p.Y;

            p.RotuloNaLinha("DATA", topo, 0, larguraColuna);
            p.RotuloNaLinha("HORA", topo, 1, larguraColuna);
            p.RotuloNaLinha("TIPO", topo, 2, larguraColuna);
            topo += 15;
            p.ValorNaLinha(r.Data?.ToString("dd/MM/yyyy") ?? "—", topo, 0, larguraColuna);
            p.ValorNaLinha(r.Hora?.ToString(@"hh\:mm") ?? "—", topo, 1, larguraColuna);
            p.ValorNaLinha(r.TipoRotulo, topo, 2, larguraColuna);
            p.Y = topo + 30;

            p.Rotulo("FARDOS");
            p.Valor($"Inicial: {(string.IsNullOrWhiteSpace(r.FardoInicial) ? "—" : r.FardoInicial)}     " +
                    $"Final: {(string.IsNullOrWhiteSpace(r.FardoFinal) ? "—" : r.FardoFinal)}");

            p.Rotulo("REGISTRADO EM");
            string registrado = r.CriadoEm?.ToString("dd/MM/yyyy 'às' HH:mm") ?? "—";
            if (r.AtualizadoEm.HasValue)
                registrado += $"   (editado em {r.AtualizadoEm.Value:dd/MM/yyyy HH:mm})";
            p.Valor(registrado);
            p.Y += 6;
        }

        private static void DesenharResumo(Pintor p, RelatorioRegistro r)
        {
            p.PrecisarDe(90);
            p.Secao("RESUMO");

            double alturaTexto = p.MedirAlturas(r.Resumo, p.FonteValor, p.Largura - 28);
            double altura = Math.Max(54, alturaTexto + 24);

            p.PrecisarDe(altura + 10);
            var caixa = new XRect(Margem, p.Y, p.Largura, altura);
            p.Preencher(caixa, Cores.FundoSuave);
            p.Contornar(caixa, Cores.Linha);
            p.TextoQuebrado(r.Resumo, p.FonteValor, Cores.Tinta, Margem + 14, p.Largura - 28, p.Y + 12);
            p.Y += altura + 16;
        }

        private static void DesenharImagens(Pintor p, IReadOnlyList<ImagemRegistro> imagens, List<MemoryStream> streams)
        {
            p.PrecisarDe(70);
            p.Secao($"IMAGENS ANEXADAS ({imagens.Count})");

            if (imagens.Count == 0)
            {
                p.Texto("Nenhuma imagem anexada a este registro.", p.FontePequena, Cores.Suave, Margem, p.Y);
                p.Y += 22;
                return;
            }

            int indice = 1;
            foreach (var imagem in imagens)
            {
                try
                {
                    var stream = new MemoryStream(imagem.Dados);
                    streams.Add(stream);
                    using var ximage = XImage.FromStream(stream);

                    double escala = Math.Min(p.Largura / ximage.PixelWidth, (AlturaPagina - 220) / ximage.PixelHeight);
                    if (escala > 1) escala = 1;
                    double largura = ximage.PixelWidth * escala;
                    double altura = ximage.PixelHeight * escala;

                    p.PrecisarDe(altura + 42);
                    p.Texto($"#{indice}  {imagem.Nome}", p.FonteRotulo, Cores.Suave, Margem, p.Y);
                    p.Y += 15;

                    var retangulo = new XRect(Margem, p.Y, largura, altura);
                    p.DesenharImagem(ximage, retangulo);
                    p.Contornar(retangulo, Cores.Linha);
                    p.Y += altura + 22;
                }
                catch
                {
                    p.Texto($"#{indice}  (não foi possível exibir esta imagem)", p.FontePequena, Cores.Perigo, Margem, p.Y);
                    p.Y += 20;
                }
                indice++;
            }
        }

        // ---------------- desenho ----------------

        private static class Cores
        {
            public static readonly XColor Navy = XColor.FromArgb(15, 29, 51);
            public static readonly XColor Navy2 = XColor.FromArgb(22, 41, 74);
            public static readonly XColor Tinta = XColor.FromArgb(29, 42, 61);
            public static readonly XColor Suave = XColor.FromArgb(110, 126, 150);
            public static readonly XColor Linha = XColor.FromArgb(214, 223, 236);
            public static readonly XColor FundoSuave = XColor.FromArgb(246, 249, 253);
            public static readonly XColor Perigo = XColor.FromArgb(190, 42, 60);
            public static readonly XColor Branco = XColor.FromArgb(255, 255, 255);
        }

        private sealed class Pintor
        {
            private readonly PdfDocument _documento;
            private readonly string _tituloRelatorio;
            private readonly string _numero;
            private readonly List<PdfPage> _paginas = new();
            private XGraphics? _gfx;

            public readonly XFont FonteTitulo = new("Segoe UI", 16, XFontStyleEx.Bold);
            public readonly XFont FonteSecao = new("Segoe UI", 11, XFontStyleEx.Bold);
            public readonly XFont FonteRotulo = new("Segoe UI", 8, XFontStyleEx.Bold);
            public readonly XFont FonteValor = new("Segoe UI", 10.5, XFontStyleEx.Regular);
            public readonly XFont FontePequena = new("Segoe UI", 8.5, XFontStyleEx.Regular);
            public readonly XFont FonteMarca = new("Segoe UI", 10, XFontStyleEx.Bold);

            public double Y;

            public Pintor(PdfDocument documento, string tituloRelatorio, string numero)
            {
                _documento = documento;
                _tituloRelatorio = tituloRelatorio;
                _numero = numero;
            }

            public double Largura => LarguraPagina - Margem * 2;

            public void Iniciar() => NovaPagina();

            private XGraphics G => _gfx ?? throw new InvalidOperationException("Página não iniciada.");

            private void NovaPagina()
            {
                _gfx?.Dispose();
                var pagina = _documento.AddPage();
                pagina.Size = PageSize.A4;
                _paginas.Add(pagina);
                _gfx = XGraphics.FromPdfPage(pagina);
                DesenharFaixaTopo();
                Y = FaixaTopoAltura + 34;
            }

            private void DesenharFaixaTopo()
            {
                G.DrawRectangle(new XSolidBrush(Cores.Navy), new XRect(0, 0, LarguraPagina, FaixaTopoAltura));
                G.DrawRectangle(new XSolidBrush(Cores.Navy2),
                    new XRect(0, FaixaTopoAltura - 4, LarguraPagina, 4));

                G.DrawString("MAKE COTTON", FonteMarca, new XSolidBrush(Cores.Branco), Margem, 16);
                G.DrawString(_tituloRelatorio, FonteTitulo, new XSolidBrush(Cores.Branco), Margem, 33);

                var pincel = new XSolidBrush(Cores.Branco);
                var tamanho = G.MeasureString(_numero, FonteTitulo);
                G.DrawString(_numero, FonteTitulo, pincel, LarguraPagina - Margem - tamanho.Width, 33);
            }

            public void Finalizar()
            {
                _gfx?.Dispose();
                _gfx = null;

                int total = _paginas.Count;
                for (int i = 0; i < total; i++)
                {
                    using var g = XGraphics.FromPdfPage(_paginas[i]);
                    double baseY = AlturaPagina - 34;
                    g.DrawLine(new XPen(Cores.Linha, 0.8), Margem, baseY - 12, LarguraPagina - Margem, baseY - 12);
                    g.DrawString($"Gerado em {DateTime.Now:dd/MM/yyyy HH:mm}   •   Make Cotton {TextFormat.versaoMake}",
                        FontePequena, new XSolidBrush(Cores.Suave), Margem, baseY);
                    string rodape = $"Página {i + 1} de {total}";
                    var largura = g.MeasureString(rodape, FontePequena);
                    g.DrawString(rodape, FontePequena, new XSolidBrush(Cores.Suave),
                        LarguraPagina - Margem - largura.Width, baseY);
                }
            }

            public void PrecisarDe(double altura)
            {
                if (Y + altura > AlturaPagina - Margem - 12)
                    NovaPagina();
            }

            public void Secao(string texto)
            {
                PrecisarDe(34);
                G.DrawRectangle(new XSolidBrush(Cores.Navy2), new XRect(Margem, Y + 4, 4, 16));
                G.DrawString(texto, FonteSecao, new XSolidBrush(Cores.Navy2), Margem + 12, Y + 2);
                Y += 28;
            }

            public void Rotulo(string texto)
            {
                PrecisarDe(30);
                G.DrawString(texto, FonteRotulo, new XSolidBrush(Cores.Suave), Margem, Y);
                Y += 14;
            }

            public void Valor(string texto)
            {
                PrecisarDe(24);
                G.DrawString(texto, FonteValor, new XSolidBrush(Cores.Tinta), Margem, Y);
                Y += 24;
            }

            public void RotuloNaLinha(string texto, double topo, int coluna, double larguraColuna)
                => G.DrawString(texto, FonteRotulo, new XSolidBrush(Cores.Suave), Margem + coluna * (larguraColuna + 12), topo);

            public void ValorNaLinha(string texto, double topo, int coluna, double larguraColuna)
                => G.DrawString(texto, FonteValor, new XSolidBrush(Cores.Tinta), Margem + coluna * (larguraColuna + 12), topo);

            public void Texto(string texto, XFont fonte, XColor cor, double x, double y)
                => G.DrawString(texto, fonte, new XSolidBrush(cor), x, y);

            public double MedirAlturas(string texto, XFont fonte, double largura)
            {
                double altura = 0;
                foreach (var paragrafo in (texto ?? "").Replace("\r", "").Split('\n'))
                    altura += Math.Max(1, ContarLinhas(paragrafo, fonte, largura)) * 16;
                return Math.Max(16, altura);
            }

            private int ContarLinhas(string texto, XFont fonte, double largura)
            {
                if (string.IsNullOrEmpty(texto)) return 1;
                int linhas = 1;
                double atual = 0;
                foreach (var palavra in texto.Split(' '))
                {
                    double larguraPalavra = G.MeasureString(palavra + " ", fonte).Width;
                    if (atual + larguraPalavra > largura && atual > 0)
                    {
                        linhas++;
                        atual = larguraPalavra;
                    }
                    else atual += larguraPalavra;
                }
                return linhas;
            }

            public void TextoQuebrado(string texto, XFont fonte, XColor cor, double x, double largura, double? topo = null)
            {
                if (topo.HasValue) Y = topo.Value;
                var pincel = new XSolidBrush(cor);
                foreach (var paragrafo in (texto ?? "").Replace("\r", "").Split('\n'))
                {
                    string linha = "";
                    foreach (var palavra in paragrafo.Split(' '))
                    {
                        string teste = linha.Length == 0 ? palavra : linha + " " + palavra;
                        if (G.MeasureString(teste, fonte).Width > largura && linha.Length > 0)
                        {
                            G.DrawString(linha, fonte, pincel, x, Y);
                            Y += 16;
                            linha = palavra;
                        }
                        else linha = teste;
                    }
                    G.DrawString(linha, fonte, pincel, x, Y);
                    Y += 16;
                }
            }

            public void Preencher(XRect r, XColor cor) => G.DrawRectangle(new XSolidBrush(cor), r);

            public void Contornar(XRect r, XColor cor) => G.DrawRectangle(new XPen(cor, 0.8), r);

            public void DesenharImagem(XImage imagem, XRect r) => G.DrawImage(imagem, r);
        }

        /// <summary>Resolve as fontes direto da pasta Fonts do Windows.</summary>
        private sealed class ResolvedorFontesWindows : IFontResolver
        {
            private static readonly string PastaFontes =
                Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Fonts");

            private static readonly Dictionary<string, string> Arquivos = new()
            {
                ["segoeui"] = "segoeui.ttf",
                ["segoeuib"] = "segoeuib.ttf",
                ["segoeuii"] = "segoeuii.ttf",
                ["segoeuiz"] = "segoeuiz.ttf",
                ["arial"] = "arial.ttf",
                ["arialbd"] = "arialbd.ttf",
                ["ariali"] = "ariali.ttf",
                ["arialbi"] = "arialbi.ttf",
            };

            private static readonly Dictionary<string, string> Familias = new(StringComparer.OrdinalIgnoreCase)
            {
                ["Segoe UI"] = "segoeui",
                ["Segoe UI Semibold"] = "segoeuib",
                ["Arial"] = "arial",
                ["Tahoma"] = "arial",
                ["Calibri"] = "segoeui",
            };

            public FontResolverInfo? ResolveTypeface(string familyName, bool bold, bool italic)
            {
                string baseNome = Familias.TryGetValue(familyName, out var f) ? f : "segoeui";

                if (baseNome == "segoeui")
                {
                    if (bold && italic) baseNome = "segoeuiz";
                    else if (bold) baseNome = "segoeuib";
                    else if (italic) baseNome = "segoeuii";
                }
                else if (baseNome == "arial")
                {
                    if (bold && italic) baseNome = "arialbi";
                    else if (bold) baseNome = "arialbd";
                    else if (italic) baseNome = "ariali";
                }

                return new FontResolverInfo(baseNome);
            }

            public byte[]? GetFont(string faceName)
                => Arquivos.TryGetValue(faceName, out var arquivo)
                    ? File.ReadAllBytes(Path.Combine(PastaFontes, arquivo))
                    : null;
        }
    }
}
