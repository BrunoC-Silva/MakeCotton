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
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            GlobalKeyboardHook.Install();
            Application.ApplicationExit += (s, e) => GlobalKeyboardHook.Uninstall();
            // 1. Faz o login primeiro
            using (var loginForm = new LoginForm())
            {
                loginForm.ShowDialog();
            }

            // Se o login não foi concluído (usuário fechou/cancelou a janela),
            // encerra em vez de abrir a tela principal em branco.
            if (!TextFormat.logar)
            {
                return;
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