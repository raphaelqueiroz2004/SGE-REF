namespace SGE
{
    partial class UcMonitors
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvMonitors;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelSearch = new Panel();
            txtSearch = new TextBox();
            btnSearch = new Button();
            dgvMonitors = new DataGridView();
            panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMonitors).BeginInit();
            SuspendLayout();
            // 
            // panelSearch
            // 
            panelSearch.Controls.Add(txtSearch);
            panelSearch.Controls.Add(btnSearch);
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Location = new Point(0, 0);
            panelSearch.Name = "panelSearch";
            panelSearch.Padding = new Padding(5);
            panelSearch.Size = new Size(700, 40);
            panelSearch.TabIndex = 3;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(8, 8);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(400, 23);
            txtSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(420, 6);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(75, 26);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Pesquisar";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvMonitors
            // 
            dgvMonitors.Dock = DockStyle.Fill;
            dgvMonitors.Location = new Point(0, 40);
            dgvMonitors.Name = "dgvMonitors";
            dgvMonitors.Size = new Size(700, 360);
            dgvMonitors.TabIndex = 2;
            dgvMonitors.CellContentClick += dgvMonitors_CellContentClick;
            // 
            // UcMonitors
            // 
            Controls.Add(dgvMonitors);
            Controls.Add(panelSearch);
            Name = "UcMonitors";
            Size = new Size(700, 400);
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMonitors).EndInit();
            ResumeLayout(false);
        }
    }
}
