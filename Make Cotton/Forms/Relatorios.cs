using Make_Cotton.UI;
using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Make_Cotton
{
    /// <summary>
    /// Tela de Relatórios: cria registros de inconformidade/devolução (com imagens).
    /// A consulta dos registros enviados fica na tela "Enviados" (historicorecebimento).
    /// </summary>
    public partial class Relatorios : Form
    {
        private readonly RelatorioEditor _editor = new() { Dock = DockStyle.Fill };
        private readonly BotaoModerno _btnSalvar = new();
        private readonly BotaoModerno _btnLimpar = new();
        private readonly BotaoModerno _btnEnviados = new();
        private readonly BotaoModerno _btnAtualizar = new();

        private readonly Label _valorInconformidades = new();
        private readonly Label _valorDevolucoes = new();
        private readonly Label _valorTotal = new();

        private static readonly Color TextoNeutro = ColorTranslator.FromHtml("#25406B");
        private static readonly Color AzulClaro = ColorTranslator.FromHtml("#96AAC6");

        private bool _contando;

        public Relatorios()
        {
            InitializeComponent();
            painelRaiz.MouseDown += barraTopo_MouseDown; // atribuição da movimentação da janela por meio do MouseDown do Header
            version.Text = TextFormat.versaoMake;

            versaoRelatorio.Text = TextFormat.versaoMake;
            DestacarAbaEnviados();
            ConstruirInterface();

            Shown += (_, _) => _editor.DefinirFoco();
            _ = AtualizarContadoresAsync();
        }

        #region REGIÃO MOVER FORMS
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private static extern void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private static extern void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        private void MoverForm()
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
        public void barraTopo_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                MoverForm();
            }
        }
        #endregion

        // ------------------------------------------------------------------ interface

        private void DestacarAbaEnviados()
        {
            label1.MouseEnter += (_, _) => label1.ForeColor = Color.White;
            label1.MouseLeave += (_, _) => label1.ForeColor = AzulClaro;
        }

        private void ConstruirInterface()
        {
            var raiz = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Tema.FundoApp,
            };
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 68));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 106));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            raiz.Controls.Add(CriarCabecalho(), 0, 0);
            raiz.Controls.Add(CriarCards(), 0, 1);
            raiz.Controls.Add(CriarCartaoFormulario(), 0, 2);

            painelConteudo.Controls.Add(raiz);
        }

        private Control CriarCabecalho()
        {
            var painel = new Panel { Dock = DockStyle.Fill, BackColor = Tema.FundoApp };

            var titulo = new Label
            {
                Text = "Relatórios",
                Font = Tema.F(19f, FontStyle.Bold),
                ForeColor = Tema.Tinta,
                AutoSize = true,
                Location = new Point(0, 0),
            };

            var subtitulo = new Label
            {
                Text = "Registre inconformidades e devoluções, anexe as fotos e acompanhe tudo em Enviados.",
                Font = Tema.F(9.5f),
                ForeColor = Tema.Suave,
                AutoSize = true,
                Location = new Point(2, 36),
            };

            var acoes = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 330,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 10, 0, 0),
                BackColor = Tema.FundoApp,
            };

            _btnEnviados.Text = "Enviados";
            _btnEnviados.Width = 130;
            _btnEnviados.Height = 40;
            _btnEnviados.CorFundoPadrao = Tema.TopBar2;
            _btnEnviados.CorFundoHover = ColorTranslator.FromHtml("#0E2038");
            _btnEnviados.Click += btnEnviados_Click;

            _btnAtualizar.Text = "Atualizar números";
            _btnAtualizar.Width = 168;
            _btnAtualizar.Height = 40;
            _btnAtualizar.CorFundoPadrao = Color.White;
            _btnAtualizar.CorFundoHover = Tema.Fantasma;
            _btnAtualizar.CorTextoPadrao = Tema.Tinta;
            _btnAtualizar.CorBorda = Tema.LinhaForte;
            _btnAtualizar.Click += async (_, _) => await AtualizarContadoresAsync();

            acoes.Controls.Add(_btnEnviados);
            acoes.Controls.Add(_btnAtualizar);

            painel.Controls.Add(titulo);
            painel.Controls.Add(subtitulo);
            painel.Controls.Add(acoes);
            return painel;
        }

        private Control CriarCards()
        {
            var grade = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                BackColor = Tema.FundoApp,
            };
            grade.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34f));
            grade.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            grade.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33f));
            grade.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            grade.Controls.Add(CriarCard("INCONFORMIDADES REGISTRADAS", _valorInconformidades,
                Tema.InconformeFg, Tema.InconformeBg, true), 0, 0);
            grade.Controls.Add(CriarCard("DEVOLUÇÕES REGISTRADAS", _valorDevolucoes,
                Tema.DevolucaoFg, Tema.DevolucaoBg, true), 1, 0);
            grade.Controls.Add(CriarCard("TOTAL DE REGISTROS", _valorTotal,
                TextoNeutro, Tema.Fantasma, false), 2, 0);

            return grade;
        }

        private static Control CriarCard(string titulo, Label valor, Color corValor, Color corFundo, bool comMargem)
        {
            var cartao = new PainelArredondado
            {
                Dock = DockStyle.Fill,
                Raio = 14,
                BackColor = Tema.Card,
                CorFundo = Tema.Card,
                CorBorda = Tema.Linha,
                Margin = new Padding(0, 0, comMargem ? 14 : 0, 0),
                Padding = new Padding(18, 10, 18, 10),
            };

            var conteudo = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = Tema.Card,
            };
            conteudo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            conteudo.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 52));
            conteudo.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            var texto = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = Tema.Card,
            };
            texto.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            texto.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
            texto.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            texto.Controls.Add(new Label
            {
                Text = titulo,
                Font = Tema.F(8.25f, FontStyle.Bold),
                ForeColor = Tema.Suave,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft,
                AutoEllipsis = true,
            }, 0, 0);

            valor.Text = "0";
            valor.Font = Tema.F(25f, FontStyle.Bold);
            valor.ForeColor = corValor;
            valor.Dock = DockStyle.Fill;
            valor.TextAlign = ContentAlignment.MiddleLeft;
            texto.Controls.Add(valor, 0, 1);

            var pastilha = new PainelArredondado
            {
                Dock = DockStyle.Fill,
                Raio = 10,
                BackColor = corFundo,
                CorFundo = corFundo,
                Margin = new Padding(6, 4, 0, 4),
            };

            conteudo.Controls.Add(texto, 0, 0);
            conteudo.Controls.Add(pastilha, 1, 0);
            cartao.Controls.Add(conteudo);
            return cartao;
        }

        private Control CriarCartaoFormulario()
        {
            var cartao = new PainelArredondado
            {
                Dock = DockStyle.Fill,
                Raio = 14,
                BackColor = Tema.Card,
                CorFundo = Tema.Card,
                Padding = new Padding(22, 6, 22, 10),
                Margin = new Padding(0),
            };

            var grade = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Tema.Card,
            };
            grade.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            grade.RowStyles.Add(new RowStyle(SizeType.Absolute, 46));
            grade.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            grade.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));

            grade.Controls.Add(CriarCabecalhoCartao(), 0, 0);
            grade.Controls.Add(_editor, 0, 1);
            grade.Controls.Add(CriarRodapeCartao(), 0, 2);

            cartao.Controls.Add(grade);
            return cartao;
        }

        private static Control CriarCabecalhoCartao()
        {
            var painel = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Card };

            var titulo = new Label
            {
                Text = "NOVO REGISTRO",
                Font = Tema.F(10f, FontStyle.Bold),
                ForeColor = Tema.Tinta,
                AutoSize = true,
                Location = new Point(0, 14),
            };

            var descricao = new Label
            {
                Text = "Escolha o tipo, preencha os dados e anexe as fotos.",
                Font = Tema.F(9f),
                ForeColor = Tema.Suave,
                AutoSize = true,
                Location = new Point(160, 15),
            };

            var linha = new Panel { Dock = DockStyle.Bottom, Height = 1, BackColor = Tema.Linha };

            painel.Controls.Add(titulo);
            painel.Controls.Add(descricao);
            painel.Controls.Add(linha);
            return painel;
        }

        private Control CriarRodapeCartao()
        {
            var painel = new Panel { Dock = DockStyle.Fill, BackColor = Tema.Card };

            var dica = new Label
            {
                Text = "Os registros ficam guardados em \"Enviados\", com as imagens, e podem ser editados ou excluídos lá.",
                Font = Tema.F(8.75f),
                ForeColor = Tema.Suave,
                AutoSize = true,
                Location = new Point(0, 24),
            };

            var fluxo = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 340,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 10, 0, 0),
                BackColor = Tema.Card,
            };

            _btnSalvar.Text = "Salvar registro";
            _btnSalvar.Width = 168;
            _btnSalvar.Height = 42;
            _btnSalvar.Click += Salvar_Click;

            _btnLimpar.Text = "Limpar campos";
            _btnLimpar.Width = 140;
            _btnLimpar.Height = 42;
            _btnLimpar.CorFundoPadrao = Color.White;
            _btnLimpar.CorFundoHover = Tema.Fantasma;
            _btnLimpar.CorTextoPadrao = Tema.Tinta;
            _btnLimpar.CorBorda = Tema.LinhaForte;
            _btnLimpar.Click += (_, _) =>
            {
                _editor.Limpar();
                _editor.DefinirFoco();
            };

            fluxo.Controls.Add(_btnSalvar);
            fluxo.Controls.Add(_btnLimpar);

            painel.Controls.Add(dica);
            painel.Controls.Add(fluxo);
            return painel;
        }

        // ------------------------------------------------------------------ ações

        private async void Salvar_Click(object? sender, EventArgs e)
        {
            if (!_editor.Validar(out string erro))
            {
                MessageBox.Show(erro, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var registro = _editor.Coletar();
            _btnSalvar.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                await RelatorioRepository.InserirAsync(registro, _editor.NovasImagens);

                _editor.Limpar();
                _editor.DefinirFoco();
                await AtualizarContadoresAsync();

                MessageBox.Show("Registro salvo. Você pode ver, editar ou gerar o PDF em \"Enviados\".",
                    "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Não foi possível salvar o registro.\n\n{ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                _btnSalvar.Enabled = true;
            }
        }

        private async Task AtualizarContadoresAsync()
        {
            if (_contando) return;
            _contando = true;
            try
            {
                var (inconformidades, devolucoes, total) = await RelatorioRepository.ContarRegistrosAsync();
                _valorInconformidades.Text = inconformidades.ToString("N0");
                _valorDevolucoes.Text = devolucoes.ToString("N0");
                _valorTotal.Text = total.ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar os números: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _contando = false;
            }
        }

        private void btnEnviados_Click(object? sender, EventArgs e)
        {
            using (var tela = new historicorecebimento())
                tela.ShowDialog(this);

            _ = AtualizarContadoresAsync();
        }
    }
}
