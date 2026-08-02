using System;
using System.Collections.Generic;
using System.Text;

namespace Make_Cotton
{
    internal static class LoginScreen
    {
        private static Form1 formPrincipal;
        public static void Loginscreen(Form1 form)
        {
            TextFormat.ativarForm(form);
            formPrincipal = form;
            form.Loginacess.Enabled = true;
            form.Loginacess.Visible = true;
        }

        public static void UserLogin(object sender, EventArgs e)
        {
            if (formPrincipal.password.Text == "unlockadminscreen")
            {
                formPrincipal.Loginacess.Visible = false;
                formPrincipal.Loginacess.Enabled = false;
                formPrincipal.Loginacess.Dispose();
            }
        }
    }
}
