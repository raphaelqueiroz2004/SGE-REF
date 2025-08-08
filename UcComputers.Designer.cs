namespace SGE
{
    partial class UcComputers
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvComputers;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelSearch = new System.Windows.Forms.Panel();
            txtSearch = new System.Windows.Forms.TextBox();
            btnSearch = new System.Windows.Forms.Button();
            dgvComputers = new System.Windows.Forms.DataGridView();
            panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(dgvComputers)).BeginInit();
            SuspendLayout();
            // 
            // panelSearch
            // 
            panelSearch.Controls.Add(txtSearch);
            panelSearch.Controls.Add(btnSearch);
            panelSearch.Dock = System.Windows.Forms.DockStyle.Top;
            panelSearch.Height = 40;
            panelSearch.Padding = new System.Windows.Forms.Padding(5);
            // 
            // txtSearch
            // 
            txtSearch.Location = new System.Drawing.Point(8, 8);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new System.Drawing.Size(400, 23);
            txtSearch.TabIndex = 0;
            // 
            // btnSearch
            // 
            btnSearch.Location = new System.Drawing.Point(420, 6);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new System.Drawing.Size(75, 26);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Pesquisar";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // dgvComputers
            // 
            dgvComputers.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvComputers.Location = new System.Drawing.Point(0, 40);
            dgvComputers.Name = "dgvComputers";
            dgvComputers.Size = new System.Drawing.Size(700, 360);
            dgvComputers.TabIndex = 2;
            // 
            // UcComputers
            // 
            Controls.Add(dgvComputers);
            Controls.Add(panelSearch);
            Name = "UcComputers";
            Size = new System.Drawing.Size(700, 400);
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(dgvComputers)).EndInit();
            ResumeLayout(false);
        }
    }
}
