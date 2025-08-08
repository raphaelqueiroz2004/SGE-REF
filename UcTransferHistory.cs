using System;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace SGE
{
    public partial class UcTransferHistory : UserControl
    {
        public UcTransferHistory()
        {
            InitializeComponent();
            // Exemplo inicial para popular o DataGridView
            dgvHistorico.Rows.Add("ABC123", "P12345", "TI", "Recepção", "Mudança de setor", "2025-07-01 10:00", "joao");
            dgvHistorico.Rows.Add("DEF456", "P67890", "Almoxarifado", "TI", "Manutenção", "2025-07-10 15:30", "maria");
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string termo = txtBusca.Text.Trim();
            if (string.IsNullOrEmpty(termo))
            {
                MessageBox.Show("Digite o Patrimônio ou Service Tag para buscar.", "Aviso");
                return;
            }

            // Implementar busca real aqui
            MessageBox.Show("Busca para: " + termo);
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "CSV (*.csv)|*.csv",
                FileName = "HistoricoTransferencias.csv"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                var sb = new StringBuilder();

                foreach (DataGridViewColumn col in dgvHistorico.Columns)
                    sb.Append(col.HeaderText + ",");

                sb.Length--; // Remove última vírgula
                sb.AppendLine();

                foreach (DataGridViewRow row in dgvHistorico.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                            sb.Append((cell.Value?.ToString().Replace(",", " ") ?? "") + ",");
                        sb.Length--;
                        sb.AppendLine();
                    }
                }

                File.WriteAllText(sfd.FileName, sb.ToString());
                MessageBox.Show("Exportado com sucesso!");
            }
        }
    }
}
