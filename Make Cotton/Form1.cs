using ReaLTaiizor.Controls;

namespace Make_Cotton
{
    public partial class Form1 : Form
    {
        private Random random = new Random();
        private List<DungeonTextBox> minhasetiquetas = new List<DungeonTextBox>();
        private Dictionary<string,int> dadosArmazenados = new Dictionary<string, int>();
        int quantidadeDeEtiquetas = 0;
        public Form1()
        {
            InitializeComponent();

        }

        private void ArmazenarDados()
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

        private void UserLogin(object sender, EventArgs e)
        {
            if (password.Text == "myuseradminpassword")
            {
                Loginacess.Visible = false;
                Loginacess.Enabled = false;
                Loginacess.Dispose();
            }
        }
        #region UNLOCK REGION

        private void LockAll()
        {
            tags.Enabled = false;
            metriLabel.Enabled = false;
        }

        private void UnlockTagGroup(object sender, EventArgs e)
        {
            if(OS.Text.Length == 6)
            {
                tags.Enabled = true;

            }
        }

        private void UnlockMetricsGroup()
        {
            metriLabel.Enabled = true;
            DATA.Enabled = true;
            hourBox.Enabled = true;
        }

        private void UnlockDateandHour(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(OS.Text) || OS.Text.Length < 6)
            {
                MessageBox.Show("Valor de OS Inválido!");
            }
        }

        private void UnlockFinishButton()
        {
            Finish.Enabled = true;
        }
        #endregion
        private void FormatarTextBox(object? sender, KeyPressEventArgs e)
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
                novotxtcustom.MaxLength = 35;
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
            if(minhasetiquetas.Count < 1 || vazio == true)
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
                MessageBox.Show(this,$"Quantidade de Etiquetas Geradas [ {quantidadeDeEtiquetas} ]");
                UnlockMetricsGroup();
            }

        }
        private void AutoSelecionarTodoTexto(object sender, EventArgs e)
        {
            if (sender is TextBox textbox)
            {
                textbox.SelectAll();
            }
        }

        //----------------------------MATH AND LOGIC REGION---------------------------------------------------
        #region REGIAO DE CALCULOS PARA MÉTRICAS DO ALGODÃO
        //MATH BEHIND MAT
        static double matCalculate(double mic)
        {
            return (mic) switch
            {
                var mmic when mmic > 3.70 && mmic < 4.00 => 0.86,
                var mmic when mmic > 4.00 && mmic < 4.30 => 0.87,
                var mmic when mmic > 4.30 && mmic < 4.70 => 0.88,
                var mmic when mmic > 4.70 => 0.89,

                _ => 0.87
            };
        }

        //MATH BEHIND SFI
        static double sfiCalculate(double ui)
        {
            double value = 0;
            value = 50.5 - (0.5 * ui);
            return value;
        }

        //MATH BEHIND LEAF (LEAF GRADE)
        static double obterLeaftGrrade(double area)
        {
            return (area) switch
            {
                var aarea when aarea < 12 => 1,
                var aarea when aarea < 20 && aarea > 13 => 2,
                var aarea when aarea < 33 && aarea > 21 => 3,
                var aarea when aarea < 50 && aarea > 34 => 4,
                var aarea when aarea < 73 && aarea > 51 => 5,
                var aarea when aarea < 105 && aarea > 74 => 6,
                var aarea when aarea > 105 => 7,

                _ => 0
            };
        }

        //MATH BEHIND CG (COLOR GRADE)
        static double ObterColorGrade(double rd, double b)
        {
            return (rd, b) switch
            {
                // Série 11 to 71 (White)
                var (r, _b) when r >= 78.5 && _b >= 6.0 && _b <= 8.2 => 11,
                var (r, _b) when r >= 76.0 && r <= 78.4 && _b >= 6.0 && _b <= 8.7 => 21,
                var (r, _b) when r >= 73.0 && r <= 75.9 && _b >= 6.0 && _b <= 9.2 => 31,
                var (r, _b) when r >= 69.0 && r <= 72.9 && _b >= 6.0 && _b <= 9.7 => 41,
                var (r, _b) when r >= 64.0 && r <= 68.9 && _b >= 6.0 && _b <= 10.2 => 51,
                var (r, _b) when r >= 59.0 && r <= 63.9 && _b >= 6.0 && _b <= 10.7 => 61,
                var (r, _b) when r >= 53.0 && r <= 58.9 && _b >= 6.0 && _b <= 11.2 => 71,

                // Série 22 to 52 (Light Spotted)
                var (r, _b) when r >= 76.0 && r <= 78.4 && _b >= 8.8 && _b <= 10.5 => 22,
                var (r, _b) when r >= 73.0 && r <= 75.9 && _b >= 9.3 && _b <= 10.6 => 32,
                var (r, _b) when r >= 69.0 && r <= 72.9 && _b >= 9.8 && _b <= 10.8 => 42,
                var (r, _b) when r >= 64.0 && r <= 68.9 && _b >= 10.3 && _b <= 11.2 => 52,

                // Série 33 to 53 (Spotted)
                var (r, _b) when r >= 73.0 && r <= 75.9 && _b >= 10.7 && _b <= 12.8 => 33,
                var (r, _b) when r >= 69.0 && r <= 72.9 && _b >= 10.9 && _b <= 13.3 => 43,
                var (r, _b) when r >= 64.0 && r <= 68.9 && _b >= 11.3 && _b <= 13.8 => 53,

                _ => 31
            };
        }

        //28.34
        private void ValidarTexto_4_1(object sender, EventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.Text = maxDefLength(textBox.Text, textBox.Text.Length, 4, 1);
            }
        }

        //23.1, 83.4, 77.3
        private void ValidarTexto_3_1(object sender, EventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.Text = maxDefLength(textBox.Text, textBox.Text.Length, 3, 1);
            }
        }

        //  Usado por: micMin, micMax
        private void ValidarTexto_3_2(object sender, EventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.Text = maxDefLength(textBox.Text, textBox.Text.Length, 3, 2);
            }
        }

        // 6.4, 7.9 . 8.1
        private void ValidarTexto_2_1(object sender, EventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.Text = maxDefLength(textBox.Text, textBox.Text.Length, 2, 1);
            }
        }

        //math behind min and max to make a result
        private double gerarMedia(double min, double max)
        {
            double valorDouble = random.NextDouble() * (max - min) + min;
            return valorDouble;
        }

        //transform text to double
        private double obterMedia(string minText, string maxText)
        {
            double.TryParse(minText, out double min);
            double.TryParse(maxText, out double max);
            return (gerarMedia(min, max));
        }
        private void HourFormat(object sender, EventArgs e)
        {
            if (sender is TextBox textbox)
            {
                int mid = textbox.Text.Length;
                try
                {
                    if (textbox.Text.Length == 4)
                    {
                        textbox.Text = $"{textbox.Text.Substring(0, mid / 2)}:{textbox.Text.Substring(mid / 2)}";
                        UnlockFinishButton();

                    }
                }
                catch
                {
                    MessageBox.Show("Insira uma hora válida!");
                }

            }
        }
        private string formatDate(string dia, string mes)
        {
            DateTime date = new DateTime();

            int.TryParse(dia, out int Dia);
            int.TryParse(mes, out int Mes);
            try
            {
            date = new DateTime(DateTime.Today.Year, Mes, Dia);
            }
            catch
            {
                MessageBox.Show(
                   this,
                   "[ERROR 1005] DATA INVALIDA!",
                   "Atenção - Make Cotton",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Warning
                   );
                 date = new DateTime(DateTime.Today.Year,DateTime.Today.Month,DateTime.Today.Day);
            }
            string nomeMes = date.ToString("dd-MMM-yy").ToUpper();
            string completeDateUster = $"{nomeMes}";
            return completeDateUster;
        }

        private void DateFormat(object sender, EventArgs e)
        {
            if (sender is TextBox textbox)
            {
                int mid = textbox.Text.Length;
                try
                {

                    if (textbox.Text.Length == 4)
                    {
                        textbox.Text = $"{textbox.Text.Substring(0, mid / 2)}/{textbox.Text.Substring(mid / 2)}";
                    }
                }
                catch
                {
                    MessageBox.Show("Insira uma data válida");
                }
            }
        }
        private void DateVerification(object sender, EventArgs e)
        {
            if (DATA.Text.Length < 4)
            {
                MessageBox.Show("Insira uma data válida!");
            }
        }
        private string maxDefLength(string text, double textlen, double maxLen, int whatMethod)
        {
            double middle = Math.Round(textlen / 2);
            int imiddle = (int)middle;
            int toMicMiddle = (int)(textlen / 2);
            if (whatMethod == 1)
            {
                if (textlen == maxLen)
                {
                    text = $"{text.Substring(0, imiddle)}.{text.Substring(imiddle)}";
                }
            }
            else if (whatMethod == 2)
            {
                if (textlen == maxLen)
                {
                    text = $"{text.Substring(0, toMicMiddle)}.{text.Substring(toMicMiddle)}";
                }
            }


            return text;
        }

        #endregion
        //----------------------------END LOGIC AND MATH REGION---------------------------------------------------
        //----------------------------FINISH AND SEND ARCHIRVE LOGIC----------------------------------------------
        #region FINALIZAR E ENVIAR ARQUIVOS
        //calculate and generates archive button
        private void btnGerarArquivo_Click(object sender, EventArgs e)
        {
            List<string> resultadosPremier = new List<string>();
            List<string> resultadosUster = new List<string>();
            string resultLine = "";

            //generates the median of min and max, create a new variable with the result.
            for (int i = 0; i < minhasetiquetas.Count; i++)
            {
                #region REGIAO DE FORMATAÇÃO E OBTENÇÃO DE MÉDIA DOS PARAMETROS
                //Generic forms
                double uhml = obterMedia(uhmlMin.Text, uhmlMax.Text);
                double ui = obterMedia(uiMin.Text, uiMax.Text);
                double str = obterMedia(strMin.Text, strMax.Text);
                double mic = obterMedia(micMin.Text, micMax.Text);
                double rd = obterMedia(rdMin.Text, rdMax.Text);
                double b = obterMedia(bMin.Text, bMax.Text);
                double area = obterMedia(areaMin.Text, areaMax.Text);

                //Specific forms
                double ml = gerarMedia(28.0, 30.0);
                double elg = gerarMedia(6.3, 6.7);
                double count = gerarMedia(10, 40);
                double mr = gerarMedia(20, 80);
                double cg = ObterColorGrade(rd, b);
                double sfi = sfiCalculate(ui);
                double mat = matCalculate(mic);
                double leftgrade = obterLeaftGrrade(area);

                //formated strings
                string cguster = $"{cg}-{random.Next(1, 2)}";
                string cgres = $""" "{cg}-{random.Next(1, 2)}" """;
                string leafgradeRes = $""" "{leftgrade}" """;
                #endregion

                //--------------PREMIER RESULT---------------------------------------------------------------

                #region CRIAÇÃO DO DOCUMENTO PARA ENVIAR A PARA PREMIER
                var fardo = "";
                var fardouster = "";
                //format the label number and excludes point caracter
                try
                {
                    fardouster = minhasetiquetas[i].Text.Replace(".", "");
                    fardo = $"""" "{(minhasetiquetas[i].Text).Replace(".", "")}" """";
                }
                catch
                {
                    MessageBox.Show("Formato incorreto de etiqueta");
                }
                //save label results on a string
                string resultado = $"{i + 1}\t{fardo}\t{ml.ToString("F")}\t{uhml.ToString("F")}\t{ui.ToString("F1")}" +
                                   $"\t{elg.ToString("F1")}\t{str.ToString("F1")}\t{mic.ToString("F")}" +
                                   $"\t{rd.ToString("F1")}\t{b.ToString("F1")}\t{cgres}" +
                                   $"\t{sfi.ToString("F1")}\t{leafgradeRes}\t{count.ToString("####")}\t0.{area.ToString("####")}\t{mat.ToString("F1")}";
                //add result string to a list<string>
                resultadosPremier.Add(resultado);

                foreach (string v in resultadosPremier)
                {
                    resultLine += $"{v}\n";
                }

                #endregion


                //---------------USTER RESULT---------------------------------------------------------------

                #region CRIAÇÃO DO DOCUMENTO PARA ENVIAR PARA A USTER

                string datee = DATA.Text;
                string os = OS.Text;

                //Generate a median minutes 
                string hour = hourBox.Text;
                int minutes = int.Parse(hour.Substring(3));
                int genMinutes = random.Next((minutes / 2), minutes);
                hour = $"{hour.Substring(0, 2)}:{genMinutes}";
                //--------------------------------------------------

                //Format date
                string newDate = datee.Replace("/", "");
                string day = newDate.Substring(0, 2);
                string mounth = newDate.Substring(2);
                string toShowFormatDate = formatDate(day, mounth);
                //--------------------------------------------------

                string resultUster = $"HVI1000@@05@Line1\t@{toShowFormatDate}@{hour}@{i + 1}@" + Environment.NewLine +
                                        $"HVI1000@L&S@02@Line1\t\t@{toShowFormatDate}@{hour}@{os}#0{i + 1}\t@{fardouster}\t" +
                                        $"@{uhml.ToString("F")}@n@n@{ui.ToString("F1")}@n@n@{str.ToString("F1")}@n@n@ {elg.ToString("F1")}@ {sfi.ToString("F1")}@\t@ 23.6@ 44.0@18@" + Environment.NewLine +
                                        $"HVI1000@MIC@02@Line1\t\t@{toShowFormatDate}@{hour}@{os}#0{i + 1}\t@{fardouster}\t@{mic.ToString("F")}@n@43@" + Environment.NewLine +
                                        $"HVI1000@SCI@02@Line1\t\t@{toShowFormatDate}@{hour}@{os}#0{i + 1}\t@{fardouster}\t@0123@n@0000@@41@" + Environment.NewLine +
                                        $"HVI1000@C&T@02@Line1\t\t@{toShowFormatDate}@{hour}@{os}#0{i + 1}\t@{fardouster}\t@n@{rd.ToString("F1")}@n@ {b.ToString("F1")}@n@{cguster}@n@n@ {count.ToString("####")}@0.{area.ToString("####")}@n@6@n@27@" + Environment.NewLine +
                                        $"HVI1000@MAT@02@Line1\t\t@{toShowFormatDate}@{hour}@{os}#0{i + 1}\t@{fardouster}\t@{mat.ToString("F")}@n@@@@112@" + Environment.NewLine +
                                        $"HVI1000@@06@Line1\t@{toShowFormatDate}@{hour}@{i + 2}@" + Environment.NewLine; // <-- IMPORTANTE: Quebra de linha no final do arquivo!;

                resultadosUster.Add(resultUster);
                #endregion
            }

            //------------------PREMIER SAVE ARCHIVE---------------------------------------------------------

            #region SALVAR O DOCUMENTO MANUALMENTE DA PREMIER

            if (selectmaq.Text == "Premier")
            {
                //save all data to txt archive in premier format on our machine
                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    dialog.Filter = "Arquivos de Texto (*.txt)|*.txt|Todos os arquivos (*.*)|*.*";
                    dialog.FilterIndex = 1;
                    dialog.FileName = $"{OS.Text}.txt";


                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        string caminho = dialog.FileName;

                        File.WriteAllText(caminho, resultLine);

                        MessageBox.Show($"[PREMIER] | Arquivo Salvo!");
                    }
                }
            }

            #endregion
            //------------------END PREMIER------------------------------------------------------------------


            //------------------USTER SAVE ARCHIVE-----------------------------------------------------------

            #region SALVAR MANUALMENTE E AUTOMATICAMENTE DOCUMENTO DA USTER

            else if (selectmaq.Text == "Uster")
            {

                for (int i = 0; i < resultadosUster.Count; i++)
                {
                    if (saveauto.Checked)
                    {
                        //Save na Pasta
                        try
                        {
                            string caminhoAutomatico = @$"\\192.168.1.100\zenlogic\Uster\U1_{OS.Text}_REP{i + 1}.h1";
                            File.WriteAllText(caminhoAutomatico, resultadosUster[i]);

                        }
                        catch
                        {
                            MessageBox.Show("Caminho Inválido! Selecioone manualmente o destino.");
                            break;
                        }
                    }
                    else
                    {
                        //Save Manual
                        MessageBox.Show("[Manual] Exportando Uster...");
                        using (SaveFileDialog dialog = new SaveFileDialog())
                        {
                            dialog.Filter = "Arquivos de Texto (*.txt)|*.txt|Todos os arquivos (*.*)|*.*";
                            dialog.FilterIndex = 1;
                            dialog.FileName = $"U1_{OS.Text}_REP{i + 1}.h1";

                            if (dialog.ShowDialog() == DialogResult.OK)
                            {
                                string caminho = dialog.FileName;

                                File.WriteAllText(caminho, resultadosUster[i], new System.Text.UTF8Encoding(false));

                                MessageBox.Show($"[USTER] | Arquivo Salvo!");
                            }
                        }
                    }
                }

            }

            else MessageBox.Show("Favor selecionar uma máquina.");
            #endregion

            //-----------------END USTER---------------------------------------------------------------------

            ArmazenarDados();
            Clean_Finish();
            LockAll();
        }
        #endregion
        //----------------------------END FINISH AND SEND ARCHIRVE LOGIC----------------------------------------------
        #region LIMPEZA LÓGICA
        private void Clean_Finish()
        {
            minhasetiquetas.Clear();
            pnlEtiquetas.Controls.Clear();
            quantidadeDeEtiquetas = 0;
            numEtiquetas.Text = "";
            numEtiquetas.Value = 0;
        }

        private void Clean_Click(object sender, EventArgs e)
        {
            minhasetiquetas.Clear();
            pnlEtiquetas.Controls.Clear();
            quantidadeDeEtiquetas = 0;
            numEtiquetas.Text = "";
            numEtiquetas.Value = 0;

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
