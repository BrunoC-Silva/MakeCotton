using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Make_Cotton.UI;

namespace Make_Cotton
{
    /// <summary>
    /// Bloco de edição de um registro de inconformidade/devolução: campos + anexo de imagens.
    /// É usado tanto para criar um registro novo (embutido na tela de Relatórios)
    /// quanto para editar um registro já enviado.
    /// </summary>
    public sealed class RelatorioEditor : UserControl
    {
        private const int MaxImagens = 12;

        private readonly CaixaCampo _cxProdutor = new("Nome do produtor");
        private readonly CaixaCampo _cxData = new("dd/mm/aaaa");
        private readonly CaixaCampo _cxHora = new("hh:mm");
        private readonly CaixaCampo _cxFardoInicial = new("Ex.: 162051");
        private readonly CaixaCampo _cxFardoFinal = new("Ex.: 162100");
        private readonly CaixaCampo _cxResumo = new("Descreva o problema: lote, máquina, o que foi encontrado...", true, 86);
        private readonly ComboModerno _cbTipo = new();

        private readonly TableLayoutPanel _grade = new();
        private readonly FlowLayoutPanel _fluxoImagens = new();
        private readonly PainelArredondado _caixaImagens = new();
        private readonly Label _lblImagens = new();
        private readonly BotaoModerno _btnAnexar = new();

        private readonly List<ImagemAnexo> _novas = new();
        private readonly List<ImagemRegistro> _existentes = new();
        private readonly List<int> _removidas = new();
        private readonly List<Image> _miniaturas = new();

        public IReadOnlyList<ImagemAnexo> NovasImagens => _novas;
        public IReadOnlyList<int> ImagensRemovidas => _removidas;
        public int TotalImagens => _novas.Count + _existentes.Count;
        public string TipoSelecionado => _cbTipo.SelectedIndex == 1 ? RelatorioTipo.Devolucao : RelatorioTipo.Inconformidade;

        public RelatorioEditor()
        {
            BackColor = Tema.Card;
            Font = Tema.F(9.75f);
            Montar();
            AtivarArrastarESoltar();
            Limpar();
        }

        // ------------------------------------------------------------------ montagem

        private void Montar()
        {
            _grade.Dock = DockStyle.Fill;
            _grade.BackColor = Tema.Card;
            _grade.ColumnCount = 4;
            _grade.RowCount = 8;
            _grade.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34f));
            _grade.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22f));
            _grade.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22f));
            _grade.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22f));
            _grade.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));   // rótulos (linha 1)
            _grade.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));   // campos  (linha 1)
            _grade.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));   // rótulos (linha 2)
            _grade.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));   // campos  (linha 2)
            _grade.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));   // rótulo resumo
            _grade.RowStyles.Add(new RowStyle(SizeType.Absolute, 86));   // resumo
            _grade.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));   // cabeçalho imagens
            _grade.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // imagens

            // linha 1
            AdicionarRotulo("PRODUTOR", 0, 0, 2);
            AdicionarRotulo("DATA", 0, 2, 1);
            AdicionarRotulo("HORA", 0, 3, 1);

            AdicionarCampo(_cxProdutor, 1, 0, 2);

            _cxData.Dock = DockStyle.Fill;
            _cxData.Margin = new Padding(0, 0, 12, 0);
            _grade.Controls.Add(_cxData, 2, 1);

            _cxHora.Dock = DockStyle.Fill;
            _cxHora.Margin = new Padding(0, 0, 0, 0);
            _grade.Controls.Add(_cxHora, 3, 1);

            // linha 2
            AdicionarRotulo("TIPO", 2, 0, 1);
            AdicionarRotulo("FARDO INICIAL", 2, 1, 1);
            AdicionarRotulo("FARDO FINAL", 2, 2, 1);

            _cbTipo.Dock = DockStyle.Fill;
            _cbTipo.Margin = new Padding(0, 0, 12, 0);
            _cbTipo.Items.AddRange(new object[] { "Inconformidade", "Devolução" });
            _grade.Controls.Add(_cbTipo, 0, 3);

            AdicionarCampo(_cxFardoInicial, 3, 1, 1);
            AdicionarCampo(_cxFardoFinal, 3, 2, 1);

            // resumo
            AdicionarRotulo("RESUMO / DESCRIÇÃO", 4, 0, 4);
            _cxResumo.Dock = DockStyle.Fill;
            _cxResumo.Margin = new Padding(0, 0, 0, 6);
            _grade.Controls.Add(_cxResumo, 0, 5);
            _grade.SetColumnSpan(_cxResumo, 4);

            // cabeçalho das imagens
            _grade.Controls.Add(CriarCabecalhoImagens(), 0, 6);
            _grade.SetColumnSpan(_grade.GetControlFromPosition(0, 6)!, 4);

            // área das imagens
            _caixaImagens.Dock = DockStyle.Fill;
            _caixaImagens.Raio = 10;
            _caixaImagens.BackColor = CorAreaImagens;
            _caixaImagens.CorFundo = CorAreaImagens;
            _caixaImagens.CorBorda = Tema.Linha;
            _caixaImagens.Padding = new Padding(10);
            _caixaImagens.Margin = new Padding(0);

            _fluxoImagens.Dock = DockStyle.Fill;
            _fluxoImagens.AutoScroll = true;
            _fluxoImagens.WrapContents = true;
            _fluxoImagens.FlowDirection = FlowDirection.LeftToRight;
            _fluxoImagens.BackColor = CorAreaImagens;
            _caixaImagens.Controls.Add(_fluxoImagens);

            _grade.Controls.Add(_caixaImagens, 0, 7);
            _grade.SetColumnSpan(_caixaImagens, 4);

            Controls.Add(_grade);
        }

        private static readonly Color CorAreaImagens = ColorTranslator.FromHtml("#F7F9FC");

        private Control CriarCabecalhoImagens()
        {
            var painel = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Card, Margin = new Padding(0, 10, 0, 0) };

            _lblImagens.AutoSize = false;
            _lblImagens.Dock = DockStyle.Left;
            _lblImagens.Width = 320;
            _lblImagens.Font = Tema.F(8f, FontStyle.Bold);
            _lblImagens.ForeColor = Tema.Suave;
            _lblImagens.TextAlign = ContentAlignment.MiddleLeft;

            _btnAnexar.Text = "+  Anexar imagens";
            _btnAnexar.Dock = DockStyle.Right;
            _btnAnexar.Width = 172;
            _btnAnexar.Height = 32;
            _btnAnexar.Raio = 8;
            _btnAnexar.Font = Tema.F(9f, FontStyle.Bold);
            _btnAnexar.CorFundoPadrao = Tema.Fantasma;
            _btnAnexar.CorFundoHover = Tema.FantasmaHover;
            _btnAnexar.CorTextoPadrao = ColorTranslator.FromHtml("#25406B");
            _btnAnexar.Click += (_, _) => EscolherImagens();

            painel.Controls.Add(_btnAnexar);
            painel.Controls.Add(_lblImagens);
            return painel;
        }

        private void AdicionarRotulo(string texto, int linha, int coluna, int abrangencia)
        {
            var rotulo = new Label
            {
                Text = texto,
                Font = Tema.F(8f, FontStyle.Bold),
                ForeColor = Tema.Suave,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                Margin = new Padding(2, 0, 12, 2),
            };
            _grade.Controls.Add(rotulo, coluna, linha);
            if (abrangencia > 1) _grade.SetColumnSpan(rotulo, abrangencia);
        }

        private void AdicionarCampo(Control campo, int linha, int coluna, int abrangencia)
        {
            campo.Dock = DockStyle.Fill;
            campo.Margin = new Padding(0, 0, 12, 0);
            _grade.Controls.Add(campo, coluna, linha);
            if (abrangencia > 1) _grade.SetColumnSpan(campo, abrangencia);
        }

        private void AtivarArrastarESoltar()
        {
            foreach (var alvo in new Control[] { this, _caixaImagens, _fluxoImagens, _grade })
            {
                alvo.AllowDrop = true;
                alvo.DragEnter += (_, e) =>
                {
                    if (e.Data?.GetDataPresent(DataFormats.FileDrop) == true)
                        e.Effect = DragDropEffects.Copy;
                };
                alvo.DragDrop += (_, e) =>
                {
                    if (e.Data?.GetData(DataFormats.FileDrop) is string[] arquivos)
                        AdicionarArquivos(arquivos.Where(EhImagem));
                };
            }
        }

        private static bool EhImagem(string caminho)
        {
            string ext = Path.GetExtension(caminho).ToLowerInvariant();
            return ext is ".png" or ".jpg" or ".jpeg" or ".bmp" or ".gif";
        }

        // ------------------------------------------------------------------ estado público

        /// <summary>Prepara o editor para um registro novo (limpa tudo e sugere data/hora atuais).</summary>
        public void Limpar()
        {
            _cxProdutor.Campo.Text = string.Empty;
            _cxData.Campo.Text = DateTime.Today.ToString("dd/MM/yyyy");
            _cxHora.Campo.Text = DateTime.Now.ToString("HH:mm");
            _cxFardoInicial.Campo.Text = string.Empty;
            _cxFardoFinal.Campo.Text = string.Empty;
            _cxResumo.Campo.Text = string.Empty;
            _cbTipo.SelectedIndex = 0;

            _novas.Clear();
            _existentes.Clear();
            _removidas.Clear();
            ReconstruirImagens();
        }

        /// <summary>Preenche o editor com um registro existente (para edição).</summary>
        public void Carregar(RelatorioRegistro registro, IEnumerable<ImagemRegistro>? imagens = null)
        {
            _cxProdutor.Campo.Text = registro.Produtor;
            _cxData.Campo.Text = registro.Data?.ToString("dd/MM/yyyy") ?? string.Empty;
            _cxHora.Campo.Text = registro.Hora.HasValue ? registro.Hora.Value.ToString(@"hh\:mm") : string.Empty;
            _cxFardoInicial.Campo.Text = registro.FardoInicial;
            _cxFardoFinal.Campo.Text = registro.FardoFinal;
            _cxResumo.Campo.Text = registro.Resumo;
            _cbTipo.SelectedIndex = registro.EhDevolucao ? 1 : 0;

            _novas.Clear();
            _removidas.Clear();
            _existentes.Clear();
            if (imagens != null) _existentes.AddRange(imagens);
            ReconstruirImagens();
        }

        public void DefinirFoco()
        {
            _cxProdutor.Campo.Focus();
        }

        /// <summary>Valida os campos e devolve a primeira mensagem de erro encontrada.</summary>
        public bool Validar(out string erro)
        {
            if (string.IsNullOrWhiteSpace(_cxProdutor.Campo.Text))
            {
                erro = "Informe o nome do produtor.";
                return false;
            }

            if (!TentarLerData(out _))
            {
                erro = "Data inválida. Use o formato dia/mês/ano completo (ex.: 20/08/2026).";
                return false;
            }

            if (!TentarLerHora(out _))
            {
                erro = "Horário inválido. Use o formato HH:mm (ex.: 20:30).";
                return false;
            }

            if (string.IsNullOrWhiteSpace(_cxResumo.Campo.Text))
            {
                erro = "Escreva o resumo/descrição do que aconteceu.";
                return false;
            }

            erro = string.Empty;
            return true;
        }

        public RelatorioRegistro Coletar()
        {
            TentarLerData(out DateTime data);
            TentarLerHora(out TimeSpan hora);

            return new RelatorioRegistro
            {
                Produtor = _cxProdutor.Campo.Text.Trim(),
                Tipo = TipoSelecionado,
                Data = data,
                Hora = hora,
                FardoInicial = _cxFardoInicial.Campo.Text.Trim(),
                FardoFinal = _cxFardoFinal.Campo.Text.Trim(),
                Resumo = _cxResumo.Campo.Text.Trim(),
            };
        }

        // ------------------------------------------------------------------ datas e horas

        private bool TentarLerData(out DateTime data)
        {
            string texto = _cxData.Campo.Text.Trim();
            string digitos = new string(texto.Where(char.IsDigit).ToArray());
            if (digitos.Length == 8)
            {
                texto = $"{digitos[..2]}/{digitos[2..4]}/{digitos[4..]}";
                _cxData.Campo.Text = texto;
            }
            return DateTime.TryParseExact(texto, "dd/MM/yyyy", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out data);
        }

        private bool TentarLerHora(out TimeSpan hora)
        {
            string texto = _cxHora.Campo.Text.Trim().Replace("h", ":").Trim(':');
            string digitos = new string(texto.Where(char.IsDigit).ToArray());
            if (digitos.Length == 4)
            {
                texto = $"{digitos[..2]}:{digitos[2..]}";
                _cxHora.Campo.Text = texto;
            }
            return TimeSpan.TryParseExact(texto, @"hh\:mm", CultureInfo.InvariantCulture, out hora);
        }

        // ------------------------------------------------------------------ imagens

        private void EscolherImagens()
        {
            using var dialogo = new OpenFileDialog
            {
                Title = "Selecione as imagens",
                Multiselect = true,
                Filter = ImagemUtil.FiltroArquivos,
            };
            if (dialogo.ShowDialog(this) == DialogResult.OK)
                AdicionarArquivos(dialogo.FileNames);
        }

        private void AdicionarArquivos(IEnumerable<string> arquivos)
        {
            var problemas = new List<string>();
            foreach (var arquivo in arquivos)
            {
                if (TotalImagens >= MaxImagens)
                {
                    problemas.Add($"Limite de {MaxImagens} imagens por registro atingido.");
                    break;
                }

                try
                {
                    var (dados, contentType) = ImagemUtil.Preparar(arquivo);
                    _novas.Add(new ImagemAnexo
                    {
                        Nome = Path.GetFileName(arquivo),
                        ContentType = contentType,
                        Dados = dados,
                        Ordem = TotalImagens,
                    });
                }
                catch (Exception ex)
                {
                    problemas.Add($"{Path.GetFileName(arquivo)}: {ex.Message}");
                }
            }

            ReconstruirImagens();
            AtualizarContagem();

            if (problemas.Count > 0)
                MessageBox.Show(string.Join(Environment.NewLine, problemas), "Anexos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void ReconstruirImagens()
        {
            _fluxoImagens.SuspendLayout();
            foreach (var control in _fluxoImagens.Controls.Cast<Control>().ToArray())
                control.Dispose();
            _fluxoImagens.Controls.Clear();

            foreach (var miniatura in _miniaturas) miniatura.Dispose();
            _miniaturas.Clear();

            foreach (var imagem in _existentes.ToList())
            {
                var alvo = imagem;
                _fluxoImagens.Controls.Add(CriarCartao(alvo.Dados, alvo.Nome, false, () =>
                {
                    _removidas.Add(alvo.Id);
                    _existentes.Remove(alvo);
                    ReconstruirImagens();
                    AtualizarContagem();
                }));
            }

            foreach (var anexo in _novas.ToList())
            {
                var alvo = anexo;
                _fluxoImagens.Controls.Add(CriarCartao(alvo.Dados, alvo.Nome, true, () =>
                {
                    _novas.Remove(alvo);
                    ReconstruirImagens();
                    AtualizarContagem();
                }));
            }

            if (TotalImagens == 0)
            {
                _fluxoImagens.Controls.Add(new Label
                {
                    Text = "Nenhuma imagem anexada. Clique em \"Anexar imagens\" ou arraste os arquivos para cá.",
                    AutoSize = true,
                    Font = Tema.F(9f),
                    ForeColor = Tema.Suave,
                    Margin = new Padding(4, 12, 0, 0),
                });
            }

            _fluxoImagens.ResumeLayout();
            AtualizarContagem();
        }

        private Control CriarCartao(byte[] dados, string nome, bool nova, Action remover)
        {
            var cartao = new PainelArredondado
            {
                Width = 142,
                Height = 152,
                Raio = 10,
                CorFundo = Color.White,
                CorBorda = Tema.Linha,
                Margin = new Padding(0, 0, 10, 10),
            };

            Image? miniatura = null;
            try { miniatura = ImagemUtil.CriarMiniatura(dados, 320); }
            catch { miniatura = null; }
            if (miniatura != null) _miniaturas.Add(miniatura);

            var quadro = new PictureBox
            {
                Left = 8,
                Top = 8,
                Width = 126,
                Height = 100,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = CorAreaImagens,
                Cursor = Cursors.Hand,
            };
            if (miniatura != null) quadro.Image = miniatura;
            quadro.Click += (_, _) => AbrirImagem(dados, nome);

            var etiqueta = new Label
            {
                Left = 8,
                Top = 110,
                Width = 126,
                Height = 18,
                Text = nova ? "NOVA" : "SALVA",
                Font = Tema.F(7.5f, FontStyle.Bold),
                ForeColor = nova ? Tema.Primaria : Tema.OkFg,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            var legenda = new Label
            {
                Left = 8,
                Top = 127,
                Width = 126,
                Height = 18,
                Text = nome,
                Font = Tema.F(7.5f),
                ForeColor = Tema.Suave,
                AutoEllipsis = true,
                TextAlign = ContentAlignment.MiddleLeft,
            };

            var fechar = new BotaoModerno
            {
                Text = "x",
                Width = 22,
                Height = 22,
                Left = 114,
                Top = 2,
                Raio = 11,
                Font = Tema.F(7.5f, FontStyle.Bold),
                CorFundoPadrao = Tema.Perigo,
                CorFundoHover = Tema.PerigoHover,
            };
            fechar.Click += (_, _) => remover();

            cartao.Controls.Add(quadro);
            cartao.Controls.Add(etiqueta);
            cartao.Controls.Add(legenda);
            cartao.Controls.Add(fechar);
            fechar.BringToFront();
            return cartao;
        }

        private void AtualizarContagem()
        {
            _lblImagens.Text = TotalImagens == 0
                ? "IMAGENS ANEXADAS"
                : $"IMAGENS ANEXADAS  -  {TotalImagens}";
        }

        private void AbrirImagem(byte[] dados, string nome)
        {
            if (dados.Length == 0) return;
            using var tela = new ImagemViewerForm(dados, nome);
            tela.ShowDialog(this);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (var miniatura in _miniaturas) miniatura.Dispose();
                _miniaturas.Clear();
            }
            base.Dispose(disposing);
        }
    }
}
