using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Make_Cotton.UI;

namespace Make_Cotton
{
    /// <summary>Diálogo de edição de um registro já enviado (usa o mesmo editor da tela principal).</summary>
    internal sealed class RelatorioEditorForm : Form
    {
        private readonly RelatorioRegistro _registro;
        private readonly RelatorioEditor _editor = new() { Dock = DockStyle.Fill };
        private readonly BotaoModerno _salvar = new();
        private readonly BotaoModerno _cancelar = new();
        private readonly Label _mensagem = new();

        public bool Salvo { get; private set; }

        public RelatorioEditorForm(RelatorioRegistro registro, IReadOnlyList<ImagemRegistro> imagens)
        {
            _registro = registro;

            SuspendLayout();
            Text = $"Editar registro #{registro.Id}";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.CenterParent;
            Size = new Size(1010, 664);
            MinimumSize = new Size(880, 600);
            BackColor = Tema.FundoApp;
            Font = Tema.F(9.75f);
            KeyPreview = true;

            var raiz = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = Tema.FundoApp,
            };
            raiz.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
            raiz.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
            raiz.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));

            raiz.Controls.Add(CriarTopo(), 0, 0);

            var cartao = new PainelArredondado
            {
                Dock = DockStyle.Fill,
                Raio = 14,
                BackColor = Tema.Card,
                CorFundo = Tema.Card,
                Padding = new Padding(22, 18, 22, 14),
                Margin = new Padding(22, 6, 22, 0),
            };
            cartao.Controls.Add(_editor);
            raiz.Controls.Add(cartao, 0, 1);

            raiz.Controls.Add(CriarRodape(), 0, 2);

            Controls.Add(raiz);

            KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
            Shown += (_, _) => _editor.Carregar(_registro, imagens);
            ResumeLayout();
        }

        private Control CriarTopo()
        {
            var topo = new Panel { Dock = DockStyle.Fill, BackColor = Tema.TopBar, Margin = new Padding(0) };
            topo.MouseDown += ArrastarJanela;

            var titulo = new Label
            {
                Text = "Editar registro",
                Font = Tema.F(13f, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(22, 12),
                BackColor = Color.Transparent,
            };

            _mensagem.Text = $"#{_registro.Id}  -  {_registro.TipoRotulo}";
            _mensagem.Font = Tema.F(9f);
            _mensagem.ForeColor = ColorTranslator.FromHtml("#A8BAD4");
            _mensagem.AutoSize = true;
            _mensagem.Location = new Point(24, 37);
            _mensagem.BackColor = Color.Transparent;

            var fechar = new BotaoModerno
            {
                Text = "x",
                Width = 30,
                Height = 30,
                Raio = 15,
                Font = Tema.F(9f, FontStyle.Bold),
                CorFundoPadrao = ColorTranslator.FromHtml("#1B3A63"),
                CorFundoHover = Tema.Perigo,
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
            };
            fechar.Location = new Point(topo.Width - 52, 16);
            fechar.Click += (_, _) => Close();
            topo.Resize += (_, _) => fechar.Left = topo.Width - 52;

            topo.Controls.Add(titulo);
            topo.Controls.Add(_mensagem);
            topo.Controls.Add(fechar);
            return topo;
        }

        private Control CriarRodape()
        {
            var painel = new Panel { Dock = DockStyle.Fill, BackColor = Tema.FundoApp };

            var fluxo = new FlowLayoutPanel
            {
                Dock = DockStyle.Right,
                Width = 340,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 16, 22, 0),
                BackColor = Tema.FundoApp,
            };

            _salvar.Text = "Salvar alterações";
            _salvar.Width = 168;
            _salvar.Height = 44;

            _cancelar.Text = "Cancelar";
            _cancelar.Width = 130;
            _cancelar.Height = 44;
            _cancelar.Font = Tema.F(9.75f, FontStyle.Bold);
            _cancelar.CorFundoPadrao = Color.White;
            _cancelar.CorFundoHover = Tema.Fantasma;
            _cancelar.CorTextoPadrao = Tema.Tinta;
            _cancelar.CorBorda = Tema.LinhaForte;

            _salvar.Click += Salvar;
            _cancelar.Click += (_, _) => Close();

            fluxo.Controls.Add(_salvar);
            fluxo.Controls.Add(_cancelar);
            painel.Controls.Add(fluxo);
            return painel;
        }

        private async void Salvar(object? sender, EventArgs e)
        {
            if (!_editor.Validar(out string erro))
            {
                MessageBox.Show(erro, "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var dados = _editor.Coletar();
            dados.Id = _registro.Id;

            _salvar.Enabled = false;
            Cursor = Cursors.WaitCursor;
            try
            {
                await RelatorioRepository.AtualizarAsync(dados, _editor.ImagensRemovidas, _editor.NovasImagens);
                Salvo = true;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Não foi possível salvar as alterações.\n\n{ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
                _salvar.Enabled = true;
            }
        }

        // ----- arrastar a janela sem barra de título -----

        private const int WM_NCLBUTTONDOWN = 0xA1;
        private const int HTCAPTION = 0x2;

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, int wParam, int lParam);

        private void ArrastarJanela(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;
            ReleaseCapture();
            SendMessage(Handle, WM_NCLBUTTONDOWN, HTCAPTION, 0);
        }
    }
}
