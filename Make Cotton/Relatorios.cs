using MakeCotton.Data;
using Npgsql;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace Make_Cotton
{
    public partial class Relatorios : Form
    {
        public string produtor = "";
        public string DATA = "";
        public string HORA = "";
        public string fardoInicial = "";
        public string fardoFinal = "";
        public string resumoDivergencia = "";
        public static string modoDeEnvio = "";
        
        public Relatorios()
        {
            InitializeComponent();

            enviarDivergencia.ForeColor = Color.FromArgb(233, 107, 127);
            enviarProdutor.ForeColor = Color.FromArgb(123, 185, 246);

            dataPQAB.Validated += DateFormat;
            horaPQAB.Validated += HourFormat;
            DATAdv.Validated += DateFormat;
            HORAdv.Validated += HourFormat;

            AtualizarContadores(); // <-- novo, roda assim que a tela abre
        }


        private void AtualizarContadores()
        {
            try
            {
                var (totalPqab, totalInconforme) = RelatorioRepository.ContarRegistros();
                pqabsRegistradas.Text = totalPqab.ToString();
                divergenciasRegistradas.Text = totalInconforme.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar contadores: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public static void DateFormat(object sender, EventArgs e)
        {
            if (sender is ReaLTaiizor.Controls.DungeonTextBox textbox)
            {
                // Limpa o texto mantendo apenas os números
                string textoLimpo = textbox.Text.Replace("/", "").Trim();

                // Agora exige 8 dígitos: DD MM AAAA (ex: 20082026)
                if (textoLimpo.Length == 8)
                {
                    string dia = textoLimpo.Substring(0, 2);
                    string mes = textoLimpo.Substring(2, 2);
                    string ano = textoLimpo.Substring(4, 4);

                    textbox.Text = $"{dia}/{mes}/{ano}";
                }
            }
        }

        public static void HourFormat(object sender, EventArgs e)
        {
            if (sender is ReaLTaiizor.Controls.DungeonTextBox textbox)
            {
                string textoLimpo = textbox.Text.Replace(":", "").Trim();

                if (textoLimpo.Length == 4)
                {
                    string hora = textoLimpo.Substring(0, 2);
                    string minuto = textoLimpo.Substring(2, 2);

                    textbox.Text = $"{hora}:{minuto}";
                }
            }
        }
        private void enviarProdutor_Click(object sender, EventArgs e)
        {
            if (sender is ReaLTaiizor.Controls.Button mybutton)
            {
                if (mybutton.Name == "enviarProdutor")
                {
                    produtor = produtorPQAB.Text;
                    DATA = dataPQAB.Text;
                    HORA = horaPQAB.Text;
                    fardoInicial = fardoInicialPQAB.Text;
                    fardoFinal = fardoFinalPQAB.Text;
                    modoDeEnvio = "PQAB";
                    resumoDivergencia = "";
                }
                else
                {
                    produtor = produtorDv.Text;
                    DATA = DATAdv.Text;
                    HORA = HORAdv.Text;
                    fardoInicial = fInicialDV.Text;
                    fardoFinal = fFinalDV.Text;
                    modoDeEnvio = "INCONFORME";
                    resumoDivergencia = resumoDiv.Text; // PQAB não tem esse campo
                }
            }


            // Validação antes de tentar converter — evita a exceção
            // e dá uma mensagem clara em vez do erro cru do .NET.
            if (string.IsNullOrWhiteSpace(produtor))
            {
                MessageBox.Show("Informe o nome do produtor.", "Atenção",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!DateTime.TryParseExact(DATA, "dd/MM/yyyy", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime dataConvertida))
            {
                MessageBox.Show("Data inválida. Use o formato dia/mês/ano completo (ex: 20/08/2026).",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TimeSpan.TryParseExact(HORA, "hh\\:mm", CultureInfo.InvariantCulture,
                    out TimeSpan horaConvertida))
            {
                MessageBox.Show("Horário inválido. Use o formato HH:mm (ex: 20:30).",
                    "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                RelatorioRepository.InserirProdutor(produtor, dataConvertida, horaConvertida,
                    fardoInicial, fardoFinal, modoDeEnvio, resumoDivergencia);

                MessageBox.Show("Produtor salvo no histórico.", "Sucesso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                AtualizarContadores(); // <-- novo, roda assim que a tela abre
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao salvar: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEnviados_Click(object sender, EventArgs e)
        {
            var tela = new historicorecebimento();
            tela.ShowDialog(); // abre como janela separada, travando a atual até fechar
        }
    }
}