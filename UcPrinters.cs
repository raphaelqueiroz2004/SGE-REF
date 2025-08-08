using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace SGE
{
    public partial class UcPrinters : UserControl
    {
        private DataTable tablePrinters = new DataTable();
        private BindingSource bindingSource = new BindingSource();

        public UcPrinters()
        {
            InitializeComponent();
            ConfigurarDataGrid();
            CarregarDados();
        }

        private void ConfigurarDataGrid()
        {
            dgvPrinters.AllowUserToAddRows = false;
            dgvPrinters.AllowUserToDeleteRows = false;
            dgvPrinters.AutoGenerateColumns = false;
            dgvPrinters.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPrinters.MultiSelect = false;

            dgvPrinters.Columns.Clear();

            dgvPrinters.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Patrimônio Plural",
                DataPropertyName = "PatrimonioPlural",
                Width = 120,
                ReadOnly = false
            });
            dgvPrinters.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Número de Série",
                DataPropertyName = "NumeroSerie",
                Width = 120,
                ReadOnly = false
            });
            dgvPrinters.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Localização",
                DataPropertyName = "Localizacao",
                Width = 150,
                ReadOnly = false
            });
            dgvPrinters.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Modelo",
                DataPropertyName = "Modelo",
                Width = 150,
                ReadOnly = false
            });
            dgvPrinters.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Marca",
                DataPropertyName = "Marca",
                Width = 120,
                ReadOnly = false
            });
            dgvPrinters.Columns.Add(new DataGridViewCheckBoxColumn
            {
                HeaderText = "Ativo",
                DataPropertyName = "Ativo",
                Width = 50,
                ReadOnly = false
            });
            dgvPrinters.Columns.Add(new DataGridViewCheckBoxColumn
            {
                HeaderText = "Alugado",
                DataPropertyName = "Alugado",
                Width = 70,
                ReadOnly = false
            });
            dgvPrinters.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Observação",
                DataPropertyName = "Observacao",
                Width = 200,
                ReadOnly = false
            });

            dgvPrinters.DataSource = bindingSource;

            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Novo", null, Novo_Click);
            menu.Items.Add("Excluir", null, Excluir_Click);
            dgvPrinters.ContextMenuStrip = menu;
        }

        private void CarregarDados()
        {
            tablePrinters = new DataTable();
            tablePrinters.Columns.Add("PatrimonioPlural", typeof(string));
            tablePrinters.Columns.Add("NumeroSerie", typeof(string));
            tablePrinters.Columns.Add("Localizacao", typeof(string));
            tablePrinters.Columns.Add("Modelo", typeof(string));
            tablePrinters.Columns.Add("Marca", typeof(string));
            tablePrinters.Columns.Add("Ativo", typeof(bool));
            tablePrinters.Columns.Add("Alugado", typeof(bool));
            tablePrinters.Columns.Add("Observacao", typeof(string));

            // Exemplos
            tablePrinters.Rows.Add("PLP100", "SN112233", "Setor B", "HP LaserJet Pro", "HP", true, false, "Funcionando perfeitamente");
            tablePrinters.Rows.Add("PLP101", "SN445566", "Setor D", "Canon Pixma", "Canon", true, true, "Alugada até 2025");

            bindingSource.DataSource = tablePrinters;
        }

        private void Novo_Click(object sender, EventArgs e)
        {
            DataRow novaLinha = tablePrinters.NewRow();
            novaLinha["PatrimonioPlural"] = "";
            novaLinha["NumeroSerie"] = "";
            novaLinha["Localizacao"] = "";
            novaLinha["Modelo"] = "";
            novaLinha["Marca"] = "";
            novaLinha["Ativo"] = true;
            novaLinha["Alugado"] = false;
            novaLinha["Observacao"] = "";
            tablePrinters.Rows.Add(novaLinha);
        }

        private void Excluir_Click(object sender, EventArgs e)
        {
            if (dgvPrinters.SelectedRows.Count > 0)
            {
                var result = MessageBox.Show("Confirma a exclusão da impressora selecionada?", "Excluir", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    foreach (DataGridViewRow row in dgvPrinters.SelectedRows)
                    {
                        dgvPrinters.Rows.Remove(row);
                    }
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string filtro = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(filtro))
            {
                bindingSource.DataSource = tablePrinters;
            }
            else
            {
                var filteredRows = tablePrinters.AsEnumerable()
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
    }
}
