namespace SGE
{
    partial class UcPrinters
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dgvPrinters;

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
            dgvPrinters = new System.Windows.Forms.DataGridView();

            panelSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(dgvPrinters)).BeginInit();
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
            // dgvPrinters
            // 
            dgvPrinters.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvPrinters.Location = new System.Drawing.Point(0, 40);
            dgvPrinters.Name = "dgvPrinters";
            dgvPrinters.Size = new System.Drawing.Size(700, 360);
            dgvPrinters.TabIndex = 2;
            // 
            // UcPrinters
            // 
            Controls.Add(dgvPrinters);
            Controls.Add(panelSearch);
            Name = "UcPrinters";
            Size = new System.Drawing.Size(700, 400);
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(dgvPrinters)).EndInit();
            ResumeLayout(false);
        }
    }
}
