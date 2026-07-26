using System;
using System.Windows.Forms;

namespace Make_Cotton
{
    internal class TextFormat
    {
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

        public static void ValidarTexto_4_1(object sender, EventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.Text = MaxDefLength(textBox.Text, textBox.Text.Length, 4, 1);
            }
        }

        public static void ValidarTexto_3_1(object sender, EventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.Text = MaxDefLength(textBox.Text, textBox.Text.Length, 3, 1);
            }
        }

        public static void ValidarTexto_3_2(object sender, EventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.Text = MaxDefLength(textBox.Text, textBox.Text.Length, 3, 2);
            }
        }

        public static void ValidarTexto_2_1(object sender, EventArgs e)
        {
            if (sender is TextBox textBox)
            {
                textBox.Text = MaxDefLength(textBox.Text, textBox.Text.Length, 2, 1);
            }
        }

        public static void HourFormat(object sender, EventArgs e)
        {
            if (sender is TextBox textbox)
            {
                int mid = textbox.Text.Length;
                try
                {
                    if (textbox.Text.Length == 4)
                    {
                        textbox.Text = $"{textbox.Text.Substring(0, mid / 2)}:{textbox.Text.Substring(mid / 2)}";

                        // Opcional: Se precisar desbloquear o botão, chame a partir da janela pai
                        if (textbox.FindForm() is Form1 formPrincipal)
                        {
                            formPrincipal.UnlockFinishButton();
                        }
                    }
                }
                catch
                {
                    MessageBox.Show("Insira uma hora válida!");
                }
            }
        }

        public string FormatDate(string dia, string mes)
        {
            int.TryParse(dia, out int intDia);
            int.TryParse(mes, out int intMes);

            DateTime date;
            try
            {
                date = new DateTime(DateTime.Today.Year, intMes, intDia);
            }
            catch
            {
                MessageBox.Show(
                   "[ERROR 1005] DATA INVÁLIDA!",
                   "Atenção - Make Cotton",
                   MessageBoxButtons.OK,
                   MessageBoxIcon.Warning
                );
                date = DateTime.Today;
            }

            return date.ToString("dd-MMM-yy").ToUpper();
        }

        public static void DateFormat(object sender, EventArgs e)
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

        public void DateVerification(object sender, EventArgs e)
        {
            if (sender is TextBox textbox)
            {
                if (textbox.Text.Length < 4)
                {
                    MessageBox.Show("Insira uma data válida!");
                }
            }
        }
    }
}