using System;
using System.Windows.Forms;
using System.Data;
using System.IO;

namespace SGE
{
    public partial class UcReports : UserControl
    {
        public UcReports()
        {
            InitializeComponent();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            // Simulação de filtro (depois conecta ao banco)
            dgvResultado.Rows.Clear();

            // Filtros básicos
            string modelo = cbModelo.SelectedItem?.ToString();
            string localizacao = cbLocalizacao.SelectedItem?.ToString();
            string ativo = cbAtivo.SelectedItem?.ToString();
            string alugado = cbAlugado.SelectedItem?.ToString();

            // Adiciona resultado simulado
            dgvResultado.Rows.Add("PT-123", "ST-456", "TI", "Latitude 5510", "Dell", "Ativo", "Sim");
            dgvResultado.Rows.Add("PT-789", "ST-999", "RH", "ThinkPad E14", "Lenovo", "Inativo", "Não");
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (dgvResultado.Rows.Count == 0)
            {
                MessageBox.Show("Nenhum dado para exportar.");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel CSV (*.csv)|*.csv";
            sfd.FileName = "relatorio_maquinas.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                using (StreamWriter sw = new StreamWriter(sfd.FileName))
                {
                    // Cabeçalhos
                    for (int i = 0; i < dgvResultado.Columns.Count; i++)
                    {
                        sw.Write(dgvResultado.Columns[i].HeaderText);
                        if (i < dgvResultado.Columns.Count - 1) sw.Write(";");
                    }
                    sw.WriteLine();

                    // Dados
                    foreach (DataGridViewRow row in dgvResultado.Rows)
                    {
                        for (int i = 0; i < row.Cells.Count; i++)
                        {
                            sw.Write(row.Cells[i].Value?.ToString());
                            if (i < row.Cells.Count - 1) sw.Write(";");
                        }
                        sw.WriteLine();
                    }
                }

                MessageBox.Show("Relatório exportado com sucesso!");
            }
        }
    }
}
