namespace SGE
{
    partial class UcTransferHistory
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.TextBox txtBusca;
        private System.Windows.Forms.Button btnBuscar;
        private System.Windows.Forms.DataGridView dgvHistorico;
        private System.Windows.Forms.Button btnExportar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitulo = new System.Windows.Forms.Label();
            txtBusca = new System.Windows.Forms.TextBox();
            btnBuscar = new System.Windows.Forms.Button();
            dgvHistorico = new System.Windows.Forms.DataGridView();
            btnExportar = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(dgvHistorico)).BeginInit();

            // lblTitulo
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            lblTitulo.Location = new System.Drawing.Point(20, 20);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new System.Drawing.Size(300, 32);
            lblTitulo.Text = "Histórico de Movimentações";

            // txtBusca
            txtBusca.Location = new System.Drawing.Point(30, 80);
            txtBusca.Name = "txtBusca";
            txtBusca.Size = new System.Drawing.Size(250, 23);
            txtBusca.PlaceholderText = "Service Tag ou Patrimônio Plural";

            // btnBuscar
            btnBuscar.Location = new System.Drawing.Point(300, 78);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new System.Drawing.Size(80, 28);
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;

            // dgvHistorico
            dgvHistorico.Location = new System.Drawing.Point(30, 120);
            dgvHistorico.Name = "dgvHistorico";
            dgvHistorico.Size = new System.Drawing.Size(900, 350);
            dgvHistorico.ReadOnly = true;
            dgvHistorico.AllowUserToAddRows = false;
            dgvHistorico.AllowUserToDeleteRows = false;
            dgvHistorico.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistorico.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvHistorico.Columns.Add("ServiceTag", "Service Tag");
            dgvHistorico.Columns.Add("Patrimonio", "Patrimônio Plural");
            dgvHistorico.Columns.Add("Origem", "Localização Origem");
            dgvHistorico.Columns.Add("Destino", "Localização Destino");
            dgvHistorico.Columns.Add("Motivo", "Motivo");
            dgvHistorico.Columns.Add("DataHora", "Data e Hora");
            dgvHistorico.Columns.Add("Usuario", "Usuário");

            // btnExportar
            btnExportar.Location = new System.Drawing.Point(30, 490);
            btnExportar.Name = "btnExportar";
            btnExportar.Size = new System.Drawing.Size(150, 35);
            btnExportar.Text = "Exportar para Excel";
            btnExportar.UseVisualStyleBackColor = true;
            btnExportar.Click += btnExportar_Click;

            // UserControl settings
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(lblTitulo);
            Controls.Add(txtBusca);
            Controls.Add(btnBuscar);
            Controls.Add(dgvHistorico);
            Controls.Add(btnExportar);
            Name = "UcTransferHistory";
            Size = new System.Drawing.Size(980, 550);

            ((System.ComponentModel.ISupportInitialize)(dgvHistorico)).EndInit();
        }
    }
}
