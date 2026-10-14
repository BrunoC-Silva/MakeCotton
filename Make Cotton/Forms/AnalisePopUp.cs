using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;

namespace Make_Cotton
{
    public partial class AnalisePopUp : Form
    {
        #region instancias, variaveis e declarações
        public static bool analiseOn = false;
        public static string returnName = "";
        public static bool modoDeCaptura = false;
        public static int numeroDeRepeticoesCaptura = 0;

        Color defaultColor = Color.FromArgb(29, 104, 91);
        Color startedColor = Color.FromArgb(23, 85, 71);
        #endregion
        public AnalisePopUp()
        {
            InitializeComponent();

            Form1.instance_popup = this;
            versaoPopup.Text = TextFormat.versaoMake;

            var ignoredButtons = new[] { micButton, strButton, lenButton, unfButton, rdButton, bButton };

            foreach (var i in ignoredButtons)
            {
                i.ForeColor = Color.FromArgb(64, 64, 64);
            }

            //não faço a minima ideia do por que isso tá aqui
            typeof(Form).InvokeMember("DoubleBuffered",
            BindingFlags.SetProperty | BindingFlags.Instance | BindingFlags.NonPublic,
            null, this, new object[] { true });
            //---
            Header.MouseDown += barraTopo_MouseDown; // atribuição da movimentação da janela por meio do MouseDown do Header
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);

            analiseOn = false;

            numeroDeRepeticoesCaptura = 0;
            modoDeCaptura = false;

        } // lógica ao fechar o POPUP
        #region REGIÃO MOVER FORMS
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
        public void ativarParametros_click(object sender, EventArgs e)
        {
            var ignoredButtons = new[] { micButton, strButton, lenButton, unfButton, rdButton, bButton };
            analiseOn = true;

            foreach (Control i in modoativo.Controls)
            {
                if (i is ReaLTaiizor.Controls.Button mybutton)
                {
                    if (i == sender)
                    {
                        // Este é o botão clicado (Destaca com a cor ativa)
                        returnName = mybutton.Name;
                        mybutton.InactiveColor = Color.FromArgb(23, 85, 71);
                    }
                    else
                    {
                        if (!ignoredButtons.Contains(i))
                        {
                            // Todos os outros botões (Voltam para a cor padrão e continuam clicáveis)
                            mybutton.InactiveColor = Color.FromArgb(29, 104, 91);
                        }
                    }
                    if (!ignoredButtons.Contains(i))
                    {
                        mybutton.Enabled = true; // Garante que todos continuem ativos para novas seleções
                        mybutton.Invalidate();  // Força o componente visual a atualizar
                    }
                }
            }
        } // lógica para selecionar parametro
        private void quantidadeDeRepeticao_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!String.IsNullOrEmpty(quantidadeDeRepeticao.Text))
                {
                    iniciarCaptura.Enabled = true;
                }
                else
                {
                    iniciarCaptura.Cursor = Cursors.Help;
                    iniciarCaptura.Enabled = false;
                }
            }
            catch (Exception)
            {

                throw;
            }

        } // quantidade de vezes que vai repetir
        private void habilitarCaptura()
        {
            iniciarCaptura.InactiveColor = startedColor;
            iniciarCaptura.Text = "⏸ Finalizar captura";

            numeroDeRepeticoesCaptura = Convert.ToInt32(quantidadeDeRepeticao.Text);

            modoDeCaptura = true;
            analiseOn = true;
        }// lógica por trás de ativar a captura
        public void desabilitarCaptura()
        {
            iniciarCaptura.InactiveColor = defaultColor;
            iniciarCaptura.Text = "► Iniciar captura";

            numeroDeRepeticoesCaptura = 0;
            modoDeCaptura = false;
            analiseOn = false;
        }// lógica por trás de desativar a captura 
        public void iniciarCaptura_Click(object sender, EventArgs e)
        {
            try
            {
                if (!String.IsNullOrEmpty(quantidadeDeRepeticao.Text))
                {
                    iniciarCaptura.Cursor = Cursors.Hand;

                    if (iniciarCaptura.Text == "► Iniciar captura")
                    {
                        habilitarCaptura();
                    }
                    else
                    {
                        desabilitarCaptura();
                    }
                }
                else
                {
                    Warning.Error1006();
                }
            }
            catch (Exception)
            {

                throw;
            }

        } // lógica para iniciar a captura

        private void button1_Click(object sender, EventArgs e)
        {
            Warning.ShortCuts();
        }
    }
}
