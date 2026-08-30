using System;
using System.Drawing;
using System.Drawing.Text;
using System.Windows.Forms;

namespace Make_Cotton
{
    public partial class historicorecebimento : Form
    {
        public historicorecebimento()
        {
            InitializeComponent();
            EstilizarGrid();
            CarregarDados();
        }
        private void AjustarColunaResumo()
        {
            if (dataGridView1.Columns["resumo_divergencia"] == null)
                return;

            // Pesos relativos — o total não precisa somar 100, é só proporção entre as colunas
            dataGridView1.Columns["produtor"].FillWeight = 140;
            dataGridView1.Columns["data_pqab"].FillWeight = 90;
            dataGridView1.Columns["hora_pqab"].FillWeight = 80;
            dataGridView1.Columns["fardo_inicial"].FillWeight = 90;
            dataGridView1.Columns["fardo_final"].FillWeight = 90;
            dataGridView1.Columns["modo"].FillWeight = 100;
            dataGridView1.Columns["resumo_divergencia"].FillWeight = 180;
            dataGridView1.Columns["criado_em"].FillWeight = 110;

            dataGridView1.Columns["resumo_divergencia"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        }
        private void EstilizarGrid()
        {
            // Comportamento — tira a "bagunça" de redimensionar na mão
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.AllowUserToAddRows = false;      // tira aquela linha vazia extra no final
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ReadOnly = true;                  // é consulta, ninguém deveria editar aqui
            dataGridView1.MultiSelect = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.RowHeadersVisible = false;        // remove aquela coluna cinza triangular à esquerda

            // Preenchimento — colunas ocupam 100% da largura, sem sobrar espaço em branco
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.ColumnHeadersHeight = 38;
            dataGridView1.RowTemplate.Height = 32;

            // Bordas e fundo — visual mais limpo, sem grade pesada de linhas
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.GridColor = ColorTranslator.FromHtml("#DEE6F0"); // cinza-azulado leve

            // Cabeçalho — navy escuro, texto branco, negrito (igual ao resto do app)
            dataGridView1.EnableHeadersVisualStyles = false; // obrigatório pra cor customizada funcionar
            dataGridView1.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#16294A");
            dataGridView1.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dataGridView1.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            // Células — fonte, cor de seleção, espaçamento
            dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dataGridView1.DefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#1D2A3D");
            dataGridView1.DefaultCellStyle.SelectionBackColor = ColorTranslator.FromHtml("#a1f6ff");
            dataGridView1.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridView1.DefaultCellStyle.Padding = new Padding(6, 4, 6, 4);

            // Linhas alternadas (efeito "zebra") — ajuda a ler linha por linha
            dataGridView1.AlternatingRowsDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#F4F7FB");
        }

        private void historicorecebimento_Load(object sender, EventArgs e)
        {
            // mantido caso o evento esteja ligado no Designer;
            // não faz mal chamar de novo, CarregarDados só substitui o DataSource.
        }

        private void CarregarDados()
        {
            try
            {
                dataGridView1.DataSource = RelatorioRepository.BuscarProdutores();
                RenomearColunas();
                AjustarColunaResumo();   // <-- novo
                dataGridView1.CellFormatting += DataGridView1_CellFormatting;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao carregar histórico: {ex.Message}", "Erro",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns[e.ColumnIndex].Name != "produtor")
                return;

            var modo = dataGridView1.Rows[e.RowIndex].Cells["modo"].Value?.ToString();
            var nomeProdutor = e.Value?.ToString();

            string prefixo = modo == "PQAB" ? "[PQAB]" : "[Inconforme]";
            e.Value = $"{prefixo} {nomeProdutor}";
            e.FormattingApplied = true;
        }

        private void RenomearColunas()
        {
            string auxiliar = "";
            if(Relatorios.modoDeEnvio == "PQAB")
            {
                auxiliar = "PQAB";
            }
            else
            {
                auxiliar = "Inconforme";
            }

            // Nome da coluna no banco -> texto amigável no cabeçalho
            if (dataGridView1.Columns["produtor"] != null)
                dataGridView1.Columns["produtor"].HeaderText = "Produtor";
            if (dataGridView1.Columns["data_pqab"] != null)
                dataGridView1.Columns["data_pqab"].HeaderText = "Data";
            if (dataGridView1.Columns["hora_pqab"] != null)
                dataGridView1.Columns["hora_pqab"].HeaderText = "Horário";
            if (dataGridView1.Columns["fardo_inicial"] != null)
                dataGridView1.Columns["fardo_inicial"].HeaderText = "Fardo Inicial";
            if (dataGridView1.Columns["fardo_final"] != null)
                dataGridView1.Columns["fardo_final"].HeaderText = "Fardo Final";
            if (dataGridView1.Columns["criado_em"] != null)
                dataGridView1.Columns["criado_em"].HeaderText = "Registrado em";
            if (dataGridView1.Columns["modo"] != null)
                dataGridView1.Columns["modo"].HeaderText = $"MODO: {auxiliar}";
            if (dataGridView1.Columns["resumo_divergencia"] != null)
                dataGridView1.Columns["resumo_divergencia"].HeaderText = "Resumo da Divergência";
        }
    }
}