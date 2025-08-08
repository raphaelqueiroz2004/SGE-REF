namespace SGE
{
    partial class UcReports
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox cbModelo;
        private ComboBox cbLocalizacao;
        private ComboBox cbAtivo;
        private ComboBox cbAlugado;
        private Button btnBuscar;
        private Button btnExportar;
        private DataGridView dgvResultado;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            cbModelo = new ComboBox();
            cbLocalizacao = new ComboBox();
            cbAtivo = new ComboBox();
            cbAlugado = new ComboBox();
            btnBuscar = new Button();
            btnExportar = new Button();
            dgvResultado = new DataGridView();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn6 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn7 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvResultado).BeginInit();
            SuspendLayout();
            // 
            // cbModelo
            // 
            cbModelo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbModelo.Items.AddRange(new object[] { "Todos", "Latitude 5510", "ThinkPad E14", "OptiPlex 3080" });
            cbModelo.Location = new Point(20, 20);
            cbModelo.Name = "cbModelo";
            cbModelo.Size = new Size(150, 23);
            cbModelo.TabIndex = 0;
            // 
            // cbLocalizacao
            // 
            cbLocalizacao.DropDownStyle = ComboBoxStyle.DropDownList;
            cbLocalizacao.Items.AddRange(new object[] { "Todos", "TI", "Produção", "RH", "Financeiro" });
            cbLocalizacao.Location = new Point(180, 20);
            cbLocalizacao.Name = "cbLocalizacao";
            cbLocalizacao.Size = new Size(150, 23);
            cbLocalizacao.TabIndex = 1;
            // 
            // cbAtivo
            // 
            cbAtivo.DropDownStyle = ComboBoxStyle.DropDownList;
            cbAtivo.Items.AddRange(new object[] { "Todos", "Ativo", "Inativo" });
            cbAtivo.Location = new Point(340, 20);
            cbAtivo.Name = "cbAtivo";
            cbAtivo.Size = new Size(100, 23);
            cbAtivo.TabIndex = 2;
            // 
            // cbAlugado
            // 
            cbAlugado.DropDownStyle = ComboBoxStyle.DropDownList;
            cbAlugado.Items.AddRange(new object[] { "Todos", "Sim", "Não" });
            cbAlugado.Location = new Point(450, 20);
            cbAlugado.Name = "cbAlugado";
            cbAlugado.Size = new Size(100, 23);
            cbAlugado.TabIndex = 3;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(564, 20);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(80, 23);
            btnBuscar.TabIndex = 4;
            btnBuscar.Text = "Buscar";
            btnBuscar.Click += btnBuscar_Click;
            // 
            // btnExportar
            // 
            btnExportar.Location = new Point(650, 20);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new Size(110, 23);
            btnExportar.TabIndex = 5;
            btnExportar.Text = "Exportar Excel";
            btnExportar.Click += btnExportar_Click;
            // 
            // dgvResultado
            // 
            dgvResultado.AllowUserToAddRows = false;
            dgvResultado.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5, dataGridViewTextBoxColumn6, dataGridViewTextBoxColumn7 });
            dgvResultado.Location = new Point(20, 60);
            dgvResultado.Name = "dgvResultado";
            dgvResultado.ReadOnly = true;
            dgvResultado.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvResultado.Size = new Size(740, 300);
            dgvResultado.TabIndex = 6;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Patrimônio";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Service Tag";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Localização";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Modelo";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Marca";
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            dataGridViewTextBoxColumn5.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn6
            // 
            dataGridViewTextBoxColumn6.HeaderText = "Ativo";
            dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            dataGridViewTextBoxColumn6.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn7
            // 
            dataGridViewTextBoxColumn7.HeaderText = "Alugado";
            dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            dataGridViewTextBoxColumn7.ReadOnly = true;
            // 
            // UcReports
            // 
            Controls.Add(cbModelo);
            Controls.Add(cbLocalizacao);
            Controls.Add(cbAtivo);
            Controls.Add(cbAlugado);
            Controls.Add(btnBuscar);
            Controls.Add(btnExportar);
            Controls.Add(dgvResultado);
            Name = "UcReports";
            Size = new Size(800, 400);
            ((System.ComponentModel.ISupportInitialize)dgvResultado).EndInit();
            ResumeLayout(false);
        }
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
    }
}
