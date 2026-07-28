using Org.BouncyCastle.Tls;
using ReaLTaiizor.Controls;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Make_Cotton
{
    public partial class Form1 : Form
    {
        MathHVI mathHVI = new MathHVI();
        TextFormat formatText = new TextFormat();
        SendResults sendResults = new SendResults();
        ClipBoardClass clipBoard = new ClipBoardClass();
        Warning warn = new Warning();
        private Random random = new Random();
        public List<DungeonTextBox> minhasetiquetas = new List<DungeonTextBox>();
        private Dictionary<string, int> dadosArmazenados = new Dictionary<string, int>();
        public int maquinaSelecionada = 1;
        private int quantidadeDeEtiquetas = 0;

        public Form1()
        {
            
            Clipboard.Clear();
            AddClipboardFormatListener(this.Handle); // Registra na hora que o Form cria
            InitializeComponent();
            duvidaAuto.Click += warn.duvidaAuto;
            micMin.Validated += TextFormat.ValidarTexto_3_2;
            micMax.Validated += TextFormat.ValidarTexto_3_2;
            uhmlMin.Validated += TextFormat.ValidarTexto_4_1;
            uhmlMax.Validated += TextFormat.ValidarTexto_4_1;
            bMin.Validated += TextFormat.ValidarTexto_2_1;
            bMax.Validated += TextFormat.ValidarTexto_2_1;
            uiMin.Validated += TextFormat.ValidarTexto_3_1;
            uiMax.Validated += TextFormat.ValidarTexto_3_1;
            strMin.Validated += TextFormat.ValidarTexto_3_1;
            strMax.Validated += TextFormat.ValidarTexto_3_1;
            rdMin.Validated += TextFormat.ValidarTexto_3_1;
            rdMax.Validated += TextFormat.ValidarTexto_3_1;
            DATA.Validated += TextFormat.DateFormat;
            hourBox.Validated += TextFormat.HourFormat;


        }
        #region COPY LOGIC
        private void showList(object sender, EventArgs e)
        {
           numEtiquetas.Enabled = false;
            int quantidade = 0;
           for(int i = 0; i < HistoricoCopias.Count; i++)
            {
                MessageBox.Show("OPA");
                DungeonTextBox novotxtcustom = new DungeonTextBox();

                novotxtcustom.Name = "txtDinamico_" + i;
                novotxtcustom.Width = 180;
                novotxtcustom.Height = 25;
                novotxtcustom.Leave += VerificarTagsDuplicada;
                if (int.TryParse(HistoricoCopias[i], out int number))
                {
                    novotxtcustom.Text = $"{number}";
                }

                posicaoLeft = 7 + (minhasetiquetas.Count % 3) * 200;
                posicaoTop = (minhasetiquetas.Count / 3) * 35;

                novotxtcustom.Left = posicaoLeft;
                novotxtcustom.Top = 40 + posicaoTop;

                pnlEtiquetas.Controls.Add(novotxtcustom);
                minhasetiquetas.Add(novotxtcustom);
                quantidade++;
            }
            HistoricoCopias.Clear();
            Clipboard.Clear();

            quantidadeDeEtiquetas = quantidade;
            bool vazio = false;

            for (int i = 0; i < minhasetiquetas.Count; i++)
            {
                if (minhasetiquetas[i].Text == "")
                {
                    vazio = true;
                }
            }
            if (minhasetiquetas.Count < 1 || vazio == true)
            {
                MessageBox.Show(
                this,
                "[ERROR 1002] O Valor da etiqueta não pode ser NULO!",
                "Atenção - Make Cotton",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
                );
            }
            else
            {
                MessageBox.Show(this, $"Quantidade de Etiquetas Geradas [ {quantidadeDeEtiquetas} ]");
                UnlockMetricsGroup();
                maquinaSelecionada = SaveAutoMaquinas(selectmaq.Text);
                saveChecked();
            }
        }

        [DllImport("user32.dll")]
        private static extern bool AddClipboardFormatListener(IntPtr hwnd);

        public List<string> HistoricoCopias { get; } = new();

        // Receptor de mensagens do Windows
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            // 0x031D = Mensagem de Ctrl+C do Windows
            if (m.Msg == 0x031D && Clipboard.ContainsText())
            {
                try
                {
                    string txt = Clipboard.GetText();

                    // Só adiciona se for diferente do último item da lista
                    if (HistoricoCopias.Count == 0 || HistoricoCopias[^1] != txt)
                    {
                        HistoricoCopias.Add(txt);
                    }
                }
                catch { /* Ignora se a clipboard estiver ocupada */ }
            }
        }
        #endregion
        public void ArmazenarDados()
        {
            string numeroOS = OS.Text;
            int numeroEtiquetas = minhasetiquetas.Count;
            if (dadosArmazenados.ContainsKey(numeroOS))
            {
                int dadoAnterior = dadosArmazenados[numeroOS];
                MessageBox.Show($"[ATENÇÃO] A OS {numeroOS} JÁ FOI MODIFICADA: {dadosArmazenados[numeroOS]} VEZES.");
                dadoAnterior += numeroEtiquetas;
                dadosArmazenados.Remove(numeroOS);
                dadosArmazenados.Add(numeroOS, dadoAnterior);
            }
            else
            {
                dadosArmazenados.Add(numeroOS, numeroEtiquetas);
            }

        }
        #region UNLOCK REGION

        public void LockAll()
        {
            tags.Enabled = false;
            metriLabel.Enabled = false;
            insertBox.Enabled = false;
        }

        public void UnlockTagGroup(object sender, EventArgs e)
        {
            if (OS.Text.Length == 6)
            {
                tags.Enabled = true;
                insertBox.Enabled = true;

            }
        }

        public void UnlockMetricsGroup()
        {
            metriLabel.Enabled = true;
            DATA.Enabled = true;
            hourBox.Enabled = true;
        }

        public void UnlockDateandHour(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(OS.Text) || OS.Text.Length < 6)
            {
                MessageBox.Show("Valor de OS Inválido!");
            }
        }

        public void UnlockFinishButton()
        {
            Finish.Enabled = true;
        }
        #endregion
        private void UserLogin(object sender, EventArgs e)
        {
            if (password.Text == "myuseradminpassword")
            {
                Loginacess.Visible = false;
                Loginacess.Enabled = false;
                Loginacess.Dispose();
            }
        }
        public void FormatarTextBox(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;
            }

        }
        #region GERAR ETIQUETAS

        int quantidadeanterior = 0;
        int i = 0;
        int posicaoTop = 0;
        int posicaoLeft = 27;

        //SELECT AND CREATE DETERMINATED NUMBER OF LABELS
        /// <summary>
        /// Logica para geração de ETIQUETAS.
        /// </summary>
        /// <param name="sender">RECEBE O CLICK</param>
        /// <param name="e"></param>
        /// 
        private void GerarEtiquetas(object sender, EventArgs e)
        {
            autoInsert.Enabled = false;

            int quantidade = (int)numEtiquetas.Value;

            if (sender is HopeNumeric numeric)
            {

                var a = numeric.Text;
                int.TryParse(a, out int value);
                quantidade = value;
            }

            if (quantidade > quantidadeanterior)
            {
                DungeonTextBox novotxtcustom = new DungeonTextBox();

                novotxtcustom.Name = "txtDinamico_" + i++;
                novotxtcustom.Width = 180;
                novotxtcustom.Height = 25;
                novotxtcustom.Leave += VerificarTagsDuplicada;

                posicaoLeft = 7 + (minhasetiquetas.Count % 3) * 200;
                posicaoTop = (minhasetiquetas.Count / 3) * 35;

                novotxtcustom.Left = posicaoLeft;
                novotxtcustom.Top = 40 + posicaoTop;

                pnlEtiquetas.Controls.Add(novotxtcustom);
                minhasetiquetas.Add(novotxtcustom);
            }
            else if (quantidade < quantidadeanterior)
            {
                if (minhasetiquetas.Count > 0)
                {
                    pnlEtiquetas.Controls.RemoveAt(pnlEtiquetas.Controls.Count - 1);
                    minhasetiquetas.RemoveAt(minhasetiquetas.Count - 1);
                    i--;
                }
            }
            quantidadeanterior = quantidade;

        }
        #endregion  
        //---------------------------------------------------------------------
        private void VerificarTagsDuplicada(object sender, EventArgs e)
        {
            var color = pnlEtiquetas.BackColor;
            var color2 = pnlEtiquetas.ForeColor;

            for (int i = 0; i < pnlEtiquetas.Controls.Count; i++)
            {
                pnlEtiquetas.Controls[i].BackColor = color;
                pnlEtiquetas.Controls[i].ForeColor = color2;
            }

            if (sender is DungeonTextBox textbox)
            {
                bool duplicadoEncontrado = false;
                var a = textbox.Text;
                for (int i = 0; i < minhasetiquetas.Count; i++)
                {
                    if (minhasetiquetas[i] != textbox && minhasetiquetas[i].Text == a && minhasetiquetas[i].Text != "")
                    {
                        pnlEtiquetas.Controls[i].BackColor = Color.Red;
                        pnlEtiquetas.Controls[i].ForeColor = Color.Green;
                        MessageBox.Show(
                        this,
                        "[ERROR 1003] Etiqueta duplicada IDENTIFICADA!",
                        "Atenção - Make Cotton",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                        );
                        duplicadoEncontrado = true;
                    }
                }

                if (duplicadoEncontrado)
                {
                    textbox.BackColor = Color.Red;
                    textbox.ForeColor = Color.Green;
                }
            }
        }
        private void ConfirmarEnviodeEtiquetas(object sender, EventArgs e)
        {
            //returns the number of labels generated
            quantidadeDeEtiquetas = (int)numEtiquetas.Value;
            bool vazio = false;

            for (int i = 0; i < minhasetiquetas.Count; i++)
            {
                if (minhasetiquetas[i].Text == "")
                {
                    vazio = true;
                }
            }
            if (minhasetiquetas.Count < 1 || vazio == true)
            {
                MessageBox.Show(
                this,
                "[ERROR 1002] O Valor da etiqueta não pode ser NULO!",
                "Atenção - Make Cotton",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
                );
            }
            else
            {
                MessageBox.Show(this, $"Quantidade de Etiquetas Geradas [ {quantidadeDeEtiquetas} ]");
                UnlockMetricsGroup();
                maquinaSelecionada = SaveAutoMaquinas(selectmaq.Text);
                saveChecked();
            }

        }
        private int SaveAutoMaquinas(string text)
        {
            int salvarMaquina = 1;
            switch (text)
            {
                case "[Auto] Uster [1]": salvarMaquina = 1; break;
                case "[Auto] Premier [2]": salvarMaquina = 2; break;
                case "[Auto] Premier [3]": salvarMaquina = 3; break;
                case "[Auto] Premier [4]": salvarMaquina = 4; break;
                case "[Auto] Premier [5]": salvarMaquina = 5; break;
                case "[Auto] Premier [6]": salvarMaquina = 6; break;
            }
            return salvarMaquina;
        }
        private void saveChecked()
        {
            if (maquinaSelecionada >= 1 && selectmaq.Text != "[Manual] Uster" && selectmaq.Text != "[Manual] Premier")
            {
                saveauto.Checked = true;
                saveauto.Enable = false;
                MessageBox.Show("Selecionado: [Save Automatico]");
            }
            else
            {
                saveauto.Checked = false;
                saveauto.Enable = false;
                MessageBox.Show("Selecionado: [Save Manual]");
            }
        }
        private void AutoSelecionarTodoTexto(object sender, EventArgs e)
        {
            if (sender is TextBox textbox)
            {
                textbox.SelectAll();
            }
        }

        #region FINALIZAR E ENVIAR ARQUIVOS
        //calculate and generates archive button
        private void btnGerarArquivo_Click(object sender, EventArgs e)
        {
            resultsSend.btnGerarArquivo_Click(this);
            numEtiquetas.Enabled = true;
            autoInsert.Enabled = true;
        }
        #endregion
        //----------------------------END FINISH AND SEND ARCHIRVE LOGIC----------------------------------------------
        #region LIMPEZA LÓGICA
        public void Clean_Finish()
        {
            minhasetiquetas.Clear();
            pnlEtiquetas.Controls.Clear();
            quantidadeDeEtiquetas = 0;
            numEtiquetas.Text = "";
            numEtiquetas.Value = 0;
            saveauto.Checked = false;
            maquinaSelecionada = 0;
        }

        public void Clean_Click(object sender, EventArgs e)
        {
            LockAll();
            minhasetiquetas.Clear();
            pnlEtiquetas.Controls.Clear();
            quantidadeDeEtiquetas = 0;
            numEtiquetas.Text = "";
            numEtiquetas.Value = 0;
            saveauto.Checked = false;
            maquinaSelecionada = 0;

            OS.Text = "";
            DATA.Text = "";
            hourBox.Text = "";
            selectmaq.SelectedIndex = -1;
            selectmaq.SelectedValue = -1;

            MessageBox.Show("Controles Limpos.");
            foreach (Control ctrl in metriLabel.Controls)
            {
                if (ctrl is CyberGroupBox)
                {
                    foreach (Control tx in ctrl.Controls)
                    {
                        if (tx is TextBox)
                        {
                            tx.Text = string.Empty;
                        }
                    }
                }
            }
        }

        #endregion
    }
}
