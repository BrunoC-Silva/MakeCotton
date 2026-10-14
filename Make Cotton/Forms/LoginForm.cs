using MakeCotton.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Make_Cotton
{
    public partial class LoginForm : Form
    {
        private bool loginLiberado = false;
        public LoginForm()
        {

            InitializeComponent();
            GlobalKeyboardHook.KeyIntercepted += HandleGlobalKey;

            aceitarTermosButton.Click += aceitarTermos;
            recusarTermosButton.Click += recusarTermos;
            recusarTermosButton.ForeColor = Color.Black;
            termosResponsabilidade.Click += unlockAceitarTermos;
            CloseLogin.Click += Encerrar;

            termos.Text = "Termos de Serviço\r\n" +
                "1-Licença de Uso: a utilização deste software concede ao usuário uma licença limitada, não exclusiva e intransferível para uso das funcionalidades disponibilizadas.\r\n\r\n" +
                "2-Propriedade e Direitos: fica expressamente proibida a cópia, engenharia reversa, descompilação, distribuição não autorizada ou comercialização de qualquer parte deste sistema sem a prévia autorização por escrito do titular dos direitos (Bruno Correia).\r\n\r\n" +
                "3-Atualizações: o desenvolvedor reserva-se o direito de implementar melhorias, modificações no layout ou atualizações de segurança sem aviso prévio, para garantir o bom funcionamento do sistema.\r\n\n" +
                "Termo de Responsabilidade do Usuário\r\n" +
                "Ao utilizar o Make Cotton, o usuário declara estar ciente e concordar integralmente com as seguintes condições:\r\n\r\n" +
                "1-Inserção de Dados: o usuário é o único responsável pela exatidão, precisão e integridade de todos os dados inseridos no sistema (incluindo Ordens de Serviço, identificação de máquinas, quantidades de etiquetas e parâmetros de fibra).\r\n\r\n" +
                "2-Conferência das Métricas: recomenda-se a conferência prévia dos valores de mínimo e máximo inseridos nas métricas (MIC, LEN, UNF, STR, RD, +B, AREA) antes da realização do fechamento definitivo e emissão/exportação de relatórios.\r\n\r\n" +
                "3-Uso Adequado: o usuário compromete-se a utilizar o software estritamente para os fins operacionais previstos, isentando o desenvolvedor de quaisquer danos indiretos, perdas de dados por mau uso da máquina do usuário ou paralisações causadas por uso indevido do sistema.\r\n\n" +
                "Propriedade Intelectual: Todos os direitos reservados. Este software, seu código-fonte, interface visual e marca são de propriedade exclusiva do desenvolvedor Bruno Correia.\r\n\n" +
                "Suporte e Contato\r\n" +
                "Teve alguma dúvida, encontrou um problema ou precisa de suporte técnico? Entre em contato diretamente com o desenvolvedor:\r\n\r\n" +
                "brunocorreiasilvaa@gmail.com";
        }

        private void Encerrar(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private bool HandleGlobalKey(Keys key, bool isKeyDown)
        {
            if (isKeyDown && key == Keys.Enter && this.ContainsFocus)
            {
                UserLogin(null, EventArgs.Empty);
                return true; // consome a tecla
            }
            return false; // não era comigo, deixa passar
        }
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            GlobalKeyboardHook.KeyIntercepted -= HandleGlobalKey; // crítico! evita vazar referência de form fechado
            base.OnFormClosed(e);
        }

        public async void UserLogin(object? sender, EventArgs e)
        {
            string usuario = user.Text;
            string senha = password.Text;

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(senha))
            {
                MessageBox.Show("Preencha usuário e senha.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Assíncrono: não congela a janela enquanto o Neon responde.
                var (ok, nivel) = await DatabaseHelper.ValidarLoginAsync(usuario, senha);

                if (ok)
                {
                    MessageBox.Show("Login realizado com sucesso!", "Sucesso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    switch (nivel)
                    {
                        case "admin":
                            MessageBox.Show($"Usuario: {usuario}, acesso {nivel} liberado com sucesso!");
                            break;
                        case "consultor":
                            MessageBox.Show($"Usuario: {usuario}, acesso {nivel} liberado com sucesso!");
                            Form1.modoConsultor = true;
                            break;
                        case "analista":
                            MessageBox.Show($"Usuario: {usuario}, acesso {nivel} liberado com sucesso!");
                            break;
                        case "analista_I":
                            MessageBox.Show($"Usuario: {usuario}, acesso {nivel} liberado com sucesso!");
                            Form1.modoAnalistaJunior = true;
                            break;
                    }

                    SessaoUsuario.UsuarioNome = usuario;
                    SessaoUsuario.NivelAcesso = nivel ?? string.Empty;

                    TextFormat.LoginLiberado(loginLiberado);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Usuário ou senha inválidos.", "Erro",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao validar login: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        internal static class SessaoUsuario
        {
            public static string UsuarioNome { get; set; } = string.Empty;
            public static string NivelAcesso { get; set; } = string.Empty;
        }

        private void unlockAceitarTermos(object sender, EventArgs e)
        {
            if (sender is ReaLTaiizor.Controls.AirCheckBox checkbox)
            {
                if (checkbox.Checked == true)
                {

                    aceitarTermosButton.Enabled = true;
                }
            }
        }

        private void aceitarTermos(object sender, EventArgs e)
        {
            if (termosResponsabilidade.Checked == true)
            {
                telaDeAjuda.Enabled = false;
                telaDeAjuda.Visible = false;
                telaDeAjuda.Dispose();
                termosResponsabilidade.Checked = false;
            }
        }
        private void recusarTermos(object sender, EventArgs e)
        {
            if (termosResponsabilidade.Checked == false)
            {
                Environment.Exit(0);
            }
        }

        private void entrarCampoDeLogin(object sender, EventArgs e)
        {
            loginButton.BorderColor = Color.Blue;
        }
    }
}
