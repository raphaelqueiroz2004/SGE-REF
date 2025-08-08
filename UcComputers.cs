using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace SGE
{
    public partial class UcComputers : UserControl
    {
        private DataTable tableComputers = new DataTable();
        private BindingSource bindingSource = new BindingSource();

        public UcComputers()
        {
            InitializeComponent();
            ConfigurarDataGrid();
            CarregarDados();
        }

        private void ConfigurarDataGrid()
        {
            dgvComputers.AllowUserToAddRows = false;
            dgvComputers.AllowUserToDeleteRows = false;
            dgvComputers.AutoGenerateColumns = false;
            dgvComputers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvComputers.MultiSelect = false;

            dgvComputers.Columns.Clear();

            dgvComputers.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Patrimônio Plural",
                DataPropertyName = "PatrimonioPlural",
                Width = 120,
                ReadOnly = false
            });
            dgvComputers.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Service Tag",
                DataPropertyName = "ServiceTag",
                Width = 120,
                ReadOnly = false
            });
            dgvComputers.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Localização",
                DataPropertyName = "Localizacao",
                Width = 150,
                ReadOnly = false
            });
            dgvComputers.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Modelo",
                DataPropertyName = "Modelo",
                Width = 150,
                ReadOnly = false
            });
            dgvComputers.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Marca",
                DataPropertyName = "Marca",
                Width = 120,
                ReadOnly = false
            });
            dgvComputers.Columns.Add(new DataGridViewCheckBoxColumn
            {
                HeaderText = "Ativo",
                DataPropertyName = "Ativo",
                Width = 50,
                ReadOnly = false
            });
            dgvComputers.Columns.Add(new DataGridViewCheckBoxColumn
            {
                HeaderText = "Alugado",
                DataPropertyName = "Alugado",
                Width = 70,
                ReadOnly = false
            });
            dgvComputers.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Observação",
                DataPropertyName = "Observacao",
                Width = 200,
                ReadOnly = false
            });

            dgvComputers.DataSource = bindingSource;

            // Context menu
            ContextMenuStrip menu = new ContextMenuStrip();
            menu.Items.Add("Novo", null, Novo_Click);
            menu.Items.Add("Excluir", null, Excluir_Click);
            dgvComputers.ContextMenuStrip = menu;
        }

        private void CarregarDados()
        {
            // Criando DataTable com colunas
            tableComputers = new DataTable();
            tableComputers.Columns.Add("PatrimonioPlural", typeof(string));
            tableComputers.Columns.Add("ServiceTag", typeof(string));
            tableComputers.Columns.Add("Localizacao", typeof(string));
            tableComputers.Columns.Add("Modelo", typeof(string));
            tableComputers.Columns.Add("Marca", typeof(string));
            tableComputers.Columns.Add("Ativo", typeof(bool));
            tableComputers.Columns.Add("Alugado", typeof(bool));
            tableComputers.Columns.Add("Observacao", typeof(string));

            // Exemplo de dados
            tableComputers.Rows.Add("PL12345", "ST123456", "Setor A", "Dell OptiPlex", "Dell", true, false, "Sem observações");
            tableComputers.Rows.Add("PL67890", "ST654321", "Setor B", "HP EliteDesk", "HP", true, true, "Alugado até 2025");

            bindingSource.DataSource = tableComputers;
        }

        private void Novo_Click(object sender, EventArgs e)
        {
            DataRow novaLinha = tableComputers.NewRow();
            novaLinha["PatrimonioPlural"] = "";
            novaLinha["ServiceTag"] = "";
            novaLinha["Localizacao"] = "";
            novaLinha["Modelo"] = "";
            novaLinha["Marca"] = "";
            novaLinha["Ativo"] = true;
            novaLinha["Alugado"] = false;
            novaLinha["Observacao"] = "";
            tableComputers.Rows.Add(novaLinha);
        }

        private void Excluir_Click(object sender, EventArgs e)
        {
            if (dgvComputers.SelectedRows.Count > 0)
            {
                var result = MessageBox.Show("Confirma a exclusão do equipamento selecionado?", "Excluir", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    foreach (DataGridViewRow row in dgvComputers.SelectedRows)
                    {
                        dgvComputers.Rows.Remove(row);
                    }
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string filtro = txtSearch.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(filtro))
            {
                bindingSource.DataSource = tableComputers;
            }
            else
            {
                var filteredRows = tableComputers.AsEnumerable()
                    .Where(r =>
                        (r.Field<string>("PatrimonioPlural") ?? "").ToLower().Contains(filtro) ||
                        (r.Field<string>("ServiceTag") ?? "").ToLower().Contains(filtro) ||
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
