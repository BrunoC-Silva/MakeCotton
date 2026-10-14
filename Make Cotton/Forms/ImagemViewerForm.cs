using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace Make_Cotton
{
    /// <summary>Janela simples para ampliar uma imagem anexada. Duplo clique alterna ajustar/100%.</summary>
    internal sealed class ImagemViewerForm : Form
    {
        private readonly MemoryStream _stream;
        private readonly Image _imagem;
        private readonly PictureBox _quadro = new();

        public ImagemViewerForm(byte[] dados, string titulo)
        {
            _stream = new MemoryStream(dados);
            _imagem = Image.FromStream(_stream);

            Text = $"{titulo}   -   {_imagem.Width}x{_imagem.Height}";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.Sizable;
            MinimumSize = new Size(420, 340);
            Size = new Size(1000, 720);
            BackColor = ColorTranslator.FromHtml("#0D1626");
            KeyPreview = true;

            _quadro.Dock = DockStyle.Fill;
            _quadro.SizeMode = PictureBoxSizeMode.Zoom;
            _quadro.BackColor = ColorTranslator.FromHtml("#0D1626");
            _quadro.Image = _imagem;
            _quadro.Dock = DockStyle.Fill;

            var dica = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 26,
                Text = "Duplo clique alterna entre ajustar a janela e tamanho real  -  Esc fecha",
                ForeColor = ColorTranslator.FromHtml("#8FA3BF"),
                BackColor = ColorTranslator.FromHtml("#0D1626"),
                Font = new Font("Segoe UI", 8.5f),
                TextAlign = ContentAlignment.MiddleCenter,
            };

            Controls.Add(_quadro);
            Controls.Add(dica);
            _quadro.BringToFront();

            _quadro.DoubleClick += (_, _) => AlternarZoom();
            KeyDown += (_, e) =>
            {
                if (e.KeyCode == Keys.Escape) Close();
                if (e.KeyCode == Keys.Z) AlternarZoom();
            };
        }

        private void AlternarZoom()
        {
            if (_quadro.SizeMode == PictureBoxSizeMode.Zoom)
            {
                _quadro.SizeMode = PictureBoxSizeMode.AutoSize;
                _quadro.Dock = DockStyle.None;
                _quadro.Left = 0;
                _quadro.Top = 0;
                AutoScroll = true;
            }
            else
            {
                _quadro.Dock = DockStyle.Fill;
                _quadro.SizeMode = PictureBoxSizeMode.Zoom;
                AutoScroll = false;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _quadro.Image = null;
                _imagem.Dispose();
                _stream.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
