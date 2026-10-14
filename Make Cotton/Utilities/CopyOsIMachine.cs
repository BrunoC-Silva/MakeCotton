using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using OpenCvSharp;

namespace Make_Cotton
{
    public class CopyOsIMachine
    {
        #region UPDATE REGION
        [DllImport("user32.dll")]
        private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, int dwExtraInfo);

        private const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        private const uint MOUSEEVENTF_LEFTUP = 0x0004;


        public void btnCapturarDados_Click(object? sender, EventArgs e)
        {
            // 1. Minimiza para não atrapalhar a captura


            string caminhoOS = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "OS.png");
            string caminhoMAQ = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "MAQ.png");

            if (!File.Exists(caminhoOS) || !File.Exists(caminhoMAQ))
            {
                Form1.Instance.WindowState = FormWindowState.Normal;
                MessageBox.Show("As imagens de referência 'OS.png' e 'MAQ.png' não foram encontradas na pasta do aplicativo!",
                                "Erro de Arquivo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. Captura a tela inteira
            Rectangle areaTela = Screen.PrimaryScreen!.Bounds;
            using (Bitmap screenshot = new Bitmap(areaTela.Width, areaTela.Height, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(screenshot))
                {
                    g.CopyFromScreen(0, 0, 0, 0, areaTela.Size);
                }

                // Convertemos o print e os modelos para Mat (formato do OpenCV)
                Mat matTela;
                using (MemoryStream stream = new MemoryStream())
                {
                    screenshot.Save(stream, System.Drawing.Imaging.ImageFormat.Bmp);
                    matTela = Mat.FromImageData(stream.ToArray(), ImreadModes.Color);
                }
                using (Mat matOS = Cv2.ImRead(caminhoOS, ImreadModes.Color))
                using (Mat matMAQ = Cv2.ImRead(caminhoMAQ, ImreadModes.Color))
                {
                    // Busca a posição do elemento OS
                    System.Drawing.Point? posOS = LocalizarTemplate(matTela, matOS);

                    // Busca a posição do elemento MAQ
                    System.Drawing.Point? posMAQ = LocalizarTemplate(matTela, matMAQ);

                    string valorOS = "Não encontrado";
                    string valorMAQ = "Não encontrado";

                    // 3. Captura da OS
                    if (posOS.HasValue)
                    {
                        // Desloca de 10 a 20 pixels para baixo do centro do template encontrado
                        int clickX = posOS.Value.X + (matOS.Width / 2);
                        int clickY = posOS.Value.Y + matOS.Height + 15;

                        valorOS = CopiarTextoPorClique(clickX, clickY);
                    }

                    // 4. Captura da MAQ
                    if (posMAQ.HasValue)
                    {
                        // Desloca de 10 a 20 pixels para baixo do centro do template encontrado
                        int clickX = posMAQ.Value.X + (matMAQ.Width / 2);
                        int clickY = posMAQ.Value.Y + matMAQ.Height + 7;

                        valorMAQ = CopiarTextoPorClique(clickX, clickY);
                    }


                    // Mensagem de aviso de sucesso ou falha
                    if (posOS.HasValue && posMAQ.HasValue)
                    {

                        try
                        {
                            if (Form1.Instance.selectmaq.Items.Count == 9)
                            {
                                Form1.Instance.selectmaq.Items.RemoveAt(0);
                            }
                            Form1.Instance.OS.Text = valorOS;
                            Form1.Instance.selectmaq.SelectedIndex = Convert.ToInt32(valorMAQ) + 1;
                        }
                        catch
                        {
                        }
                  
                    }
                    else
                    {
                        string detalhes = "";
                        if (!posOS.HasValue) detalhes += "- Padrão 'OS.png' não foi localizado na tela.\n";
                        if (!posMAQ.HasValue) detalhes += "- Padrão 'MAQ.png' não foi localizado na tela.\n";

                        MessageBox.Show($"Não foi possível capturar todos os dados:\n\n{detalhes}\nOS: {valorOS}\nMAQ: {valorMAQ}",
                                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
        }

        // Função que procura a sub-imagem (template) na tela inteira usando OpenCV
        private System.Drawing.Point? LocalizarTemplate(Mat tela, Mat template, double precisaoMinima = 0.8)
        {
            using (Mat result = new Mat())
            {
                Cv2.MatchTemplate(tela, template, result, TemplateMatchModes.CCoeffNormed);
                Cv2.MinMaxLoc(result, out _, out double maxVal, out _, out OpenCvSharp.Point maxLoc);

                // Se o nível de correspondência for superior a 80% (0.8)
                if (maxVal >= precisaoMinima)
                {
                    return new System.Drawing.Point(maxLoc.X, maxLoc.Y);
                }
            }
            return null;
        }

        // Clica nas coordenadas, executa Ctrl+A, Ctrl+C e lê o valor da área de transferência
        private string CopiarTextoPorClique(int x, int y)
        {
            // 1. Limpa a área de transferência antes de começar
            Clipboard.Clear();

            // 2. Posiciona o cursor exatamente nas coordenadas
            Cursor.Position = new System.Drawing.Point(x, y);
            Thread.Sleep(100); // Dá tempo ao sistema para atualizar a posição do mouse

            // 3. Clique ÚNICO para dar foco no campo/célula
            mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
            mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
            Thread.Sleep(20); // Aguarda o campo receber o foco do clique

            // 4. Envia F2 para entrar em modo de edição e auto-selecionar o texto
            SendKeys.SendWait("{F2}");
            Thread.Sleep(50);

            // 5. Garantia extra: Envia Ctrl + A para garantir que todo o conteúdo esteja destacado
            SendKeys.SendWait("^+{LEFT}");
            SendKeys.SendWait("^a");
            Thread.Sleep(50);

            // 6. Envia Ctrl + C para copiar
            SendKeys.SendWait("^c");
            Thread.Sleep(50); // Tempo necessário para o Windows gravar na área de transferência

            // 7. Lê o conteúdo copiado com tentativa de repetição (Retry) para evitar falhas de timing
            for (int i = 0; i < 5; i++)
            {
                if (Clipboard.ContainsText())
                {
                    string textoCopiado = Clipboard.GetText().Trim();
                    if (!string.IsNullOrEmpty(textoCopiado))
                    {
                        return textoCopiado;
                    }
                }
                Thread.Sleep(50); // Se o Windows ainda não processou o Clipboard, aguarda 50ms e tenta novamente
            }

            return "Não encontrado";
        }
        #endregion
    }
}
