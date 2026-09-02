using Mysqlx.Session;
using ReaLTaiizor.Controls;
using System;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Make_Cotton
{
    internal static class LockAndUnlockMethods
    {
        #region UNLOCK REGION
        static Form1 formPrincipal;
        public static void LockAll(Form1 form)
        {
            if (form == null) return;

            form.OS.Text = "";

            form.numEtiquetas.Enabled = false;
            form.autoInsert.Enabled = false;


            form.saveauto.Checked = false;

        }
        public static void LockOs(Form1 form)
        {
            form.autoInsert.Enabled = false;
            form.numEtiquetas.Enabled = false;
        }
        public static void UnlockOs()
        {
            Form1.Instance.numEtiquetas.Enabled = true;
            Form1.Instance.autoInsert.Enabled = true;
            Form1.Instance.iniciarCaptura.Enabled = true;
        }
        public static void leaveOS(object sender, EventArgs e)
        {
            if(Form1.Instance.OS.Text.Length != 6)
            {
                Warning.Error1001();
            }
        }
        public static void OSUnlockMachines(object sender, EventArgs e)
        {
            if (sender is Control control && control.FindForm() is Form1 form)
            {
                if (form.OS.Text.Length == 6)
                {
                   UnlockOs();
                }
                else
                {
                    form.autoInsert.Enabled = false;
                    form.numEtiquetas.Enabled = false; 
                }
            }
        }
        public static void ConfirmUnlockMetriLabel(Form1 form)
        {
            if (form == null) return;

            form.metriLabel.Enabled = true;
        }
        public static void UnlockFinishButton(Form1 form)
        {
            if (form == null) return;

            form.Finish.Enabled = true;
        }
        public static void EntrarModoManual(Form1 form)
        {
            if (form == null) return;


            form.canalGroupBox.Visible = false;

            form.iniciarCaptura.Text = "Iniciar captura";
            form.prontoparainiciarcapturatext.Text = "Pronto para iniciar captura!";

            form.automaticselectedmode.Visible = false;
            form.automaticselectedmode.Enabled = false;

            form.selectmaq.Enabled = true;
            form.OS.Enabled = true;
            form.selectmaq.Visible = true;
            form.OS.Visible = true;
            form.DATA.Enabled = true;
            form.hourBox.Enabled = true;
            form.ostexto.Visible = true;
            form.maquinatexto.Visible = true;

            form.modoCaptura.Enabled = false;
            form.modoCaptura.Visible = false;
            form.manualTagGroup.Enabled = true;
            form.manualTagGroup.Visible = true;

            form.RESET.Enabled = true;
            form.RESET.Visible = true;
            form.confirmar.Enabled = true;
            form.confirmar.Visible = true;

            form.selecManual.InactiveColor = Color.FromArgb(21, 27, 38);
            form.selecManual.ForeColor = Color.White;
            form.selecAutomatica.InactiveColor = Color.White;
            form.selecAutomatica.ForeColor = Color.DarkGray;

            form.capturaviapopuptext.Visible = false;
        }
        public static void EntrarModoAutomatico(Form1 form)
        {
            if (form == null) return;

            form.canalGroupBox.Visible = true;

            form.prontoparainiciarcapturatext.Text = "Pronto para iniciar captura!";
            form.iniciarCaptura.Text = "Iniciar captura";

            form.selectmaq.Enabled = false;
            form.OS.Enabled = false;
            form.selectmaq.Visible = false;
            form.OS.Visible = false;
            form.DATA.Enabled = false;
            form.hourBox.Enabled = false;
            form.autoInsert.Enabled = false;
            form.ostexto.Visible = false;
            form.maquinatexto.Visible = false;

            form.manualTagGroup.Enabled = false;
            form.manualTagGroup.Visible = false;
            form.modoCaptura.Enabled = true;
            form.modoCaptura.Visible = true;

            form.confirmar.Enabled = false;
            form.confirmar.Visible = false;
            form.RESET.Enabled = false;
            form.RESET.Visible = false;

            form.selecManual.InactiveColor = Color.White;
            form.selecManual.ForeColor = Color.DarkGray;
            form.selecAutomatica.InactiveColor = Color.FromArgb(21, 27, 38);
            form.selecAutomatica.ForeColor = Color.White;

            form.automaticselectedmode.Visible = true;
            form.automaticselectedmode.Enabled = true;

            form.capturaviapopuptext.Visible = true;
        }
        public static void ModoPorEtiqueta(Form1 form)
        {
            if (form == null) return;

            form.porWhat = "porEtiq";

            form.canalTextbox.Text = "CANAL  |  ETIQUETA";

            form.selectmaq.Enabled = true;
            form.OS.Enabled = true;
            form.selectmaq.Visible = true;
            form.OS.Visible = true;
            form.DATA.Enabled = true;
            form.hourBox.Enabled = true;
            form.ostexto.Visible = true;
            form.maquinatexto.Visible = true;

            form.porEtiq.InactiveColor = Color.FromArgb(21, 27, 38);
            form.porEtiq.ForeColor = Color.White;
            form.porParam.InactiveColor = Color.White;
            form.porParam.ForeColor = Color.DarkGray;

            form.iniciarCaptura.Enabled = true;

            form.textoModocaptura.Text = "Leitura automática por canal de etiqueta";

            form.capturaviapopuptext.Visible = false;
        }
        public static void ModoPorParametro(Form1 form)
        {
            if (form == null) return;

            form.porWhat = "porParam";

            form.canalTextbox.Text = "CANAL  |  PARAMETRO";

            form.selectmaq.Enabled = false;
            form.OS.Enabled = false;
            form.selectmaq.Visible = false;
            form.OS.Visible = false;
            form.DATA.Enabled = false;
            form.hourBox.Enabled = false;
            form.autoInsert.Enabled = false;
            form.ostexto.Visible = false;
            form.maquinatexto.Visible = false;

            form.porParam.InactiveColor = Color.FromArgb(21, 27, 38);
            form.porParam.ForeColor = Color.White;
            form.porEtiq.InactiveColor = Color.White;
            form.porEtiq.ForeColor = Color.DarkGray;

            form.textoModocaptura.Text = "Leitura automática por canal de parametro";

            form.capturaviapopuptext.Visible = true;
        }

        public static void ModoAnalistaI(Form1 form)
        {
            form.selectmaq.Enabled = false;
            form.manualTagGroup.Enabled = false;
            form.OS.Enabled = false;
            form.gestaoDados.Enabled = false;
            form.dadosFechamento.Enabled = false;
            form.finalizarGroupbox.Enabled = false;
            form.menuLateralButton.Enabled = false;
            form.porEtiq.Enabled = false;
            form.selecManual.Enabled = false;
        }
        #endregion
    }
}