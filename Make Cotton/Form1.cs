using Org.BouncyCastle.Tls;
using ReaLTaiizor.Controls;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Make_Cotton
{
    public partial class Form1 : Form
    {
        #region Variaveis e Instancias
        public static Form1 Instance { get; private set; }
        SendResults sendResults = new SendResults();
        private Random random = new Random();
        public List<DungeonTextBox> minhasetiquetas = new List<DungeonTextBox>();
        public Dictionary<string, int> dadosArmazenados = new Dictionary<string, int>();
        public int maquinaSelecionada = 1;
        private List<string> dadosExportados = new List<string>();
        public int quantidadeDeEtiquetas = 0;
        private string arquivo;
        private string mensagem;
        public int fardosAnalisados = 0;
        private bool historicoCopiasCompleto = true;
        int contarEtiquetas = 0;
        #endregion
        public Form1()
        {
            this.AutoSize = true;
            this.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Clipboard.Clear();
            AddClipboardFormatListener(this.Handle);


            using (var loginForm = new LoginForm())
            {
                // Exibe como diálogo modal
                var result = loginForm.ShowDialog();

                if (result == DialogResult.OK)
                {
                    // Usuário logou com sucesso
                }
            }

            if (TextFormat.logar == true)
            {
                InitializeComponent();

                Instance = this;

                TextFormat.ativarForm(this);

                //Events
                OS.TextChanged += LockAndUnlockMethods.OSUnlockMachines;

                //Param
                micMax.Leave += DuplicarValor;
                uhmlMax.Leave += DuplicarValor;
                uiMax.Leave += DuplicarValor;
                strMax.Leave += DuplicarValor;
                rdMax.Leave += DuplicarValor;
                bMax.Leave += DuplicarValor;
                areaMax.Leave += DuplicarValor;
                OS.Leave += LockAndUnlockMethods.leaveOS;

                selectmaq.Click += SelecionarMaq;
                autoInsert.ForeColor = Color.Black;
                RESET.ForeColor = Color.Black;

                //Validated
                micMin.Validated += TextFormat.ValidarTexto_3_2;
                micMax.Validated += TextFormat.ValidarTexto_3_2;
                uhmlMin.Validated += TextFormat.ValidarTexto_4_1;
                uhmlMax.Validated += TextFormat.ValidarTexto_4_1;

                bMin.Leave += b;

                uiMin.Validated += TextFormat.ValidarTexto_3_1;
                uiMax.Validated += TextFormat.ValidarTexto_3_1;
                strMin.Validated += TextFormat.ValidarTexto_3_1;
                strMax.Validated += TextFormat.ValidarTexto_3_1;
                rdMin.Validated += TextFormat.ValidarTexto_3_1;
                rdMax.Validated += TextFormat.ValidarTexto_3_1;
                DATA.Validated += TextFormat.DateFormat;
                hourBox.Validated += TextFormat.HourFormat;
            }
        }
        private void b(object sender, EventArgs e)
        {
            if (bMin.Text.Length <= 2)
            {
                bMin.MaxLength = 2;
                bMax.MaxLength = 2;

                bMin.Validated += TextFormat.ValidarTexto_2_1;
                bMax.Validated += TextFormat.ValidarTexto_2_1;
            }
            if (bMin.Text.Length == 3)
            {
                bMin.MaxLength = 3;
                bMax.MaxLength = 3;

                bMin.Validated += TextFormat.ValidarTexto_3_1;
                bMax.Validated += TextFormat.ValidarTexto_3_1;

            }
        }
        //VERIFIY DUPLICATED, DEFINED OR NOT
        private void DuplicarValor(object sender, EventArgs e)
        {
            if (sender is TextBox textbox)
            {
                if (String.IsNullOrEmpty(textbox.Text))
                {
                    switch (textbox.Name)
                    {
                        case "micMax": micDuplicate.ForeColor = Color.Red; micDefinidatext.Text = "● Não definida"; micDefinidatext.ForeColor = Color.Red; micMax.Text = micMin.Text; break;
                        case "uhmlMax": lenDuplicate.ForeColor = Color.Red; lenDefinidatext.Text = "● Não definida"; lenDefinidatext.ForeColor = Color.Red; uhmlMax.Text = uhmlMin.Text; break;
                        case "uiMax": unfDuplicate.ForeColor = Color.Red; unfDefinidatext.Text = "● Não definida"; unfDefinidatext.ForeColor = Color.Red; uiMax.Text = uiMin.Text; break;
                        case "strMax": strDuplicate.ForeColor = Color.Red; strDefinidatext.Text = "● Não definida"; strDefinidatext.ForeColor = Color.Red; strMax.Text = strMin.Text; break;
                        case "rdMax": rdDuplicate.ForeColor = Color.Red; rdDefinidatext.Text = "● Não definida"; rdDefinidatext.ForeColor = Color.Red; rdMax.Text = rdMin.Text; break;
                        case "bMax": bDuplicate.ForeColor = Color.Red; bDefinidatext.Text = "● Não definida"; bDefinidatext.ForeColor = Color.Red; bMax.Text = bMin.Text; break;
                        case "areaMax": areaDuplicate.ForeColor = Color.Red; areaDefinidatext.Text = "● Não definida"; areaDefinidatext.ForeColor = Color.Red; areaMax.Text = areaMin.Text; break;
                    }
                }
                else
                {
                    switch (textbox.Name)
                    {
                        case "micMax": micDefinidatext.ForeColor = Color.Green; micDefinidatext.Text = "● Definido"; micDuplicate.ForeColor = Color.Green; break;
                        case "uhmlMax": lenDefinidatext.ForeColor = Color.Green; lenDefinidatext.Text = "● Definido"; lenDuplicate.ForeColor = Color.Green; break;
                        case "uiMax": unfDefinidatext.ForeColor = Color.Green; unfDefinidatext.Text = "● Definido"; unfDuplicate.ForeColor = Color.Green; break;
                        case "strMax": strDefinidatext.ForeColor = Color.Green; strDefinidatext.Text = "● Definido"; strDuplicate.ForeColor = Color.Green; break;
                        case "rdMax": rdDefinidatext.ForeColor = Color.Green; rdDefinidatext.Text = "● Definido"; rdDuplicate.ForeColor = Color.Green; break;
                        case "bMax": bDefinidatext.ForeColor = Color.Green; bDefinidatext.Text = "● Definido"; bDuplicate.ForeColor = Color.Green; break;
                        case "areaMax": areaDefinidatext.ForeColor = Color.Green; areaDefinidatext.Text = "● Definido"; areaDuplicate.ForeColor = Color.Green; break;
                    }
                }

            }
        }
        //DELET ARCHIVES FROM USTER > LOGS
        private void DeletFilesButton(object sender, EventArgs e)
        {
            try
            {
                int filesDeletedcount = 0;
                string directoryPath = @"Z:\Uster\Log";

                string[] txtFiles = Directory.GetFiles(directoryPath, "*.txt");
                string[] h1Files = Directory.GetFiles(directoryPath, "*.H1");

                foreach (string files in txtFiles)
                {
                    File.Delete(files);
                    filesDeletedcount++;
                }

                foreach (string files in h1Files)
                {
                    File.Delete(files);
                    filesDeletedcount++;
                }

                MessageBox.Show(
                $"Arquivos limpos! : [{filesDeletedcount}]",
                "Atenção - Make Cotton",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
                );

            }
            catch
            {
                MessageBox.Show("Caminho Inválido!");
            }
        }

        #region TOP SCREEN MOVE WITH MOUSEDOWN EVENT
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private static extern void ReleaseCapture();

        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private static extern void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);
        private void MoverForm()
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
        private void barraTopo_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                MoverForm();
            }
        }
        #endregion
        /* HELP BUTTON [DISABLED]
        private void telaDeTermos(object sender, EventArgs e)
        {
            LoginForm tela = new LoginForm();

            // Configura os GroupBoxes no LoginForm que vai abrir
            tela.Loginacess.Visible = false;
            tela.telaDeAjuda.Enabled = true;
            tela.telaDeAjuda.Visible = true;
            tela.telaDeAjuda.BringToFront();

            // Abre a janela de ajuda em cima do Form1
            tela.ShowDialog();
        }
        */
        #region IMPORT AND EXPORT BUTTONS
        private void importarDadosParam(object sender, EventArgs e)
        {
            List<string> mensagemLinha = new List<string>();
            List<string> minhaoutralista = new List<string>();
            using (OpenFileDialog openFile = new OpenFileDialog())
            {
                openFile.Filter = "All files (*.*)|*.*|All files (*.*)|*.*";
                openFile.FilterIndex = 2;
                openFile.RestoreDirectory = true;
                if (openFile.ShowDialog() == DialogResult.OK)
                {
                    arquivo = openFile.FileName;
                }

                if (String.IsNullOrEmpty(arquivo))
                {
                    MessageBox.Show("Arquivo Inválido!");
                }
                else
                {
                    using (StreamReader texto = new StreamReader(arquivo))
                    {
                        while ((mensagem = texto.ReadLine()) != null)
                        {
                            mensagemLinha.Add(mensagem);
                        }
                    }
                }


                List<string> novaLista = new List<string>();

                foreach (string linha in mensagemLinha)
                {
                    // Divide a string atual onde houver vírgula
                    string[] partes = linha.Split(',');

                    foreach (string parte in partes)
                    {
                        // .Trim() remove espaços em branco sobressalentes
                        novaLista.Add(parte.Trim());
                    }

                    micMin.Text = novaLista[0];
                    micMax.Text = novaLista[1];
                    uhmlMin.Text = novaLista[2];
                    uhmlMax.Text = novaLista[3];
                    uiMin.Text = novaLista[4];
                    uiMax.Text = novaLista[5];
                    strMin.Text = novaLista[6];
                    strMax.Text = novaLista[7];
                    rdMin.Text = novaLista[8];
                    rdMax.Text = novaLista[9];
                    bMin.Text = novaLista[10];
                    bMax.Text = novaLista[11];
                    areaMin.Text = novaLista[12];
                    areaMax.Text = novaLista[13];

                }
            }
            MessageBox.Show($"[IMPORTAÇÃO] | Arquivos importados!");
        }
        private void exportarDadosParam(object sender, EventArgs e)
        {
            string dadosEnviados = "";

            dadosExportados.Add(micMin.Text);
            dadosExportados.Add(micMax.Text);
            dadosExportados.Add(uhmlMin.Text);
            dadosExportados.Add(uhmlMax.Text);
            dadosExportados.Add(uiMin.Text);
            dadosExportados.Add(uiMax.Text);
            dadosExportados.Add(strMin.Text);
            dadosExportados.Add(strMax.Text);
            dadosExportados.Add(rdMin.Text);
            dadosExportados.Add(rdMax.Text);
            dadosExportados.Add(bMin.Text);
            dadosExportados.Add(bMax.Text);
            dadosExportados.Add(areaMin.Text);
            dadosExportados.Add(areaMax.Text);

            foreach (string i in dadosExportados)
            {
                dadosEnviados += $"{i},";
            }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "Arquivos de Texto (*.txt)|*.txt|Todos os arquivos (*.*)|*.*";
                dialog.FilterIndex = 1;
                dialog.FileName = $"";

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    string caminho = dialog.FileName;

                    File.WriteAllText(caminho, dadosEnviados, new System.Text.UTF8Encoding(false));

                    MessageBox.Show($"[EXPORTAÇÃO] | Arquivo Salvo!");
                }
            }
        }
        #endregion
        #region CLIPBOARD COPY LOGIC 
        [DllImport("user32.dll")]
        private static extern bool AddClipboardFormatListener(IntPtr hwnd);
        public List<string> HistoricoCopias { get; } = new();
        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == 0x031D && Clipboard.ContainsText())
            {
                try
                {
                    string txt = Clipboard.GetText();

                    if (!string.IsNullOrEmpty(txt) && !HistoricoCopias.Contains(txt) && !txt.Any(char.IsLetter) && HistoricoCopias.Count < 21)
                    {
                        HistoricoCopias.Add(txt);
                    }
                }
                catch (Exception e) { MessageBox.Show(e.Message); }
            }
        }
        #endregion
        #region GERAR ETIQUETAS
        private void AutoInsertTags(object sender, EventArgs e)
        {

            textoEtiquetasNaoGeradas.Visible = false;

            //Desativa a seleção manual de etiquetas. (NUMERICDOWNANDUP)
            numEtiquetas.Enabled = false;
            int quantidade = 0;

            for (int i = 0; i < HistoricoCopias.Count; i++)
            {
                if (HistoricoCopias[i].Length > 20)
                {
                    DungeonTextBox novotxtcustom = new DungeonTextBox();
                    novotxtcustom.Name = "txtDinamico_" + i;
                    novotxtcustom.Width = 220;
                    novotxtcustom.Height = 35;
                    novotxtcustom.Leave += VerificarTagsDuplicada;
                    novotxtcustom.Text = HistoricoCopias[i];

                    int indexAtual = minhasetiquetas.Count;

                    posicaoLeft = 12 + (indexAtual % 2) * 230;
                    posicaoTop = (indexAtual / 2) * 35;

                    novotxtcustom.Left = posicaoLeft;
                    novotxtcustom.Top = 60 + posicaoTop;
                    pnlEtiquetas.Controls.Add(novotxtcustom);
                    minhasetiquetas.Add(novotxtcustom);

                    quantidade++;

                    if (HistoricoCopias.Count > 20)
                    {
                        autoInsert.Enabled = false;
                    }
                }
            }
            // Limpar Clipboard e Historico de Copias
            HistoricoCopias.Clear();
            Clipboard.Clear();
            //adiciona a quantidadedeetiquetas a quantidade de etiquetas geradas.
            quantidadeDeEtiquetas = quantidade;
            contadorDeEtiquetas.Text = $"{contarEtiquetas += quantidade}";

        }
        private void FormatarTextBox(object sender, EventArgs e)
        {
            if (sender is Control control)
            {
                string textoLimpo = Regex.Replace(control.Text, @"[^0-9.]", "");

                if (control.Text != textoLimpo)
                {
                    control.Text = textoLimpo;
                }
            }

        }

        int quantidadeanterior = 0;
        int i = 0;
        int posicaoTop = 0;
        int posicaoLeft = 17;

        private void GerarEtiquetas(object sender, EventArgs e)
        {
            int quantidade = (int)numEtiquetas.Value;
            if (quantidade is > 0 and < 2)
            {
                textoEtiquetasNaoGeradas.Visible = false;
            }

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
                novotxtcustom.Width = 220;
                novotxtcustom.Height = 35;
                novotxtcustom.Leave += VerificarTagsDuplicada;
                novotxtcustom.TextChanged += FormatarTextBox;
                posicaoLeft = 12 + (minhasetiquetas.Count % 2) * 230;
                posicaoTop = (minhasetiquetas.Count / 2) * 35;
                contadorDeEtiquetas.Text = $"{numEtiquetas.Value}";
                novotxtcustom.Left = posicaoLeft;
                novotxtcustom.Top = 60 + posicaoTop;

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
                    contadorDeEtiquetas.Text = $"{numEtiquetas.Value}";

                }
            }
            quantidadeanterior = quantidade;
        }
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

                        Warning.Error1003();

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
            quantidadeDeEtiquetas = (int)numEtiquetas.Value + quantidadeDeEtiquetas;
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
                quantidadeDeEtiquetas = 0;
                Warning.Error1002();
            }
            else
            {
                LockAndUnlockMethods.ConfirmUnlockMetriLabel(this);
                maquinaSelecionada = SaveAutoMaquinas(selectmaq.Text);
                saveChecked();
            }

            LockAndUnlockMethods.LockOs(this);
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

                MessageBox.Show(
                $"Selecionado: [Save Automatico]\nQuantidade de Etiquetas Geradas [ {quantidadeDeEtiquetas} ]",
                "Atenção - Make Cotton",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
                );
                fardosAnalisados += quantidadeDeEtiquetas;
            }
            else
            {
                saveauto.Checked = false;
                saveauto.Enable = false;

                MessageBox.Show(
                $"Selecionado: [Save Manual]\nQuantidade de Etiquetas Geradas [ {quantidadeDeEtiquetas} ]",
                "Atenção - Make Cotton",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
                );
                fardosAnalisados += quantidadeDeEtiquetas;
            }
        }
        #endregion  
        private void AutoSelecionarTodoTexto(object sender, EventArgs e)
        {
            if (sender is TextBox textbox)
            {
                textbox.SelectAll();
            }
        }

        private void SelecionarMaq(object sender, EventArgs e)
        {
            if (selectmaq.Items.Count == 9)
            {
                selectmaq.Items.RemoveAt(0);
            }
        }
        #region FINALIZAR E ENVIAR ARQUIVOS
        //calculate and generates archive button
        private void btnGerarArquivo_Click(object sender, EventArgs e)
        {
            bool todosPreenchidos = true;

            foreach (Control ctrl in metriLabel.Controls)
            {
                if (ctrl is TextBox textbox)
                {
                    if (string.IsNullOrEmpty(textbox.Text))
                    {
                        textbox.BackColor = Color.Red;
                        todosPreenchidos = false;
                    }
                    else
                    {
                        textbox.BackColor = SystemColors.Window;
                    }
                }
            }

            if (!todosPreenchidos)
            {
                MessageBox.Show("Insira todos os parâmetros!");
                return;
            }

            resultsSend.btnGerarArquivo_Click(this);

            textoEtiquetasNaoGeradas.Visible = true;
            textoEtiquetasNaoGeradas.BringToFront();

        }
        private void ResetButtonClick(object sender, EventArgs e)
        {
            Clipboard.Clear();
            HistoricoCopias.Clear();
            minhasetiquetas.Clear();
            pnlEtiquetas.Controls.Clear();

            quantidadeDeEtiquetas = 0;
            numEtiquetas.Text = "";
            OS.Text = "";
            numEtiquetas.Value = 0;

            maquinaSelecionada = 0;

            selectmaq.SelectedIndex = -1;
            selectmaq.SelectedValue = -1;

            MessageBox.Show("Dados resetados.");

            numEtiquetas.Enabled = true;
            autoInsert.Enabled = true;
        }
        #endregion
        #region LIMPEZA LÓGICA
        private void DefinirTextosEstados()
        {
            micDefinidatext.ForeColor = Color.Gray;
            lenDefinidatext.ForeColor = Color.Gray;
            unfDefinidatext.ForeColor = Color.Gray;
            strDefinidatext.ForeColor = Color.Gray;
            rdDefinidatext.ForeColor = Color.Gray;
            bDefinidatext.ForeColor = Color.Gray;
            areaDefinidatext.ForeColor = Color.Gray;

            micDefinidatext.Text = "● Pendente";
            lenDefinidatext.Text = "● Pendente";
            unfDefinidatext.Text = "● Pendente";
            strDefinidatext.Text = "● Pendente";
            rdDefinidatext.Text = "● Pendente";
            bDefinidatext.Text = "● Pendente";
            areaDefinidatext.Text = "● Pendente";
        }
        public void Clean_Finish()
        {
            contadorDeEtiquetas.Text = "0";
            minhasetiquetas.Clear();
            
            for(int i = pnlEtiquetas.Controls.Count - 1; i >= 0; i--)
            {
                if (pnlEtiquetas.Controls[i] is DungeonTextBox textbox)
                {
                    textbox.Dispose();
                }
            }

            HistoricoCopias.Clear();
            quantidadeDeEtiquetas = 0;
            numEtiquetas.Text = "";
            numEtiquetas.Value = 0;
            saveauto.Checked = false;
            maquinaSelecionada = 0;

            DefinirTextosEstados();
        }
        public void Clean_Click(object sender, EventArgs e)
        {

            autoInsert.Enabled = true;
            numEtiquetas.Enabled = true;

            minhasetiquetas.Clear();
            pnlEtiquetas.Controls.Clear();
            HistoricoCopias.Clear();

            numEtiquetas.Text = "";
            quantidadeDeEtiquetas = 0;
            numEtiquetas.Value = 0;
            maquinaSelecionada = 0;

            OS.Text = "";
            DATA.Text = "";
            hourBox.Text = "";

            selectmaq.SelectedIndex = -1;
            selectmaq.SelectedValue = -1;

            MessageBox.Show("Controles Limpos.");


            //Clean Metrics Cotton Parameter
            foreach (Control ctrl in metriLabel.Controls)
            {
                if (ctrl is TextBox textbox)
                {
                    textbox.Text = String.Empty;
                }
            }
            DefinirTextosEstados();
            LockAndUnlockMethods.LockAll(this);
        }
        #endregion


    }
}
