using Oracle.ManagedDataAccess.Client;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Tls;
using ReaLTaiizor.Controls;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Make_Cotton
{
    public partial class Form1 : Form
    {
        #region Variaveis e Instancias
        public static Form1 instanciastatica;
        public static Form1 Instance { get; private set; } // instancia do forms
        SendResults sendResults = new SendResults(); // instancia do sendResults
        private Random random = new Random(); // instancia do Random
        private static AnalisePopUp popupInstance;

        public int maquinaSelecionada = 1; // maquina selecionada
        private List<string> dadosExportados = new List<string>(); // exportar metricas
        public List<DungeonTextBox> minhasetiquetas = new List<DungeonTextBox>(); // armazena as etiquetas geradas
        public int quantidadeDeEtiquetas = 0; // messagebox quantidade de etiquetas confirmadas
        public int fardosAnalisados = 0; // representa o fardos analisados do header
        private string arquivo; // arquivo para o importar dados
        private string mensagem; // arquivo importar dados


        //Update region
        public string porWhat = "porParam"; // salva qual por foi selecionado (POR PARAMETRO/POR ETIQUETA)
        public static bool porEtiqueta = false;
        public bool cleanContext = true;
        public int enumeradorDeArquivosSalvos = 0;
        public static bool modoConsultor = false;
        public static bool modoAnalistaJunior = false;
        private bool menuLateralVisivel = false;
        public bool alreadyOnScreen = false;

        #endregion
        public Form1()
        {
            instanciastatica = this;
            this.AutoSize = true;
            this.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Clipboard.Clear();
            AddClipboardFormatListener(this.Handle);


            if (TextFormat.logar == true)
            {
                InitializeComponent();

                if (modoAnalistaJunior)
                {
                    LockAndUnlockMethods.ModoAnalistaI(this);
                    selectAnaliseMode(selecAutomatica, EventArgs.Empty);
                }

                typeof(Form).InvokeMember("DoubleBuffered",
                    BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
                    null, this, new object[] { true });

                Instance = this;
                _hookID = SetHook(_proc);

                TextFormat.ativarForm(this);

                OS.TextChanged += LockAndUnlockMethods.OSUnlockMachines;

                micMax.Leave += DuplicarValor;
                uhmlMax.Leave += DuplicarValor;
                uiMax.Leave += DuplicarValor;
                strMax.Leave += DuplicarValor;
                rdMax.Leave += DuplicarValor;
                bMax.Leave += DuplicarValor;
                areaMax.Leave += DuplicarValor;
                OS.Leave += LockAndUnlockMethods.leaveOS;
                bMin.Leave += b;

                nomeUsuario.Text = LoginForm.SessaoUsuario.UsuarioNome;
                roleUsuario.Text = LoginForm.SessaoUsuario.NivelAcesso;
                selectmaq.Click += SelecionarMaq;
                modoCaptura.Cursor = Cursors.Hand;
                autoInsert.ForeColor = Color.Black;
                RESET.ForeColor = Color.Black;
                fardosText.ForeColor = Color.DarkGray;
                selecManual.ForeColor = Color.White;
                selecAutomatica.ForeColor = Color.DarkGray;
                porParam.ForeColor = Color.DarkGray;
                porEtiq.ForeColor = Color.DarkGray;
                adicionarEtiquetaManualmente.BackColor = Color.White;
                canalTextbox.ForeColor = Color.FromArgb(65, 183, 205);

                micMin.Validated += TextFormat.ValidarTexto_3_2;
                micMax.Validated += TextFormat.ValidarTexto_3_2;
                uhmlMin.Validated += TextFormat.ValidarTexto_4_1;
                uhmlMax.Validated += TextFormat.ValidarTexto_4_1;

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
            dadosExportados.Clear();   // LINHA ADICIONADA VIA CLAUDIN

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
        #region VISUAL, DE BAIXA IMPORTANCIA E FUNCIONALIDADES BASICAS POR TRÁS DO SISTEMA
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
        public void barraTopo_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                MoverForm();
            }
        }
        #endregion
        private void ClickCleanTextbox(object sender, EventArgs e)
        {
            if (sender is System.Windows.Forms.TextBox textbox)
            {
                textbox.Clear();
            }
        }
        private void b(object sender, EventArgs e)
        {
            // Remove todos os handlers possíveis primeiro
            bMin.Validated -= TextFormat.ValidarTexto_2_1;
            bMax.Validated -= TextFormat.ValidarTexto_2_1;
            bMin.Validated -= TextFormat.ValidarTexto_3_1;
            bMax.Validated -= TextFormat.ValidarTexto_3_1;

            if (bMin.Text.Length == 2)
            {

                bMin.Validated += TextFormat.ValidarTexto_2_1;
                bMax.Validated += TextFormat.ValidarTexto_2_1;
            }
            else if (bMin.Text.Length == 3)
            {
                bMin.Validated += TextFormat.ValidarTexto_3_1;
                bMax.Validated += TextFormat.ValidarTexto_3_1;
            }
            else
            {
                bMin.Text = "";
                bMax.Text = "";
            }
        } // LÓGICA PARA O +B FUNCIONAR TANTO COM 3 VALORES QUANTO COM 2
        private void DuplicarValor(object sender, EventArgs e) //LÓGICA DE DUPLICAR E DEFINIR VALOR COMO "DEFINIDO" OU "NÃO DEFINIDO"
        {
            if (sender is System.Windows.Forms.TextBox textbox)
            {
                if (String.IsNullOrEmpty(textbox.Text))
                {
                    switch (textbox.Name) // lÓGICA DE DUPLICAR
                    {
                        case "micMax": micDuplicate.ForeColor = Color.Red; micDefinidatext.Text = "● Não definido"; micDefinidatext.ForeColor = Color.Red; micMax.Text = micMin.Text; break;
                        case "uhmlMax": lenDuplicate.ForeColor = Color.Red; lenDefinidatext.Text = "● Não definido"; lenDefinidatext.ForeColor = Color.Red; uhmlMax.Text = uhmlMin.Text; break;
                        case "uiMax": unfDuplicate.ForeColor = Color.Red; unfDefinidatext.Text = "● Não definido"; unfDefinidatext.ForeColor = Color.Red; uiMax.Text = uiMin.Text; break;
                        case "strMax": strDuplicate.ForeColor = Color.Red; strDefinidatext.Text = "● Não definido"; strDefinidatext.ForeColor = Color.Red; strMax.Text = strMin.Text; break;
                        case "rdMax": rdDuplicate.ForeColor = Color.Red; rdDefinidatext.Text = "● Não definido"; rdDefinidatext.ForeColor = Color.Red; rdMax.Text = rdMin.Text; break;
                        case "bMax": bDuplicate.ForeColor = Color.Red; bDefinidatext.Text = "● Não definido"; bDefinidatext.ForeColor = Color.Red; bMax.Text = bMin.Text; break;
                        case "areaMax": areaDuplicate.ForeColor = Color.Red; areaDefinidatext.Text = "● Não definido"; areaDefinidatext.ForeColor = Color.Red; areaMax.Text = areaMin.Text; break;
                    }
                }
                else
                {
                    switch (textbox.Name) //LÓGICA DE DEFINIR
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
        private void DeletFilesButton_Click(object sender, EventArgs e)
        {
            DeletFilesButton(this, EventArgs.Empty);
        }
        public async Task DeletFilesButton(object sender, EventArgs e)
        {
            var btn = sender as ReaLTaiizor.Controls.Button;

            if (btn != null) btn.Enabled = false;

            string directoryPath = @"Z:\Uster\Log";
            int filesDeletedCount = 0;

            string erro = null;

            try
            {
                if (!Directory.Exists(directoryPath))
                {
                    MessageBox.Show("Pasta de LOGS não encontrada!");
                    return;
                }

                await Task.Run(() =>
                {
                    string[] txtFiles = Directory.GetFiles(directoryPath, "*.txt");
                    string[] h1Files = Directory.GetFiles(directoryPath, "*.H1");
                    string[] allFiles = txtFiles.Concat(h1Files).ToArray();

                    foreach (string file in allFiles)
                    {
                        try
                        {
                            File.Delete(file);
                            filesDeletedCount++;
                        }
                        catch (Exception exFile)
                        {
                            // guarda o erro do arquivo específico se quiser logar depois
                            erro = exFile.Message;
                        }
                    }
                });

                /*MessageBox.Show(
                    $"Arquivos limpos! : [{filesDeletedCount}]",
                    "Atenção - Make Cotton",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );*/
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Caminho Inválido! ({ex.Message})");
            }
            finally
            {
                if (btn != null) btn.Enabled = true;
            }
        } //lÓGICA PARA EXCLUIR OS ARQUIVOS DA PASTA LOGS DA USTER
        private void relatorios_Click(object sender, EventArgs e)
        {
            long antes = GC.GetTotalMemory(false); // limpar memoria
            this.Hide();

            using (Relatorios popupInstance = new Relatorios())
            {
                popupInstance.ShowDialog(this);
            }

            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            long depoisDoGC = GC.GetTotalMemory(true);

            System.Diagnostics.Debug.WriteLine(
                $"[MEM] Antes: {antes / 1024} KB | Depois de forçar GC: {depoisDoGC / 1024} KB");
            this.Show();

        }
        private void restartApplicationButton_Click(object sender, EventArgs e)
        {
            Application.Restart();
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            DeletFilesButton(this, EventArgs.Empty); ;
            MessageBox.Show("Rotina de Exclusão de arquivos Concluida!");
        }
        private void AutoSelecionarTodoTexto(object sender, EventArgs e) // lógica para com um unico click auto-selecionar todo o texto
        {
            if (sender is System.Windows.Forms.TextBox textbox)
            {
                textbox.SelectAll();
            }
        }
        private void SelecionarMaq(object sender, EventArgs e) // simples lógica visual para excluir o (selecionar uma maquina do selectmaq) quando clicado.
        {
            if (selectmaq.Items.Count == 9)
            {
                selectmaq.Items.RemoveAt(0);
            }
        }
        #endregion
        #region FINALIZAR E ENVIAR ARQUIVOS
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
            contadorDeEtiquetas.Text = $"{quantidade}";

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
                    var ultimo = pnlEtiquetas.Controls[pnlEtiquetas.Controls.Count - 1];
                    pnlEtiquetas.Controls.RemoveAt(pnlEtiquetas.Controls.Count - 1);
                    ultimo.Dispose();
                    i--;
                    contadorDeEtiquetas.Text = $"{numEtiquetas.Value}";
                    minhasetiquetas.RemoveAt(minhasetiquetas.Count - 1);   // CLAUDIN ADICIONOU ISSO AQUI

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
        #endregion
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
        private void saveChecked() // Lógica para enviar automaticamente os arquivos na pasta logs
        {
            try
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
                }
            }
            finally
            {
                fardosAnalisados += quantidadeDeEtiquetas;
            }
        }
        private void btnGerarArquivo_Click(object sender, EventArgs e)
        {
            bool todosPreenchidos = true;

            foreach (Control ctrl in metriLabel.Controls)
            {
                if (ctrl is System.Windows.Forms.TextBox textbox)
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

        } // lógica para enviar e gerar o arquivo
        private void ResetButtonClick(object sender, EventArgs e)
        {
            Clipboard.Clear();
            HistoricoCopias.Clear();

            //CLAUDIN ADICIONOU ISSO AQUI
            for (int idx = pnlEtiquetas.Controls.Count - 1; idx >= 0; idx--)
            {
                pnlEtiquetas.Controls[idx].Dispose();
            }
            minhasetiquetas.Clear();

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
        } // << da tela de confirmar o envio de etiquetas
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

            for (int i = pnlEtiquetas.Controls.Count - 1; i >= 0; i--)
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

            //CLAUDIN ADICIONOU ISSO AQUI
            for (int idx = pnlEtiquetas.Controls.Count - 1; idx >= 0; idx--)
            {
                pnlEtiquetas.Controls[idx].Dispose();
            }
            minhasetiquetas.Clear();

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
                if (ctrl is System.Windows.Forms.TextBox textbox)
                {
                    textbox.Text = String.Empty;
                }
            }
            DefinirTextosEstados();
            LockAndUnlockMethods.LockAll(this);
        }
        #endregion
        #region MODO CAPTURA POR PARAM E ETIQUETA REGION
        private static bool _isProcessing = false;
        private static void SendMessage(string textodigitado)
        {
            if (_isProcessing) return;
            try
            {
                _isProcessing = true;
                AnalisePopUp.analiseOn = false;
                SendKeys.SendWait(textodigitado);
            }
            finally
            {
                AnalisePopUp.analiseOn = true;
                _isProcessing = false;
            }
        }
        public static void calculoIndividualModoCaptura()
        {

            double mic = MathHVI.obterMedia(instanciastatica.micMin.Text, instanciastatica.micMax.Text);
            double len = MathHVI.obterMedia(instanciastatica.uhmlMin.Text, instanciastatica.uhmlMax.Text);
            double unf = MathHVI.obterMedia(instanciastatica.uiMin.Text, instanciastatica.uiMax.Text);
            double str = MathHVI.obterMedia(instanciastatica.strMin.Text, instanciastatica.strMax.Text);
            double elg = MathHVI.gerarMedia(6.3, 6.7);
            double rd = MathHVI.obterMedia(instanciastatica.rdMin.Text, instanciastatica.rdMax.Text);
            double b = MathHVI.obterMedia(instanciastatica.bMin.Text, instanciastatica.bMax.Text);
            double area = MathHVI.obterMedia(instanciastatica.areaMin.Text, instanciastatica.areaMax.Text);
            double count = MathHVI.gerarMedia(20, 98);
            double sfi = MathHVI.sfiCalculate(len);
            double mat = MathHVI.matCalculate(mic);

            switch (AnalisePopUp.returnName)
            {
                case "micButton": SendMessage(mic.ToString("F").Replace(".", "")); break;
                case "lenButton": SendMessage(len.ToString("F").Replace(".", "")); break;
                case "unfButton": SendMessage(unf.ToString("F1").Replace(".", "")); break;
                case "strButton": SendMessage(str.ToString("F1").Replace(".", "")); break;
                case "elgButton": SendMessage(elg.ToString("F1").Replace(".", "")); break;
                case "rdButton": SendMessage(rd.ToString("F1").Replace(".", "")); break;
                case "bButton": SendMessage(b.ToString("F1").Replace(".", "")); break;
                case "areaButton": SendMessage(area.ToString("####").Replace(".", "")); break;
                case "countButton": SendMessage(count.ToString("####")); break;
                case "sfiButton": SendMessage(sfi.ToString("F1").Replace(".", "")); break;
                case "matButton": SendMessage(mat.ToString("F2").Replace(".", "")); break;
            }

        }
        private async Task calculoPorEtiqueta()
        {
            cleanContext = false;
            try
            {
                await copiarEtiqueta();
                AutoInsertTags(this, EventArgs.Empty);
                ConfirmarEnviodeEtiquetas(this, EventArgs.Empty);
                btnGerarArquivo_Click(this, EventArgs.Empty);
                enumeradorDeArquivosSalvos++;
            }
            finally
            {
                cleanContext = true;
            }
        }

        private async Task copiarEtiqueta()
        {
            int countAntes = HistoricoCopias.Count;

            SendKeys.SendWait("{F2}");
            await Task.Delay(150);
            SendKeys.SendWait("+{HOME}");
            SendKeys.SendWait("^c");

            // espera o WM_CLIPBOARDUPDATE realmente popular o HistoricoCopias
            int tentativas = 0;
            while (HistoricoCopias.Count <= countAntes && tentativas < 20)
            {
                await Task.Delay(25);
                tentativas++;
            }

            if (HistoricoCopias.Count <= countAntes)
                throw new Exception("A cópia da etiqueta não foi detectada a tempo.");
        }

        private static readonly SemaphoreSlim _filaCaptura = new SemaphoreSlim(1, 1);

        public async Task ExecutarCapturaRepetidaAsync()
        {
            await _filaCaptura.WaitAsync();
            try
            {
                for (int i = 0; i < AnalisePopUp.numeroDeRepeticoesCaptura; i++)
                {
                    calculoIndividualModoCaptura();
                    SendKeys.SendWait("{DOWN}");
                    await Task.Delay(30); // dá tempo do campo confirmar antes de descer
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro no modo de captura: {ex.Message}");
            }
            finally
            {
                _filaCaptura.Release();
            }
        }
        public async Task CalculoPorEtiquetaEnfileirado()
        {
            // espera a vez — se já tiver uma execução rodando, essa fica na fila
            // e só começa quando a anterior liberar, garantindo que o SendKeys
            // de uma nunca se mistura com o de outra
            await _filaEtiqueta.WaitAsync();
            try
            {
                await calculoPorEtiqueta();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao processar etiqueta: {ex.Message}");
            }
            finally
            {
                _filaEtiqueta.Release();
            }
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            UnhookWindowsHookEx(_hookID);
            base.OnFormClosed(e);
        }

        // ORGANIZAR TODO O CÓDIGO ABAIXO

        private void selectAnaliseMode(object sender, EventArgs e)
        {
            long antes = GC.GetTotalMemory(false); // limpar memoria

            if (sender is ReaLTaiizor.Controls.Button mybutton)
            {
                if (mybutton.Name == "selecManual")
                {
                    BlockDesbloqNoModoPorEtiq("Desbloquear");
                    LockAndUnlockMethods.EntrarModoManual(this);
                }
                else if (mybutton.Name == "selecAutomatica")
                {
                    BlockDesbloqNoModoPorEtiq("param");
                    LockAndUnlockMethods.EntrarModoAutomatico(this);
                }
            }
            //LIMPAR MEMORIA
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            long depoisDoGC = GC.GetTotalMemory(true);

            System.Diagnostics.Debug.WriteLine(
                $"[MEM] Antes: {antes / 1024} KB | Depois de forçar GC: {depoisDoGC / 1024} KB");
        }
        private void selectPor(object sender, EventArgs e)
        {
            if (sender is ReaLTaiizor.Controls.Button mybutton)
            {
                if (mybutton.Name == "porEtiq")
                {
                    BlockDesbloqNoModoPorEtiq("etiqueta");
                    LockAndUnlockMethods.ModoPorEtiqueta(this);

                }
                else if (mybutton.Name == "porParam")
                {
                    BlockDesbloqNoModoPorEtiq("param");
                    LockAndUnlockMethods.ModoPorParametro(this);
                }
            }
        }
        private void iniciarCaptura_Click(object sender, EventArgs e)
        {
            if (porWhat == "porParam")
            {

                AnalisePopUp.analiseOn = false;

                this.Hide();

                using (AnalisePopUp popupInstance = new AnalisePopUp())
                {
                    alreadyOnScreen = true; 
                    popupInstance.ShowDialog(this);
                }
                alreadyOnScreen = false;
                this.Show();

                iniciarCaptura.Text = "Iniciar captura";
                prontoparainiciarcapturatext.Text = "Pronto para iniciar captura!";
            }
            else if (porWhat == "porEtiq")
            {
                alreadyOnScreen = false;
                porEtiqueta = true;

                MessageBox.Show($"Analise por etiqueta selecionada");

                if (iniciarCaptura.Text == "Iniciar captura")
                {
                    //Ativar

                    startImagem.Visible = false;
                    pauseImagem.Visible = true;

                    iniciarCaptura.Text = "⏸ Parar captura";
                    prontoparainiciarcapturatext.Text = "Captura iniciada!";


                    analiseMode.Enabled = false;
                    automaticselectedmode.Enabled = false;

                    iniciarCaptura.InactiveColor = Color.FromArgb(153, 180, 209);
                }
                else
                {
                    //Desativar

                    startImagem.Visible = true;
                    pauseImagem.Visible = false;

                    enumeradorDeArquivosSalvos = 0;

                    iniciarCaptura.InactiveColor = Color.FromArgb(21, 35, 67);

                    prontoparainiciarcapturatext.Text = "Pronto para iniciar captura!";
                    iniciarCaptura.Text = "Iniciar captura";

                    analiseMode.Enabled = true;
                    porEtiqueta = false;
                    automaticselectedmode.Enabled = true;
                }
            }
        }
        private void BlockDesbloqNoModoPorEtiq(string iniciado)
        {
            if (iniciado == "param")
            {
                // por parametro
                OS.Enabled = false;
                selectmaq.Enabled = false;
                gestaoDados.Enabled = false;
                dadosFechamento.Enabled = false;
            }
            else if (iniciado == "etiqueta")
            {
                //por etiqueta
                OS.Enabled = true;
                selectmaq.Enabled = true;
                dadosFechamento.Enabled = true;
                Finish.Enabled = false;
            }
            else
            {
                Finish.Enabled = true;
                OS.Enabled = true;
                selectmaq.Enabled = true;
                gestaoDados.Enabled = true;
                dadosFechamento.Enabled = true;
            }
        }
        #endregion

        private void menuLateralButton_Click(object sender, EventArgs e)
        {
            long antes = GC.GetTotalMemory(false); // limpar memoria
            if (menuLateralVisivel == false)
            {
                menuLateral.Visible = true;
                menuLateral.BringToFront();
                menuLateralVisivel = true;
            }
            else
            {
                menuLateral.Visible = false;
                menuLateralVisivel = false;
            }
            //LIMPAR MEMORIA
            GC.Collect();
            GC.WaitForPendingFinalizers();
            GC.Collect();
            long depoisDoGC = GC.GetTotalMemory(true);

            System.Diagnostics.Debug.WriteLine(
                $"[MEM] Antes: {antes / 1024} KB | Depois de forçar GC: {depoisDoGC / 1024} KB");
        }
        private void e_KeyDown(object sender, KeyEventArgs e)
        {
            Debug.WriteLine("E Inputado");

            if (e.KeyCode == Keys.E)
            {
                MessageBox.Show("a");

            }
        }
        ///----------------------- LOGICA DE CAPTURA DE TECLA -------------------------------------------
        #region CAPTURA DE TECLA
        private static IntPtr SetHook(LowLevelKeyboardProc proc)
        {
            using (var curProcess = System.Diagnostics.Process.GetCurrentProcess())
            using (var curModule = curProcess.MainModule)
            {
                return SetWindowsHookEx(WH_KEYBOARD_LL, proc,
                    GetModuleHandle(curModule.ModuleName), 0);
            }
        }

        private static readonly SemaphoreSlim _filaEtiqueta = new SemaphoreSlim(1, 1);
        public static AnalisePopUp instance_popup { get; set; }
        public static LoginForm  instance_login { get; set; }

        public static void chamarTecla(object sender)
        {
            instance_popup.ativarParametros_click(sender, EventArgs.Empty);
            _ = Instance.ExecutarCapturaRepetidaAsync();
        }

        private static IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int vkCode = Marshal.ReadInt32(lParam);
                Keys key = (Keys)vkCode;

                if (wParam == (IntPtr)WM_KEYDOWN || wParam == (IntPtr)WM_SYSKEYDOWN)
                {
                    if(key == Keys.Enter)
                    {
                       instance_popup.iniciarCaptura_Click(instance_popup.iniciarCaptura, EventArgs.Empty);
                    }
                }

                if (wParam == (IntPtr)WM_KEYDOWN || wParam == (IntPtr)WM_SYSKEYDOWN)
                {
                    if (key == Keys.P)
                    {
                        if (!Instance.alreadyOnScreen)
                        {
                            Instance.porWhat = "porParam";
                            Instance.BeginInvoke(new Action(() =>
                                Instance.iniciarCaptura_Click(Form1.Instance.iniciarCaptura, EventArgs.Empty)
                            ));
                        }
                        return (IntPtr)1; 
                    }
                }

                //BY PARAM SHORTCUTS...
                if (AnalisePopUp.analiseOn)
                {
                    if (wParam == (IntPtr)WM_KEYDOWN || wParam == (IntPtr)WM_SYSKEYDOWN)

                        if (instance_popup != null && !instance_popup.IsDisposed)
                        {
                            Control botaoAlvo = key switch
                            {
                                Keys.E => instance_popup.elgButton,
                                Keys.A => instance_popup.areaButton,
                                Keys.C => instance_popup.countButton,
                                Keys.M => instance_popup.matButton,
                                Keys.S => instance_popup.sfiButton,
                                _ => null
                            };

                            if (botaoAlvo != null)
                            {
                                chamarTecla(botaoAlvo);
                                return (IntPtr)1;
                            }
                        }
                }
                if (key == Keys.Enter && (AnalisePopUp.analiseOn || porEtiqueta))
                {
                    if (wParam == (IntPtr)WM_KEYDOWN || wParam == (IntPtr)WM_SYSKEYDOWN)
                    {
                        if (AnalisePopUp.analiseOn)
                        {
                            if (AnalisePopUp.modoDeCaptura)
                            {
                                //LOGICA DE REPETIÇÃO COM UM UNICO PRESS NO ENTERSS
                                _ = Instance.ExecutarCapturaRepetidaAsync(); // sai do hook na hora, loop pesado vai pra fora
                            }
                            else
                            {
                                //GERA UM RESULTADO A CADA ENTER
                                calculoIndividualModoCaptura();
                            }
                        }
                        else if (porEtiqueta)
                        {
                            //LOGICA PARA ENVIAR ETIQUETAS PARA A PASTA LOGS
                            _ = Instance.CalculoPorEtiquetaEnfileirado();
                        }
                    }
                    return (IntPtr)1;
                }
            }
            return CallNextHookEx(_hookID, nCode, wParam, lParam);
        }

        // ---- Configuração do Hook ----
        private const int WH_KEYBOARD_LL = 13;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_SYSKEYDOWN = 0x0104;

        private static LowLevelKeyboardProc _proc = HookCallback;
        private static IntPtr _hookID = IntPtr.Zero;

        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);

        // ---- Imports da WinAPI ----

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr SetWindowsHookEx(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);
        #endregion

    }
}
