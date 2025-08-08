namespace SGE
{
    partial class UcNewTransfer
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtBuscar;
        private Button btnBuscar;
        private DataGridView dgvEquipamentos;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem transferirToolStripMenuItem;
        private Label lblMotivo;
        private TextBox txtMotivo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            txtBuscar = new TextBox();
            btnBuscar = new Button();
            dgvEquipamentos = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            transferirToolStripMenuItem = new ToolStripMenuItem();
            lblMotivo = new Label();
            txtMotivo = new TextBox();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn4 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn5 = new DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)dgvEquipamentos).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(20, 20);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Digite Patrimônio ou Service Tag";
            txtBuscar.Size = new Size(300, 23);
            txtBuscar.TabIndex = 1;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(330, 20);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(100, 23);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.Click += btnBuscar_Click;
            // 
            // dgvEquipamentos
            // 
            dgvEquipamentos.Columns.AddRange(new DataGridViewColumn[] { dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, dataGridViewTextBoxColumn3, dataGridViewTextBoxColumn4, dataGridViewTextBoxColumn5 });
            dgvEquipamentos.ContextMenuStrip = contextMenuStrip1;
            dgvEquipamentos.Location = new Point(20, 60);
            dgvEquipamentos.MultiSelect = false;
            dgvEquipamentos.Name = "dgvEquipamentos";
            dgvEquipamentos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvEquipamentos.Size = new Size(740, 200);
            dgvEquipamentos.TabIndex = 3;
            dgvEquipamentos.CellMouseDown += dgvEquipamentos_CellMouseDown;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { transferirToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(221, 26);
            // 
            // transferirToolStripMenuItem
            // 
            transferirToolStripMenuItem.Name = "transferirToolStripMenuItem";
            transferirToolStripMenuItem.Size = new Size(220, 22);
            transferirToolStripMenuItem.Text = "Transferir este equipamento";
            transferirToolStripMenuItem.Click += transferirToolStripMenuItem_Click;
            // 
            // lblMotivo
            // 
            lblMotivo.Location = new Point(20, 280);
            lblMotivo.Name = "lblMotivo";
            lblMotivo.Size = new Size(150, 23);
            lblMotivo.TabIndex = 4;
            lblMotivo.Text = "Motivo da transferência:";
            // 
            // txtMotivo
            // 
            txtMotivo.Location = new Point(20, 305);
            txtMotivo.Name = "txtMotivo";
            txtMotivo.Size = new Size(500, 23);
            txtMotivo.TabIndex = 5;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Patrimônio";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Service Tag";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Localização Atual";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            dataGridViewTextBoxColumn4.HeaderText = "Marca";
            dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            dataGridViewTextBoxColumn5.HeaderText = "Modelo";
            dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // UcNewTransfer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtBuscar);
            Controls.Add(btnBuscar);
            Controls.Add(dgvEquipamentos);
            Controls.Add(lblMotivo);
            Controls.Add(txtMotivo);
            Name = "UcNewTransfer";
            Size = new Size(800, 370);
            ((System.ComponentModel.ISupportInitialize)dgvEquipamentos).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
    }
}
