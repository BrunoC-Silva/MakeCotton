using System;
using System.Windows.Forms;
using ReaLTaiizor.Controls;

namespace Make_Cotton
{
    internal static class LockAndUnlockMethods
    {
        #region UNLOCK REGION

        public static void LockAll(Form1 form)
        {
            if (form == null) return;

            form.TagsGroupBox.Enabled = false;
            form.metriLabel.Enabled = false;
            form.insertBox.Enabled = false;
            form.saveauto.Checked = false;
            form.finalizarFardo.Enabled = false;
            form.dadosFechamento.Enabled = false;
            form.gestaoDados.Enabled = false;
        }

        public static void OSUnlockMachines(object sender, EventArgs e)
        {
            if (sender is Control control && control.FindForm() is Form1 form)
            {
                if (form.OS.Text.Length == 6)
                {
                    form.insertBox.Enabled = true;
                    form.TagsGroupBox.Enabled = true;
                }
            }
        }

        public static void ConfirmUnlockMetriLabel(Form1 form)
        {
            if (form == null) return;

            form.metriLabel.Enabled = true;
            form.finalizarFardo.Enabled = true;
            form.dadosFechamento.Enabled = true;
            form.gestaoDados.Enabled = true;
        }

        public static void UnlockFinishButton(Form1 form)
        {
            if (form == null) return;

            form.Finish.Enabled = true;
        }
        #endregion
    }
}