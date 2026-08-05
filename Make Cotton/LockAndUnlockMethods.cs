using System;
using System.Windows.Forms;
using ReaLTaiizor.Controls;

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

            form.TagsGroupBox.Enabled = false;
            form.numEtiquetas.Enabled = false;
            form.autoInsert.Enabled = false;

            form.metriLabel.Enabled = false;

            form.saveauto.Checked = false;
            form.finalizarFardo.Enabled = false;

        }

        public static void LockOs(Form1 form)
        {
            form.autoInsert.Enabled = false;
            form.numEtiquetas.Enabled = false;
        }

        public static void UnlockOs()
        {
            Form1.Instance.TagsGroupBox.Enabled = true;
            Form1.Instance.numEtiquetas.Enabled = true;
            Form1.Instance.autoInsert.Enabled = true;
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
                    //SE AS OSCADASTRADAS NAO CONTEREM A OS DIGITADA...
                    if (form.dadosArmazenados.ContainsKey(form.OS.Text) && form.dadosArmazenados.TryGetValue(form.OS.Text, out int qtd) && qtd > 20)
                    {
                        form.autoInsert.Enabled = false;
                        form.numEtiquetas.Enabled = false;
                        Warning.Error1000();
                    }
                    else
                    {
                        UnlockOs();
                    }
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
            form.finalizarFardo.Enabled = true;
        }

        public static void UnlockFinishButton(Form1 form)
        {
            if (form == null) return;

            form.Finish.Enabled = true;
        }
        #endregion
    }
}