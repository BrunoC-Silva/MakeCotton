namespace Make_Cotton
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // 1. Faz o login primeiro
            using (var loginForm = new LoginForm())
            {
                loginForm.ShowDialog();
            }

            // 2. Só depois decide qual tela principal abrir
            if (Form1.modoConsultor)
            {
                Application.Run(new Relatorios());
            }
            else
            {
                Application.Run(new Form1());
            }
        }
    }
}