using System;
using System.Globalization;
using System.Windows.Forms;

namespace Make_Cotton
{

    internal static class TextFormat
    {
        static bool faixasNaoDefinidas = false;
        static Form1 form;
        static LoginForm form2;
        public static bool logar = false;

        public static void AutoSelecionarTodoTexto(object sender, EventArgs e)
        {
            if (sender is TextBox textbox)
            {
                textbox.SelectAll();
            }
        }

        public static void ativarForm2(LoginForm newform)
        {
            form2 = newform;
        }

        public static bool LoginLiberado(bool value)
        {
            logar = true;
            return value;
        }

        public static void ativarForm(Form1 formInside)
        {
            form = formInside;
        }

        public static string MaxDefLength(string text, double textlen, double maxLen, int whatMethod)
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

        private static void ChangeFaixas()
        {
            form.avisoFaixasNaoDefinidas.Text = "• Faixas definidas — etiquetas serão marcadas fora do padrão automaticamente";
            form.avisoFaixasNaoDefinidas.ForeColor = Color.Green;
        }


        #region FORMATAÇÃO
        public static void ValidarTexto_4_1(object sender, EventArgs e)
        {
            if (faixasNaoDefinidas == false)
            {
                faixasNaoDefinidas = true;
                ChangeFaixas();
            }

            if (sender is TextBox textBox)
            {
                textBox.Text = MaxDefLength(textBox.Text, textBox.Text.Length, 4, 1);
            }


        }

        public static void ValidarTexto_3_1(object sender, EventArgs e)
        {

            if (faixasNaoDefinidas == false)
            {
                faixasNaoDefinidas = true;
                ChangeFaixas();
            }

            if (sender is TextBox textBox)
            {
                textBox.Text = MaxDefLength(textBox.Text, textBox.Text.Length, 3, 1);
            }
        }

        public static void ValidarTexto_3_2(object sender, EventArgs e)
        {
            if (faixasNaoDefinidas == false)
            {
                faixasNaoDefinidas = true;
                ChangeFaixas();
            }

            if (sender is TextBox textBox)
            {
                textBox.Text = MaxDefLength(textBox.Text, textBox.Text.Length, 3, 2);
            }
        }

        public static void ValidarTexto_2_1(object sender, EventArgs e)
        {
            if (faixasNaoDefinidas == false)
            {
                faixasNaoDefinidas = true;
                ChangeFaixas();
            }

            if (sender is TextBox textBox)
            {
                textBox.Text = MaxDefLength(textBox.Text, textBox.Text.Length, 2, 1);
            }
        }

        public static void HourFormat(object sender, EventArgs e)
        {
            if (sender is ReaLTaiizor.Controls.DungeonTextBox textbox)
            {
                int mid = textbox.Text.Length;
                try
                {
                    if (textbox.Text.Length == 4)
                    {
                        textbox.Text = $"{textbox.Text.Substring(0, mid / 2)}:{textbox.Text.Substring(mid / 2)}";

                        if (textbox.FindForm() is Form1 formPrincipal)
                        {
                            formPrincipal.Finish.Enabled = true;
                        }
                    }
                }
                catch
                {
                    MessageBox.Show("Insira uma hora válida!");
                }
            }
        }

        public static string FormatDate(string dia, string mes)
        {
            // 1. Limpa qualquer barra ou caractere não numérico que venha nas variáveis dia e mes
            string diaLimpado = new string(dia.Where(char.IsDigit).ToArray());
            string mesLimpado = new string(mes.Where(char.IsDigit).ToArray());

            // Se a pessoa digitou apenas 1 dígito (ex: dia "1" ou mês "8"), adiciona o zero à esquerda
            if (diaLimpado.Length == 1) diaLimpado = "0" + diaLimpado;
            if (mesLimpado.Length == 1) mesLimpado = "0" + mesLimpado;

            // 2. Junta os dois para formar exatamente 4 dígitos (ex: "0108")
            string apenasNumeros = diaLimpado + mesLimpado;

            // 3. Tenta converter a data no formato "ddMM"
            if (apenasNumeros.Length == 4 &&
                DateTime.TryParseExact(apenasNumeros, "ddMM", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime dataConvertida))
            {
                // Se for válida, constrói a data com o ano atual
                DateTime dataFinal = new DateTime(DateTime.Today.Year, dataConvertida.Month, dataConvertida.Day);
                return dataFinal.ToString("dd-MMM-yy", new System.Globalization.CultureInfo("en-US")).ToUpper();
            }
            else
            {
                // Se a data for inválida (ex: dia 31 no mês 02)
                Warning.Error1005();
                return DateTime.Today.ToString("dd-MMM-yy", new System.Globalization.CultureInfo("en-US")).ToUpper();
            }
        }

        public static void DateFormat(object sender, EventArgs e)
        {
            if (sender is ReaLTaiizor.Controls.DungeonTextBox textbox)
            {
                // Limpa o texto mantendo apenas os números
                string textoLimpo = textbox.Text.Replace("/", "").Trim();

                // Só aplica a barra se a pessoa digitou exatamente 4 números (ex: 0108)
                if (textoLimpo.Length == 4)
                {
                    string dia = textoLimpo.Substring(0, 2);
                    string mes = textoLimpo.Substring(2, 2);

                    textbox.Text = $"{dia}/{mes}";
                }
            }
        }

        public static void DateVerification(object sender, EventArgs e)
        {
            if (sender is TextBox textbox)
            {
                if (textbox.Text.Length < 4)
                {
                    MessageBox.Show("Insira uma data válida!");
                }
            }
        }
        #endregion
    }
}