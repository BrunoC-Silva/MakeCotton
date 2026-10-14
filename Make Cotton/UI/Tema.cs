using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Make_Cotton.UI
{
    /// <summary>
    /// Paleta e tipografia únicas das telas de Relatórios.
    /// Mantém o "DNA" navy do Make Cotton, mas com um acabamento mais moderno
    /// (cards claros, cantos arredondados, cor de acento azul).
    /// </summary>
    internal static class Tema
    {
        public static readonly Color FundoApp = ColorTranslator.FromHtml("#EEF2F8");
        public static readonly Color Card = Color.White;
        public static readonly Color TopBar = ColorTranslator.FromHtml("#0F1D33");
        public static readonly Color TopBar2 = ColorTranslator.FromHtml("#16294A");
        public static readonly Color Tinta = ColorTranslator.FromHtml("#1D2A3D");
        public static readonly Color Suave = ColorTranslator.FromHtml("#5D6E88");
        public static readonly Color Linha = ColorTranslator.FromHtml("#DCE4EF");
        public static readonly Color LinhaForte = ColorTranslator.FromHtml("#C3D0E2");
        public static readonly Color Primaria = ColorTranslator.FromHtml("#2E6BE6");
        public static readonly Color PrimariaHover = ColorTranslator.FromHtml("#245BC9");
        public static readonly Color Fantasma = ColorTranslator.FromHtml("#EAEFF7");
        public static readonly Color FantasmaHover = ColorTranslator.FromHtml("#DCE4F1");
        public static readonly Color Perigo = ColorTranslator.FromHtml("#D8384F");
        public static readonly Color PerigoHover = ColorTranslator.FromHtml("#B62A40");
        public static readonly Color InconformeBg = ColorTranslator.FromHtml("#FCE9EC");
        public static readonly Color InconformeFg = ColorTranslator.FromHtml("#BE2A3C");
        public static readonly Color DevolucaoBg = ColorTranslator.FromHtml("#FCF1DF");
        public static readonly Color DevolucaoFg = ColorTranslator.FromHtml("#A96A0B");
        public static readonly Color OkBg = ColorTranslator.FromHtml("#E4F5EC");
        public static readonly Color OkFg = ColorTranslator.FromHtml("#1B7D4F");

        public const string FamiliaFonte = "Segoe UI";
        public const string FamiliaSemibold = "Segoe UI Semibold";

        public static Font F(float tamanho, FontStyle estilo = FontStyle.Regular)
            => new Font(FamiliaFonte, tamanho, estilo);

        public static GraphicsPath CaminhoArredondado(Rectangle r, int raio)
        {
            var caminho = new GraphicsPath();
            if (raio <= 0 || r.Width <= 1 || r.Height <= 1)
            {
                caminho.AddRectangle(r);
                return caminho;
            }
            int d = Math.Min(raio * 2, Math.Min(r.Width, r.Height));
            caminho.AddArc(r.X, r.Y, d, d, 180, 90);
            caminho.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            caminho.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            caminho.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            caminho.CloseFigure();
            return caminho;
        }

        public static void AplicarRegiao(Control c, int raio)
        {
            if (c.Width <= 0 || c.Height <= 0) return;
            using var caminho = CaminhoArredondado(new Rectangle(0, 0, c.Width, c.Height), raio);
            c.Region = new Region(caminho);
        }
    }

    /// <summary>Painel com cantos arredondados, borda opcional e fundo próprio.</summary>
    internal class PainelArredondado : Panel
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Raio { get; set; } = 12;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CorFundo { get; set; } = Tema.Card;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CorBorda { get; set; } = Color.Transparent;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int EspessuraBorda { get; set; } = 1;

        public PainelArredondado()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = CorFundo;
            Padding = new Padding(1);
        }

        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            Tema.AplicarRegiao(this, Raio);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Tema.AplicarRegiao(this, Raio);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using var caminho = Tema.CaminhoArredondado(r, Raio);
            using (var br = new SolidBrush(BackColor))
                e.Graphics.FillPath(br, caminho);
            if (CorBorda.A > 0 && EspessuraBorda > 0)
            {
                using var caneta = new Pen(CorBorda, EspessuraBorda);
                e.Graphics.DrawPath(caneta, caminho);
            }
            base.OnPaint(e);
        }
    }

    /// <summary>Botão "chapado" arredondado, com estados de hover/pressed/desabilitado.</summary>
    internal class BotaoModerno : Button
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int Raio { get; set; } = 9;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CorFundoPadrao { get; set; } = Tema.Primaria;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CorFundoHover { get; set; } = Tema.PrimariaHover;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CorTextoPadrao { get; set; } = Color.White;
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color CorBorda { get; set; } = Color.Transparent;

        private bool _hover;
        private bool _pressionado;

        public BotaoModerno()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = Tema.F(9.75f, FontStyle.Bold);
            Cursor = Cursors.Hand;
            UseVisualStyleBackColor = false;
            BackColor = Color.Transparent;
            Height = 42;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            _hover = true; Invalidate(); base.OnMouseEnter(e);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            _hover = false; _pressionado = false; Invalidate(); base.OnMouseLeave(e);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            _pressionado = true; Invalidate(); base.OnMouseDown(e);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            _pressionado = false; Invalidate(); base.OnMouseUp(e);
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            Invalidate(); base.OnEnabledChanged(e);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Color fundo;
            Color tinta;
            if (!Enabled)
            {
                fundo = ColorTranslator.FromHtml("#CBD5E3");
                tinta = ColorTranslator.FromHtml("#8B98AC");
            }
            else if (_pressionado)
            {
                fundo = ControlPaint.Dark(CorFundoHover, 0.06f);
                tinta = CorTextoPadrao;
            }
            else if (_hover)
            {
                fundo = CorFundoHover;
                tinta = CorTextoPadrao;
            }
            else
            {
                fundo = CorFundoPadrao;
                tinta = CorTextoPadrao;
            }

            var r = new Rectangle(0, 0, Width - 1, Height - 1);
            using var caminho = Tema.CaminhoArredondado(r, Raio);
            using (var br = new SolidBrush(fundo))
                e.Graphics.FillPath(br, caminho);
            if (CorBorda.A > 0)
            {
                using var caneta = new Pen(CorBorda);
                e.Graphics.DrawPath(caneta, caminho);
            }

            TextRenderer.DrawText(e.Graphics, Text, Font, r, tinta,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    /// <summary>Campo de texto "moderno": caixa arredondada com placeholder e foco destacado.</summary>
    internal class CaixaCampo : PainelArredondado
    {
        public TextBox Campo { get; }
        private bool _focado;
        private readonly bool _multilinha;

        public CaixaCampo(string placeholder, bool multilinha = false, int altura = 42)
        {
            Raio = 9;
            CorBorda = Tema.Linha;
            EspessuraBorda = 1;
            BackColor = Color.White;
            CorFundo = Color.White;
            Height = altura;
            _multilinha = multilinha;

            Campo = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = Tema.F(10.5f),
                ForeColor = Tema.Tinta,
                BackColor = Color.White,
                PlaceholderText = placeholder,
                Multiline = multilinha,
            };

            if (multilinha)
            {
                Padding = new Padding(12, 10, 12, 10);
                Campo.Dock = DockStyle.Fill;
                Campo.ScrollBars = ScrollBars.Vertical;
            }
            else
            {
                Padding = new Padding(12, 0, 12, 0);
                Campo.AutoSize = false;
                Campo.Height = 24;
                Campo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            }

            Controls.Add(Campo);

            Campo.GotFocus += (_, _) => { _focado = true; Invalidate(); };
            Campo.LostFocus += (_, _) => { _focado = false; Invalidate(); };

            Resize += (_, _) => PosicionarCampo();
        }

        private void PosicionarCampo()
        {
            if (_multilinha) return;
            Campo.Left = Padding.Left;
            Campo.Top = Math.Max(0, (Height - Campo.Height) / 2);
            Campo.Width = Math.Max(10, Width - Padding.Left - Padding.Right);
        }

        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            PosicionarCampo();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            CorBorda = _focado ? Tema.Primaria : Tema.Linha;
            EspessuraBorda = _focado ? 2 : 1;
            base.OnPaint(e);
        }
    }

    /// <summary>Caixa de seleção com aparência limpa (sem o 3D clássico do Windows).</summary>
    internal class ComboModerno : ComboBox
    {
        public ComboModerno()
        {
            DropDownStyle = ComboBoxStyle.DropDownList;
            FlatStyle = FlatStyle.Flat;
            DrawMode = DrawMode.OwnerDrawFixed;
            ItemHeight = 26;
            Font = Tema.F(10.5f);
            ForeColor = Tema.Tinta;
            BackColor = Color.White;
            IntegralHeight = false;
            DropDownHeight = 160;
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= Items.Count) return;

            bool selecionado = (e.State & DrawItemState.Selected) != 0;
            bool destaque = selecionado && (e.State & DrawItemState.ComboBoxEdit) == 0;

            using (var pincel = new SolidBrush(destaque ? Tema.Primaria : Color.White))
                e.Graphics.FillRectangle(pincel, e.Bounds);

            var area = new Rectangle(e.Bounds.X + 10, e.Bounds.Y, e.Bounds.Width - 10, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, Items[e.Index]?.ToString() ?? string.Empty, Font, area,
                destaque ? Color.White : Tema.Tinta,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}