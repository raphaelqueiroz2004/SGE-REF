using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace SGE
{
    public partial class UcMonitors : UserControl
    {
        private DataTable tableMonitors = new DataTable();
        private BindingSource bindingSource = new BindingSource();

        public UcMonitors()
        {
            InitializeComponent();
            ConfigurarDataGrid();
            CarregarDados();
        }

        private void ConfigurarDataGrid()
        {
            dgvMonitors.AllowUserToAddRows = false;
            dgvMonitors.AllowUserToDeleteRows = false;
            dgvMonitors.AutoGenerateColumns = false;
            dgvMonitors.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvMonitors.MultiSelect = false;

            dgvMonitors.Columns.Clear();

            dgvMonitors.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Patrimônio Plural",
                DataPropertyName = "PatrimonioPlural",
                Width = 120,
                ReadOnly = false
            });
            dgvMonitors.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Número de Série",
                DataPropertyName = "NumeroSerie",
                Width = 120,
                ReadOnly = false
            });
            dgvMonitors.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Localização",
                DataPropertyName = "Localizacao",
                Width = 150,
                ReadOnly = false
            });
            dgvMonitors.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Modelo",
                DataPropertyName = "Modelo",
                Width = 150,
                ReadOnly = false
            });
            dgvMonitors.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Marca",
                DataPropertyName = "Marca",
                Width = 120,
                ReadOnly = false
            });
            dgvMonitors.Columns.Add(new DataGridViewCheckBoxColumn
            {
                HeaderText = "Ativo",
                DataPropertyName = "Ativo",
                Width = 50,
                ReadOnly = false
            });
            dgvMonitors.Columns.Add(new DataGridViewCheckBoxColumn
            {
                HeaderText = "Alugado",
                DataPropertyName = "Alugado",
                Width = 70,
                ReadOnly = false
            });
            dgvMonitors.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Observação",
                DataPropertyName = "Observacao",
                Width = 200,
                ReadOnly = false
            });

            dgvMonitors.DataSource = bindingSource;

            // Context menu
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Novo", null, Novo_Click);
            menu.Items.Add("Excluir", null, Excluir_Click);
            dgvMonitors.ContextMenuStrip = menu;
        }

        private void CarregarDados()
        {
            tableMonitors = new DataTable();
            tableMonitors.Columns.Add("PatrimonioPlural", typeof(string));
            tableMonitors.Columns.Add("NumeroSerie", typeof(string));
            tableMonitors.Columns.Add("Localizacao", typeof(string));
            tableMonitors.Columns.Add("Modelo", typeof(string));
            tableMonitors.Columns.Add("Marca", typeof(string));
            tableMonitors.Columns.Add("Ativo", typeof(bool));
            tableMonitors.Columns.Add("Alugado", typeof(bool));
            tableMonitors.Columns.Add("Observacao", typeof(string));

            // Exemplo dados
            tableMonitors.Rows.Add("PLM123", "SN987654", "Setor A", "Monitor LG 24", "LG", true, false, "Sem observações");
            tableMonitors.Rows.Add("PLM456", "SN123456", "Setor C", "Monitor Samsung 27", "Samsung", true, true, "Alugado até 2024");

            bindingSource.DataSource = tableMonitors;
        }

        private void Novo_Click(object sender, EventArgs e)
        {
            DataRow novaLinha = tableMonitors.NewRow();
            novaLinha["PatrimonioPlural"] = "";
            novaLinha["NumeroSerie"] = "";
            novaLinha["Localizacao"] = "";
            novaLinha["Modelo"] = "";
            novaLinha["Marca"] = "";
            novaLinha["Ativo"] = true;
            novaLinha["Alugado"] = false;
            novaLinha["Observacao"] = "";
            tableMonitors.Rows.Add(novaLinha);
        }

        private void Excluir_Click(object sender, EventArgs e)
        {
            if (dgvMonitors.SelectedRows.Count > 0)
            {
                var result = MessageBox.Show("Confirma a exclusão do monitor selecionado?", "Excluir", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    foreach (DataGridViewRow row in dgvMonitors.SelectedRows)
                    {
                        dgvMonitors.Rows.Remove(row);
                    }
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string filtro = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(filtro))
            {
                bindingSource.DataSource = tableMonitors;
            }
            else
            {
                var filteredRows = tableMonitors.AsEnumerable()
                    .Where(r =>
                        (r.Field<string>("PatrimonioPlural") ?? "").ToLower().Contains(filtro) ||
                        (r.Field<string>("NumeroSerie") ?? "").ToLower().Contains(filtro) ||
                        (r.Field<string>("Localizacao") ?? "").ToLower().Contains(filtro) ||
                        (r.Field<string>("Modelo") ?? "").ToLower().Contains(filtro) ||
                        (r.Field<string>("Marca") ?? "").ToLower().Contains(filtro) ||
                        (r.Field<string>("Observacao") ?? "").ToLower().Contains(filtro)
                    );

                if (filteredRows.Any())
                {
                    bindingSource.DataSource = filteredRows.CopyToDataTable();
                }
                else
                {
                    bindingSource.DataSource = null;
                }
            }
        }

        private void dgvMonitors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
 