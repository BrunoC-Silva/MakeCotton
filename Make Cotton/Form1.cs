using Firebase.Auth;
using Firebase.Auth.Providers;
using ReaLTaiizor.Controls;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using ZstdSharp.Unsafe;
using static System.Net.Mime.MediaTypeNames;

namespace Make_Cotton
{
    public partial class Form1 : Form
    {
        private Random random = new Random();
        private List<DungeonTextBox> minhasetiquetas = new List<DungeonTextBox>();
        int quantidadeDeEtiquetas = 0;
        public Form1()
        {
            InitializeComponent();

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

        private void unlockTag(object sender, EventArgs e)
        {
            tags.Enabled = true;
        }

        private void unlockMetrics()
        {
            metriLabel.Enabled = true;
        }

        private void unlockDateandHour(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(OS.Text) || OS.Text.Length < 6)
            {
                MessageBox.Show("Valor de OS Inválido!");
            }
            else
            {
                DATA.Enabled = true;
                hourBox.Enabled = true;
            }
        }

        private void DateVerification(object sender, EventArgs e)
        {
            if (DATA.Text.Length < 4)
            {
                MessageBox.Show("Insira uma data válida!");
            }
        }

        private void unlockFinish()
        {
            Finish.Enabled = true;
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
                        unlockFinish();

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

            int.TryParse(dia, out int Dia);
            int.TryParse(mes, out int Mes);

            DateTime date = new DateTime(DateTime.Today.Year, Mes, Dia);
            string nomeMes = date.ToString("dd-MMM-yy").ToUpper();
            string completeDateUster = $"{nomeMes}";
            return completeDateUster;
        }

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

        private void txtDinamico_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != (char)8)
            {
                e.Handled = true;
            }
        }

        //SELECT AND CREATE DETERMINATED NUMBER OF LABELS
        int quantidadeanterior = 0;
        int i = 0;
        int posicaoTop = 0;
        int posicaoLeft = 27;
        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            int quantidade = (int)numEtiquetas.Value;

            if (quantidade > quantidadeanterior)
            {
                DungeonTextBox novotxtcustom = new DungeonTextBox();

                novotxtcustom.Name = "txtDinamico_" + i++;
                novotxtcustom.Width = 180;
                novotxtcustom.Height = 25;
                novotxtcustom.Leave += textChanged;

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

        private void textChanged(object sender, EventArgs e)
        {
            if(sender is DungeonTextBox textbox)
            {
                var color = pnlEtiquetas.BackColor;
                var color2 = pnlEtiquetas.ForeColor;

                for (int i = 0; i < minhasetiquetas.Count; i++)
                {
                    pnlEtiquetas.Controls[i].BackColor = color;
                    pnlEtiquetas.Controls[i].ForeColor = color2;
                }
                bool duplicadoEncontrado = false;
                var a = textbox.Text;
                for(int i = 0; i < minhasetiquetas.Count; i++)
                {
                    if(minhasetiquetas.Count != 1)
                    {
                        if (minhasetiquetas[i] != textbox && minhasetiquetas[i].Text == a)
                        {
                            pnlEtiquetas.Controls[i].BackColor = Color.Red;
                            pnlEtiquetas.Controls[i].ForeColor = Color.Green;
                            MessageBox.Show("[ERROR 1003-2] Etiqueta duplicada identificada!");
                            duplicadoEncontrado = true;
                        }
                    }

                }

                if (duplicadoEncontrado)
                {
                    textbox.BackColor = Color.Red;
                    textbox.ForeColor = Color.Green;
                }
            }
        }

        //CONFIRM BUTTON TO SEND TAG NUMBER
        private void sender_Click(object sender, EventArgs e)
        {
            //returns the number of labels generated
            quantidadeDeEtiquetas = (int)numEtiquetas.Value;
            bool duplicadas = false;
            bool vazio = false;
            var color = pnlEtiquetas.BackColor;
            var color2 = pnlEtiquetas.ForeColor;

            for (int i = 0; i < minhasetiquetas.Count; i++)
            {
                pnlEtiquetas.Controls[i].BackColor = color;
                pnlEtiquetas.Controls[i].ForeColor = color2;
            }

            for (int i = 0; i < minhasetiquetas.Count; i++)
            {
                if (minhasetiquetas[i].Text == "")
                {
                    vazio = true;
                }
            }


            if (quantidadeDeEtiquetas <= 0)
            {
                MessageBox.Show("[ERROR 1001] A Quantidade de etiquetas deve ser >= 1");
            }
            else if (vazio == true)
            {
                MessageBox.Show("[ERROR 1002] O Valor da etiqueta não pode ser NULO!");
            }
            else
            {
                for (int i = 0; i < minhasetiquetas.Count; i++)
                {
                    for (int j = i + 1; j < minhasetiquetas.Count; j++)
                    {
                        if (minhasetiquetas[i].Text == minhasetiquetas[j].Text && minhasetiquetas[i].Text != "")
                        {
                            pnlEtiquetas.Controls[i].BackColor = Color.Blue;
                            pnlEtiquetas.Controls[i].ForeColor = Color.Blue;
                            pnlEtiquetas.Controls[j].BackColor = Color.Red;
                            pnlEtiquetas.Controls[j].ForeColor = Color.Red;
                            duplicadas = true;
                        }
                    }

                }
                if (duplicadas == true)
                {
                    MessageBox.Show("[ERROR 1003] Etiqueta duplicada identificada!");
                }
                else
                {
                    MessageBox.Show($"Quantidade de Etiquetas Geradas{quantidadeDeEtiquetas}");
                    unlockMetrics();
                }

            }


        }
        private void selectAll(object sender, EventArgs e)
        {
            if (sender is TextBox textbox)
            {
                textbox.SelectAll();
            }
        }

        // I DONT HAVE IDEA ON THE REASON OF BEING HERE
        private void uhmlMin_TextChanged(object sender, EventArgs e)
        {
            uhmlMin.Text = maxDefLength(uhmlMin.Text, uhmlMin.Text.Length, 4, 1);
        }

        //max length and formating label values of cotton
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

        private double obterMedia(string minText, string maxText)
        {
            double.TryParse(minText, out double min);
            double.TryParse(maxText, out double max);
            return (gerarMedia(min, max));
        }

        //calculate and generates archive button
        private void btnGerarArquivo_Click(object sender, EventArgs e)
        {
            List<string> resultadosPremier = new List<string>();
            List<string> resultadosUster = new List<string>();
            string resultLine = "";

            //generates the median of min and max, create a new variable with the result.
            for (int i = 0; i < minhasetiquetas.Count; i++)
            {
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


                //------------------------------------PREMIER RESULT--------------------------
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

                //------------------------------------USTER RESULT--------------------------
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

            }

            //run in resultados string and recover line by line
            foreach (string v in resultadosPremier)
            {
                resultLine += $"{v}\n";
            }

            //------------------PREMIER SAVE ARCHIVE--------------------------------------------------------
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
            //END PREMIER------------------------------------------


            //------------------USTER SAVE ARCHIVE----------------------------------------------------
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
            //END USTER------------------------------------------------

            Clean_Finish();
            Finish.Enabled = false;
            int segundos = 3;
            while (segundos > 0)
            {
                Thread.Sleep(1000);
                segundos--;

                if (segundos == 0)
                {
                    Finish.Enabled = true;
                }
            }


        }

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

        private void form_Click(object sender, EventArgs e)
        {

        }
    }
}
