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
        SendResults sendResults = new SendResults();
        private Random random = new Random();
        public List<DungeonTextBox> minhasetiquetas = new List<DungeonTextBox>();
        public Dictionary<string, int> dadosArmazenados = new Dictionary<string, int>();
        public int maquinaSelecionada = 1;
        private List<string> dadosExportados = new List<string>();
        private int quantidadeDeEtiquetas = 0;
        private string arquivo;
        private string mensagem;


        #endregion
        public Form1()
        {
            Clipboard.Clear();
            AddClipboardFormatListener(this.Handle);
            InitializeComponent();
            termos.Text = "📌 O projeto Make Cotton é um software autoral desenvolvido de forma independente para " +
                "otimizar o gerenciamento, classificação e fechamento de métricas de parâmetros de " +
                "fibras e gestão de fardos de algodão.\r\n\n📜 Termos de Serviço\r\n1-Licença de Uso: A utilização deste software concede ao " +
                "usuário uma licença limitada, não exclusiva e intransferível para uso das funcionalidades disponibilizadas.\r\n\r\n2-Propriedade e Direitos: " +
                "Fica expressamente proibida a cópia, engenharia reversa, " +
                "descompilação, distribuição não autorizada ou comercialização de qualquer parte deste sistema" +
                " sem a prévia autorização por escrito do titular dos direitos (Bruno Correia).\r\n\r\n3-Atualizações: " +
                "O desenvolvedor reserva-se o direito de implementar melhorias, modificações no layout ou atualizações " +
                "de segurança sem aviso prévio para garantir o bom funcionamento do sistema.\r\n\n" +
                "✍️ Termo de Responsabilidade do Usuário\r\nAo utilizar o Make Cotton, o usuário declara estar ciente e " +
                "concordar integralmente com as seguintes condições:\r\n\r\n1-Inserção de Dados: O usuário é o único responsável" +
                " pela exatidão, precisão e integridade de todos os dados inseridos no sistema (incluindo Ordens de Serviço, " +
                "identificação de máquinas, quantidades de etiquetas e parâmetros de fibra).\r\n\r\n2-Conferência das Métricas: " +
                "Recomenda-se a conferência prévia dos valores de mínimo e máximo inseridos nas métricas (MIC, LEN, UNF, STR, RD, +B, AREA) " +
                "antes da realização do fechamento definitivo e emissão/exportação de relatórios.\r\n\r\n3-Uso Adequado: " +
                "O usuário compromete-se a utilizar o software estritamente para os fins operacionais previstos, isentando " +
                "o desenvolvedor de quaisquer danos indiretos, perdas de dados por mau uso da máquina do usuário ou paralisações " +
                "causadas por uso indevido do sistema. \r\n\n 📄 Propriedade Intelectual: Todos os direitos reservados. Este software, " +
                "seu código-fonte, interface visual e marca são de propriedade exclusiva do desenvolvedor Bruno Correia. \r\n\n Suporte e " +
                "Contato\r\nTeve alguma dúvida, encontrou um problema ou precisa de suporte técnico? Entre em contato diretamente " +
                "com o desenvolvedor:\r\n\r\n📧 E-mail de Suporte: brunocorreiasilvaa@gmail.com";
            LoginScreen.Loginscreen(this);

            //Events
            OS.TextChanged += LockAndUnlockMethods.OSUnlockMachines;
            loginButton.Click += LoginScreen.UserLogin;

            autoInsert.ForeColor = Color.Black;

            //Validated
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
        private void termosDeResponsabilidade(object sender, EventArgs e)
        {
            if(sender is ReaLTaiizor.Controls.AirCheckBox checkbox)
            {
                if(checkbox.Checked == true)
                {
                    telaDeAjuda.Enabled = false;
                    telaDeAjuda.Visible = false;
                    checkbox.Checked = false;
                }
                termosResponsabilidade.Checked = false;
            }
        }

        private void telaDeTermos(object sender, EventArgs e)
        {
            termosResponsabilidade.Checked = false;
            telaDeAjuda.Enabled = true;
            telaDeAjuda.Visible = true;
        }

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

        #region COPY LOGIC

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

                    if (!string.IsNullOrEmpty(txt) && !HistoricoCopias.Contains(txt) && !txt.Any(char.IsLetter))
                    {
                        HistoricoCopias.Add(txt);
                    }
                }
                catch { /* Ignora se a clipboard estiver ocupada */ }
            }
        }
        #endregion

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
            int quantidade = (int)numEtiquetas.Value;
            if(quantidade is > 0 and < 2)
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
                novotxtcustom.Width = 180;
                novotxtcustom.Height = 25;
                novotxtcustom.Leave += VerificarTagsDuplicada;
                novotxtcustom.TextChanged += FormatarTextBox;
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
                    novotxtcustom.Width = 180;
                    novotxtcustom.Height = 25;
                    novotxtcustom.Leave += VerificarTagsDuplicada;
                    novotxtcustom.Text = HistoricoCopias[i];

                    int indexAtual = minhasetiquetas.Count;
                    posicaoLeft = 7 + (indexAtual % 3) * 200;
                    posicaoTop = (indexAtual / 3) * 35;

                    novotxtcustom.Left = posicaoLeft;
                    novotxtcustom.Top = 40 + posicaoTop;
                    pnlEtiquetas.Controls.Add(novotxtcustom);
                    minhasetiquetas.Add(novotxtcustom);

                    quantidade++;
                }
            }

            // Limpar Clipboard e Historico de Copias
            HistoricoCopias.Clear();
            Clipboard.Clear();
            quantidadeDeEtiquetas = quantidade;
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
                Warning.Error1002();
            }
            else
            {
                MessageBox.Show(this, $"Quantidade de Etiquetas Geradas [ {quantidadeDeEtiquetas} ]");
                LockAndUnlockMethods.ConfirmUnlockMetriLabel(this);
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
            autoInsert.Enabled = true;
            numEtiquetas.Enabled = true;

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
        //----------------------------END FINISH AND SEND ARCHIRVE LOGIC----------------------------------------------
        #region LIMPEZA LÓGICA
        public void Clean_Finish()
        {
            minhasetiquetas.Clear();
            pnlEtiquetas.Controls.Clear();
            HistoricoCopias.Clear();
            quantidadeDeEtiquetas = 0;
            numEtiquetas.Text = "";
            numEtiquetas.Value = 0;
            saveauto.Checked = false;
            maquinaSelecionada = 0;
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
            LockAndUnlockMethods.LockAll(this);
        }

        #endregion


    }
}
