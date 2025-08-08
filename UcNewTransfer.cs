using System;
using System.Windows.Forms;

namespace SGE
{
    public partial class UcNewTransfer : UserControl
    {
        public UcNewTransfer()
        {
            InitializeComponent();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            string termo = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(termo))
            {
                MessageBox.Show("Digite o Patrimônio ou Service Tag.");
                return;
            }

            // Simula busca (você irá conectar ao banco depois)
            dgvEquipamentos.Rows.Clear();
            dgvEquipamentos.Rows.Add("PT-123", "ST-9876", "TI - Almoxarifado", "DELL", "Latitude 5510");
        }

        private void dgvEquipamentos_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvEquipamentos.ClearSelection();
                dgvEquipamentos.Rows[e.RowIndex].Selected = true;
                contextMenuStrip1.Show(Cursor.Position);
            }
        }

        private void transferirToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvEquipamentos.SelectedRows.Count == 0)
                return;

            string motivo = txtMotivo.Text.Trim();

            if (string.IsNullOrEmpty(motivo))
            {
                MessageBox.Show("Informe o motivo da transferência.");
                return;
            }

            MessageBox.Show("Transferência iniciada com sucesso!");
        }
    }
}
