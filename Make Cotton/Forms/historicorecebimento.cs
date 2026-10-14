using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Make_Cotton.UI;

namespace Make_Cotton
{
    /// <summary>
    /// Tela "Enviados": lista tudo que já foi registrado, permite filtrar,
    /// ver o detalhe com as imagens, editar, excluir e gerar o PDF.
    /// </summary>
    public partial class historicorecebimento : Form
    {
        private readonly DataGridView _grade = new();
        private readonly CaixaCampo _cxBusca = new("Buscar por produtor ou resumo...");
        private readonly ComboModerno _cbTipo = new();
        private readonly BotaoModerno _btnAtualizar = new();
        private readonly BotaoModerno _btnLimparFiltros = new();
        private readonly BotaoModerno _btnPdf = new();
        private readonly BotaoModerno _btnEditar = new();
        private readonly BotaoModerno _btnExcluir = new();
        private readonly Label _resumoSelecao = new();

        private readonly Label _detTitulo = new();
        private readonly PainelArredondado _badge = new();
        private readonly Label _detBadge = new();
        private readonly Label _detResumo = new();
        private readonly Label _detImagensTitulo = new();
        private readonly FlowLayoutPanel _detImagens = new();
        private readonly CampoDetalhe _campoQuando = new("QUANDO ACONTECEU");
        private readonly CampoDetalhe _campoFardos = new("FARDOS");
        private readonly CampoDetalhe _campoRegistrado = new("REGISTRADO EM");

        private readonly System.Windows.Forms.Timer _debounce = new() { Interval = 400 };
        private readonly List<Image> _minis = new();
        private readonly SplitContainer _divisao = new();

        private List<RelatorioRegistro> _itens = new();
        private RelatorioRegistro? _selecionado;
        private bool _carregandoLista;
        private bool _suprimindoSelecao;

        public historicorecebimento()
        {
            InitializeComponent();

            BackColor = Tema.FundoApp;
            Font = Tema.F(9.75f);
            KeyPreview = true;

            ConfigurarGrade();
            painelRaiz.Controls.Add(ConstruirTela());

            _debounce.Tick += async (_, _) =>
            {
                _debounce.Stop();
                await CarregarAsync();
            };

            _cxBusca.Campo.TextChanged += (_, _) =>
            {
                _debounce.Stop();
                _debounce.Start();
            };
            _cbTipo.SelectedIndexChanged += async (_, _) => await CarregarAsync();
            _grade.SelectionChanged += Grade_SelectionChanged;
            _grade.CellDoubleClick += (_, e) => { if (e.RowIndex >= 0) Editar_Click(null, EventArgs.Empty); };
            _grade.CellFormatting += Grade_CellFormatting;
            KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
            FormClosed += (_, _) =>
            {
                _debounce.Dispose();
                foreach (var miniatura in _minis) miniatura.Dispose();
                _minis.Clear();
            };

            Shown += async (_, _) =>
            {
                AjustarDivisao();
                await CarregarAsync();
            };
        }

        // ================================================================== montagem

        private Control ConstruirTela()
        {
            var raiz = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = Tema.FundoApp,
                Padding = new Padding(0),
            };
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));

            raiz.Controls.Add(CriarTopo(), 0, 0);
            raiz.Controls.Add(CriarFiltros(), 0, 1);
            raiz.Controls.Add(CriarCorpo(), 0, 2);
            raiz.Controls.Add(CriarRodape(), 0, 3);
            return raiz;
        }

        private Control CriarTopo()
        {
            var topo = new Panel { Dock = DockStyle.Fill, BackColor = Tema.TopBar, Margin = new Padding(0) };

            var titulo = new Label
            {
                Text = "Enviados",
                Font = Tema.F(15f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(24, 12),
                BackColor = Color.Transparent,
            };

            var subtitulo = new Label
            {
                Text = "Tudo que já foi registrado, com as imagens anexadas. Clique numa linha para ver o detalhe.",
                Font = Tema.F(9f),
                ForeColor = ColorTranslator.FromHtml("#A8BAD4"),
                AutoSize = true,
                Location = new Point(26, 40),
                BackColor = Color.Transparent,
            };

            var fechar = new BotaoModerno
            {
                Text = "Fechar",
                Width = 110,
                Height = 36,
                Raio = 8,
                CorFundoPadrao = ColorTranslator.FromHtml("#1B3A63"),
                CorFundoHover = Tema.Perigo,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
            };
            fechar.Location = new Point(topo.Width - 134, 18);
            fechar.Click += (_, _) => Close();
            topo.Resize += (_, _) => fechar.Left = topo.Width - 134;

            topo.Controls.Add(titulo);
            topo.Controls.Add(subtitulo);
            topo.Controls.Add(fechar);
            return topo;
        }

        private Control CriarFiltros()
        {
            var painel = new Panel { Dock = DockStyle.Fill, BackColor = Tema.FundoApp, Padding = new Padding(24, 12, 24, 8) };

            _cxBusca.Width = 380;
            _cxBusca.Height = 42;
            _cxBusca.Location = new Point(24, 12);

            _cbTipo.Width = 190;
            _cbTipo.Height = 38;
            _cbTipo.Location = new Point(418, 14);
            _cbTipo.Items.AddRange(new object[] { "Todos os tipos", "Inconformidades", "Devoluções" });

            _btnAtualizar.Text = "Atualizar";
            _btnAtualizar.Width = 130;
            _btnAtualizar.Height = 42;
            _btnAtualizar.Location = new Point(622, 12);
            _btnAtualizar.CorFundoPadrao = Tema.TopBar2;
            _btnAtualizar.CorFundoHover = ColorTranslator.FromHtml("#0E2038");
            _btnAtualizar.Click += async (_, _) => await CarregarAsync();

            _btnLimparFiltros.Text = "Limpar filtros";
            _btnLimparFiltros.Width = 150;
            _btnLimparFiltros.Height = 42;
            _btnLimparFiltros.Location = new Point(766, 12);
            _btnLimparFiltros.CorFundoPadrao = Color.White;
            _btnLimparFiltros.CorFundoHover = Tema.Fantasma;
            _btnLimparFiltros.CorTextoPadrao = Tema.Tinta;
            _btnLimparFiltros.CorBorda = Tema.LinhaForte;
            _btnLimparFiltros.Click += async (_, _) =>
            {
                _suprimindoSelecao = true;
                _cxBusca.Campo.Text = string.Empty;
                _cbTipo.SelectedIndex = 0;
                _suprimindoSelecao = false;
                await CarregarAsync();
            };

            painel.Controls.Add(_cxBusca);
            painel.Controls.Add(_cbTipo);
            painel.Controls.Add(_btnAtualizar);
            painel.Controls.Add(_btnLimparFiltros);
            return painel;
        }

        private Control CriarCorpo()
        {
            var divisao = _divisao;
            divisao.Dock = DockStyle.Fill;
            divisao.Orientation = Orientation.Vertical;
            divisao.SplitterWidth = 10;
            divisao.BackColor = Tema.FundoApp;
            divisao.FixedPanel = FixedPanel.Panel2;
            divisao.Margin = new Padding(24, 0, 24, 0);
            divisao.Panel1MinSize = 0;
            divisao.Panel2MinSize = 0;

            var cartaoGrade = new PainelArredondado
            {
                Dock = DockStyle.Fill,
                Raio = 14,
                BackColor = Tema.Card,
                CorFundo = Tema.Card,
                CorBorda = Tema.Linha,
                Padding = new Padding(8),
            };
            cartaoGrade.Controls.Add(_grade);
            divisao.Panel1.Controls.Add(cartaoGrade);
            divisao.Panel1.Padding = new Padding(24, 4, 0, 4);

            var cartaoDetalhe = new PainelArredondado
            {
                Dock = DockStyle.Fill,
                Raio = 14,
                BackColor = Tema.Card,
                CorFundo = Tema.Card,
                CorBorda = Tema.Linha,
                Padding = new Padding(20, 16, 20, 16),
            };
            cartaoDetalhe.Controls.Add(CriarDetalhe());
            divisao.Panel2.Controls.Add(cartaoDetalhe);
            divisao.Panel2.Padding = new Padding(0, 4, 24, 4);

            return divisao;
        }

        private Control CriarDetalhe()
        {
            var grade = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 8,
                BackColor = Tema.Card,
            };
            grade.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            grade.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));   // produtor
            grade.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));   // badge
            grade.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));   // dados (linha 1)
            grade.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));   // dados (linha 2)
            grade.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));   // rótulo resumo
            grade.RowStyles.Add(new RowStyle(SizeType.Percent, 42f));   // resumo
            grade.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));   // rótulo imagens
            grade.RowStyles.Add(new RowStyle(SizeType.Percent, 58f));   // imagens

            _detTitulo.Text = "Nenhum registro selecionado";
            _detTitulo.Font = Tema.F(13.5f, FontStyle.Bold);
            _detTitulo.ForeColor = Tema.Tinta;
            _detTitulo.Dock = DockStyle.Fill;
            _detTitulo.TextAlign = ContentAlignment.MiddleLeft;
            _detTitulo.AutoEllipsis = true;
            grade.Controls.Add(_detTitulo, 0, 0);

            _badge.Raio = 9;
            _badge.Height = 24;
            _badge.Width = 150;
            _badge.BackColor = Tema.Fantasma;
            _badge.CorFundo = Tema.Fantasma;
            _badge.Dock = DockStyle.Left;
            _badge.Margin = new Padding(0, 2, 0, 4);

            _detBadge.Text = "-";
            _detBadge.Dock = DockStyle.Fill;
            _detBadge.TextAlign = ContentAlignment.MiddleCenter;
            _detBadge.Font = Tema.F(8f, FontStyle.Bold);
            _detBadge.ForeColor = Tema.Suave;
            _detBadge.BackColor = Color.Transparent;
            _badge.Controls.Add(_detBadge);
            grade.Controls.Add(_badge, 0, 1);

            var linhaDados = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Tema.Card,
            };
            linhaDados.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            linhaDados.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
            linhaDados.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            linhaDados.Controls.Add(_campoQuando.Raiz, 0, 0);
            linhaDados.Controls.Add(_campoFardos.Raiz, 1, 0);
            grade.Controls.Add(linhaDados, 0, 2);

            grade.Controls.Add(_campoRegistrado.Raiz, 0, 3);

            grade.Controls.Add(new Label
            {
                Text = "RESUMO",
                Font = Tema.F(7.75f, FontStyle.Bold),
                ForeColor = Tema.Suave,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
            }, 0, 4);

            _detResumo.Text = "-";
            _detResumo.Font = Tema.F(9.75f);
            _detResumo.ForeColor = Tema.Tinta;
            _detResumo.BackColor = ColorTranslator.FromHtml("#F7F9FC");
            _detResumo.Dock = DockStyle.Fill;
            _detResumo.Padding = new Padding(12, 10, 12, 10);
            _detResumo.TextAlign = ContentAlignment.TopLeft;
            grade.Controls.Add(_detResumo, 0, 5);

            _detImagensTitulo.Text = "IMAGENS";
            _detImagensTitulo.Font = Tema.F(7.75f, FontStyle.Bold);
            _detImagensTitulo.ForeColor = Tema.Suave;
            _detImagensTitulo.Dock = DockStyle.Fill;
            _detImagensTitulo.TextAlign = ContentAlignment.BottomLeft;
            grade.Controls.Add(_detImagensTitulo, 0, 6);

            _detImagens.Dock = DockStyle.Fill;
            _detImagens.AutoScroll = true;
            _detImagens.WrapContents = true;
            _detImagens.FlowDirection = FlowDirection.LeftToRight;
            _detImagens.BackColor = Tema.Card;
            _detImagens.Padding = new Padding(0, 6, 0, 0);

            var caixaImagens = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Card };
            caixaImagens.Controls.Add(_detImagens);
            grade.Controls.Add(caixaImagens, 0, 7);

            return grade;
        }

        private Control CriarRodape()
        {
            var painel = new Panel { Dock = DockStyle.Fill, BackColor = Tema.FundoApp };

            _resumoSelecao.Text = "Carregando...";
            _resumoSelecao.Font = Tema.F(9f);
            _resumoSelecao.ForeColor = Tema.Suave;
            _resumoSelecao.AutoSize = true;
            _resumoSelecao.Location = new Point(28, 26);

            var fluxo = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 540,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 12, 24, 0),
                BackColor = Tema.FundoApp,
            };

            _btnPdf.Text = "Gerar PDF";
            _btnPdf.Width = 150;
            _btnPdf.Height = 44;
            _btnPdf.CorFundoPadrao = Tema.TopBar2;
            _btnPdf.CorFundoHover = ColorTranslator.FromHtml("#0E2038");
            _btnPdf.Click += GerarPdf_Click;

            _btnEditar.Text = "Editar";
            _btnEditar.Width = 120;
            _btnEditar.Height = 44;
            _btnEditar.CorFundoPadrao = Tema.Primaria;
            _btnEditar.CorFundoHover = Tema.PrimariaHover;
            _btnEditar.Click += Editar_Click;

            _btnExcluir.Text = "Excluir";
            _btnExcluir.Width = 120;
            _btnExcluir.Height = 44;
            _btnExcluir.CorFundoPadrao = Color.White;
            _btnExcluir.CorFundoHover = Tema.InconformeBg;
            _btnExcluir.CorTextoPadrao = Tema.Perigo;
            _btnExcluir.CorBorda = Tema.LinhaForte;
            _btnExcluir.Click += Excluir_Click;

            fluxo.Controls.Add(_btnPdf);
            fluxo.Controls.Add(_btnEditar);
            fluxo.Controls.Add(_btnExcluir);

            painel.Controls.Add(_resumoSelecao);
            painel.Controls.Add(fluxo);
            return painel;
        }

        private void AjustarDivisao()
        {
            var s = _divisao;
            try
            {
                int largura = s.Width > 0 ? s.Width : Math.Max(0, ClientSize.Width - 48);
                if (largura <= 0) return;

                int direita = Math.Min(420, Math.Max(340, largura / 3));
                int min1 = Math.Min(320, Math.Max(0, largura - direita - s.SplitterWidth));
                int min2 = Math.Min(300, Math.Max(0, largura - min1 - s.SplitterWidth));
                s.Panel1MinSize = min1;
                s.Panel2MinSize = min2;

                int destino = largura - direita - s.SplitterWidth;
                if (destino < min1) destino = min1;
                int maximo = largura - min2 - s.SplitterWidth;
                if (destino > maximo) destino = maximo;
                if (destino > 0) s.SplitterDistance = destino;
            }
            catch
            {
                // Se as restrições não fecharem (janela muito estreita), fica a divisão padrão.
            }
        }

        // ================================================================== grade

        private void ConfigurarGrade()
        {
            _grade.Dock = DockStyle.Fill;
            _grade.AutoGenerateColumns = false;
            _grade.AllowUserToAddRows = false;
            _grade.AllowUserToDeleteRows = false;
            _grade.AllowUserToResizeColumns = false;
            _grade.AllowUserToResizeRows = false;
            _grade.ReadOnly = true;
            _grade.MultiSelect = false;
            _grade.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _grade.RowHeadersVisible = false;
            _grade.BorderStyle = BorderStyle.None;
            _grade.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            _grade.BackgroundColor = Tema.Card;
            _grade.GridColor = Tema.Linha;
            _grade.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _grade.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            _grade.ColumnHeadersHeight = 40;
            _grade.RowTemplate.Height = 36;
            _grade.EnableHeadersVisualStyles = false;

            _grade.ColumnHeadersDefaultCellStyle.BackColor = Tema.TopBar2;
            _grade.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            _grade.ColumnHeadersDefaultCellStyle.SelectionBackColor = Tema.TopBar2;
            _grade.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            _grade.ColumnHeadersDefaultCellStyle.Font = Tema.F(9f, FontStyle.Bold);
            _grade.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            _grade.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            _grade.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            _grade.DefaultCellStyle.Font = Tema.F(9.25f);
            _grade.DefaultCellStyle.ForeColor = Tema.Tinta;
            _grade.DefaultCellStyle.BackColor = Color.White;
            _grade.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#E3ECFB");
            _grade.DefaultCellStyle.SelectionForeColor = Tema.Tinta;
            _grade.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            _grade.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F7F9FD");
            _grade.AlternatingRowsDefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#E3ECFB");
            _grade.AlternatingRowsDefaultCellStyle.SelectionForeColor = Tema.Tinta;

            _grade.Columns.AddRange(
                new DataGridViewTextBoxColumn { Name = "colId", DataPropertyName = "Id", Visible = false },
                Coluna("colTipo", "TipoRotulo", "Tipo", 85),
                Coluna("colProdutor", "Produtor", "Produtor", 175),
                Coluna("colData", "DataTexto", "Data", 85),
                Coluna("colHora", "HoraTexto", "Hora", 65),
                Coluna("colFardos", "FardosTexto", "Fardos", 140),
                Coluna("colImagens", "TotalImagens", "Fotos", 60),
                Coluna("colResumo", "Resumo", "Resumo", 220),
                Coluna("colRegistrado", "RegistradoTexto", "Registrado em", 120));
        }

        private static DataGridViewTextBoxColumn Coluna(string nome, string propriedade, string cabecalho, int peso)
        {
            var coluna = new DataGridViewTextBoxColumn
            {
                Name = nome,
                DataPropertyName = propriedade,
                HeaderText = cabecalho,
                FillWeight = peso,
                SortMode = DataGridViewColumnSortMode.NotSortable,
            };
            coluna.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            return coluna;
        }

        private void Grade_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

            switch (_grade.Columns[e.ColumnIndex].Name)
            {
                case "colTipo":
                    if (e.Value == null) return;
                    bool devolucao = string.Equals(e.Value.ToString(), "Devolução", StringComparison.OrdinalIgnoreCase);
                    e.CellStyle.ForeColor = devolucao ? Tema.DevolucaoFg : Tema.InconformeFg;
                    e.CellStyle.SelectionForeColor = e.CellStyle.ForeColor;
                    e.CellStyle.Font = Tema.F(9f, FontStyle.Bold);
                    break;

                case "colImagens":
                    int total = e.Value == null ? 0 : Convert.ToInt32(e.Value);
                    if (total <= 0)
                    {
                        e.Value = "-";
                        e.CellStyle.ForeColor = Tema.Suave;
                        e.CellStyle.SelectionForeColor = Tema.Suave;
                    }
                    else
                    {
                        e.Value = total.ToString();
                        e.CellStyle.ForeColor = Tema.Primaria;
                        e.CellStyle.SelectionForeColor = Tema.Primaria;
                    }
                    e.FormattingApplied = true;
                    break;
            }
        }

        // ================================================================== carga

        private async Task CarregarAsync(int? manterSelecionado = null)
        {
            if (_carregandoLista) return;
            _carregandoLista = true;
            try
            {
                Cursor = Cursors.WaitCursor;
                _resumoSelecao.Text = "Carregando...";

                string? filtro = string.IsNullOrWhiteSpace(_cxBusca.Campo.Text) ? null : _cxBusca.Campo.Text.Trim();
                string? tipo = _cbTipo.SelectedIndex switch
                {
                    1 => RelatorioTipo.Inconformidade,
                    2 => RelatorioTipo.Devolucao,
                    _ => null,
                };

                var lista = await RelatorioRepository.ListarAsync(filtro, tipo);

                _suprimindoSelecao = true;
                _grade.DataSource = null;
                _grade.DataSource = lista;
                _itens = lista;

                int indice = manterSelecionado.HasValue
                    ? lista.FindIndex(r => r.Id == manterSelecionado.Value)
                    : (lista.Count > 0 ? 0 : -1);

                if (indice >= 0 && indice < _grade.Rows.Count)
                {
                    _grade.ClearSelection();
                    _grade.Rows[indice].Selected = true;
                    _grade.CurrentCell = _grade.Rows[indice].Cells[1];
                }
                _suprimindoSelecao = false;

                _resumoSelecao.Text = lista.Count == 1
                    ? "1 registro encontrado"
                    : $"{lista.Count} registros encontrados";

                if (indice >= 0 && indice < lista.Count) await MostrarDetalheAsync(lista[indice]);
                else LimparDetalhe();
            }
            catch (Exception ex)
            {
                _suprimindoSelecao = false;
                _resumoSelecao.Text = "Falha ao carregar";
                MessageBox.Show($"Não foi possível carregar os registros.\n\n{ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                _carregandoLista = false;
            }
        }

        private async void Grade_SelectionChanged(object? sender, EventArgs e)
        {
            if (_suprimindoSelecao) return;
            int indice = _grade.CurrentRow?.Index ?? -1;
            if (indice >= 0 && indice < _itens.Count)
                await MostrarDetalheAsync(_itens[indice]);
        }

        // ================================================================== detalhe

        private async Task MostrarDetalheAsync(RelatorioRegistro registro)
        {
            _selecionado = registro;

            _detTitulo.Text = string.IsNullOrWhiteSpace(registro.Produtor) ? "(sem produtor)" : registro.Produtor;
            _detBadge.Text = registro.TipoRotulo.ToUpperInvariant();

            var fundo = registro.EhDevolucao ? Tema.DevolucaoBg : Tema.InconformeBg;
            var tinta = registro.EhDevolucao ? Tema.DevolucaoFg : Tema.InconformeFg;
            _badge.BackColor = fundo;
            _badge.CorFundo = fundo;
            _detBadge.ForeColor = tinta;

            _campoQuando.Valor.Text = $"{registro.DataTexto}   às   {registro.HoraTexto}";
            _campoFardos.Valor.Text = registro.FardosTexto;
            _campoRegistrado.Valor.Text = registro.AtualizadoEm.HasValue
                ? $"{registro.RegistradoTexto}  (editado)"
                : registro.RegistradoTexto;

            _detResumo.Text = string.IsNullOrWhiteSpace(registro.Resumo) ? "(sem descrição)" : registro.Resumo;
            _detImagensTitulo.Text = registro.TotalImagens > 0 ? $"IMAGENS ({registro.TotalImagens})" : "IMAGENS";

            AtualizarBotoes();
            LimparImagensDetalhe();

            if (registro.TotalImagens == 0) return;

            try
            {
                var imagens = await RelatorioRepository.ListarImagensAsync(registro.Id);
                if (!ReferenceEquals(_selecionado, registro)) return; // a seleção mudou enquanto carregava
                foreach (var imagem in imagens)
                    _detImagens.Controls.Add(CriarMiniatura(imagem));
            }
            catch (Exception ex)
            {
                _detImagens.Controls.Add(new Label
                {
                    Text = "Não foi possível carregar as imagens: " + ex.Message,
                    Font = Tema.F(8.5f),
                    ForeColor = Tema.Perigo,
                    AutoSize = true,
                    Margin = new Padding(4, 8, 0, 0),
                });
            }
        }

        private Control CriarMiniatura(ImagemRegistro imagem)
        {
            var cartao = new PainelArredondado
            {
                Width = 108,
                Height = 108,
                Raio = 10,
                BackColor = Color.White,
                CorFundo = Color.White,
                CorBorda = Tema.Linha,
                Margin = new Padding(0, 0, 10, 10),
                Cursor = Cursors.Hand,
            };

            Image? miniatura = null;
            try { miniatura = ImagemUtil.CriarMiniatura(imagem.Dados, 220); }
            catch { miniatura = null; }
            if (miniatura != null) _minis.Add(miniatura);

            var quadro = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Cursor = Cursors.Hand,
                BackColor = Color.White,
            };
            if (miniatura != null) quadro.Image = miniatura;

            quadro.Click += (_, _) => AbrirImagem(imagem);
            cartao.Click += (_, _) => AbrirImagem(imagem);
            cartao.Controls.Add(quadro);
            return cartao;
        }

        private void AbrirImagem(ImagemRegistro imagem)
        {
            if (imagem.Dados.Length == 0) return;
            using var tela = new ImagemViewerForm(imagem.Dados, imagem.Nome);
            tela.ShowDialog(this);
        }

        private void LimparImagensDetalhe()
        {
            foreach (var control in _detImagens.Controls.Cast<Control>().ToArray())
                control.Dispose();
            _detImagens.Controls.Clear();

            foreach (var miniatura in _minis) miniatura.Dispose();
            _minis.Clear();
        }

        private void LimparDetalhe()
        {
            _selecionado = null;
            _detTitulo.Text = "Nenhum registro selecionado";
            _detBadge.Text = "-";
            _badge.BackColor = Tema.Fantasma;
            _badge.CorFundo = Tema.Fantasma;
            _detBadge.ForeColor = Tema.Suave;
            _campoQuando.Valor.Text = "-";
            _campoFardos.Valor.Text = "-";
            _campoRegistrado.Valor.Text = "-";
            _detResumo.Text = "-";
            _detImagensTitulo.Text = "IMAGENS";
            LimparImagensDetalhe();
            AtualizarBotoes();
        }

        private void AtualizarBotoes()
        {
            bool tem = _selecionado != null;
            _btnPdf.Enabled = tem;
            _btnEditar.Enabled = tem;
            _btnExcluir.Enabled = tem;
        }

        // ================================================================== ações

        private async void GerarPdf_Click(object? sender, EventArgs e)
        {
            var registro = _selecionado;
            if (registro == null) return;

            using var dialogo = new SaveFileDialog
            {
                Title = "Salvar o PDF do relatório",
                Filter = "PDF (*.pdf)|*.pdf",
                FileName = NomeArquivoPdf(registro),
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                OverwritePrompt = true,
                AddExtension = true,
            };

            if (dialogo.ShowDialog(this) != DialogResult.OK) return;

            string destino = dialogo.FileName;
            _btnPdf.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                var imagens = await RelatorioRepository.ListarImagensAsync(registro.Id);
                await Task.Run(() => RelatorioPdf.Gerar(destino, registro, imagens));

                var abrir = MessageBox.Show($"PDF gerado com sucesso em:\n{destino}\n\nDeseja abrir agora?",
                    "PDF gerado", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                if (abrir == DialogResult.Yes)
                    Process.Start(new ProcessStartInfo(destino) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Não foi possível gerar o PDF.\n\n{ex.Message}\n\n" +
                    "Se o arquivo já estiver aberto em outro programa, feche-o e tente de novo.",
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                _btnPdf.Enabled = true;
            }
        }

        private async void Editar_Click(object? sender, EventArgs e)
        {
            var registro = _selecionado;
            if (registro == null) return;

            _btnEditar.Enabled = false;
            try
            {
                Cursor = Cursors.WaitCursor;
                var imagens = await RelatorioRepository.ListarImagensAsync(registro.Id);
                Cursor = Cursors.Default;

                using var dialogo = new RelatorioEditorForm(registro, imagens);
                if (dialogo.ShowDialog(this) == DialogResult.OK && dialogo.Salvo)
                    await CarregarAsync(registro.Id);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Não foi possível abrir a edição.\n\n{ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                _btnEditar.Enabled = _selecionado != null;
            }
        }

        private async void Excluir_Click(object? sender, EventArgs e)
        {
            var registro = _selecionado;
            if (registro == null) return;

            var resposta = MessageBox.Show(
                $"Excluir definitivamente o registro #{registro.Id} de \"{registro.Produtor}\"?\n\n" +
                "As imagens anexadas também serão apagadas. Não dá para desfazer.",
                "Excluir registro", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2);

            if (resposta != DialogResult.Yes) return;

            _btnExcluir.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                await RelatorioRepository.ExcluirAsync(registro.Id);
                LimparDetalhe();
                Cursor = Cursors.Default;
                await CarregarAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Não foi possível excluir o registro.\n\n{ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                AtualizarBotoes();
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private static string NomeArquivoPdf(RelatorioRegistro registro)
        {
            var invalidos = Path.GetInvalidFileNameChars();
            string produtor = new string(registro.Produtor.Where(c => !invalidos.Contains(c)).ToArray()).Trim();
            if (string.IsNullOrWhiteSpace(produtor)) produtor = "produtor";

            string tipo = registro.EhDevolucao ? "Devolucao" : "Inconformidade";
            return $"{tipo}_{registro.Id:D4}_{produtor}.pdf";
        }

        private sealed class CampoDetalhe
        {
            public readonly Control Raiz;
            public readonly Label Valor;

            public CampoDetalhe(string rotulo)
            {
                var painel = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Card, Margin = new Padding(0, 0, 12, 0) };

                var titulo = new Label
                {
                    Text = rotulo,
                    Font = Tema.F(7.75f, FontStyle.Bold),
                    ForeColor = Tema.Suave,
                    AutoSize = true,
                    Location = new Point(0, 0),
                };

                Valor = new Label
                {
                    Text = "-",
                    Font = Tema.F(9.5f),
                    ForeColor = Tema.Tinta,
                    AutoSize = false,
                    Location = new Point(0, 17),
                    Height = 22,
                    Width = 200,
                    AutoEllipsis = true,
                    TextAlign = ContentAlignment.MiddleLeft,
                };

                painel.Controls.Add(titulo);
                painel.Controls.Add(Valor);
                painel.Resize += (_, _) => Valor.Width = Math.Max(40, painel.Width - 8);
                Raiz = painel;
            }
        }
    }
}
