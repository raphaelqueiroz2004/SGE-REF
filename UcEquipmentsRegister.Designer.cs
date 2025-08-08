namespace SGE
{
    partial class UcEquipmentRegister
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblEquipamento;
        private System.Windows.Forms.ComboBox cmbEquipamento;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Label lblModelo;
        private System.Windows.Forms.TextBox txtModelo;
        private System.Windows.Forms.Button btnSalvar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblEquipamento = new System.Windows.Forms.Label();
            cmbEquipamento = new System.Windows.Forms.ComboBox();
            lblMarca = new System.Windows.Forms.Label();
            txtMarca = new System.Windows.Forms.TextBox();
            lblModelo = new System.Windows.Forms.Label();
            txtModelo = new System.Windows.Forms.TextBox();
            btnSalvar = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblEquipamento
            // 
            lblEquipamento.AutoSize = true;
            lblEquipamento.Font = new System.Drawing.Font("Segoe UI", 12F);
            lblEquipamento.Location = new System.Drawing.Point(30, 30);
            lblEquipamento.Name = "lblEquipamento";
            lblEquipamento.Size = new System.Drawing.Size(110, 21);
            lblEquipamento.Text = "Equipamento:";
            // 
            // cmbEquipamento
            // 
            cmbEquipamento.Font = new System.Drawing.Font("Segoe UI", 12F);
            cmbEquipamento.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbEquipamento.Items.AddRange(new object[] { "Computador", "Monitor", "Impressora" });
            cmbEquipamento.Location = new System.Drawing.Point(160, 26);
            cmbEquipamento.Name = "cmbEquipamento";
            cmbEquipamento.Size = new System.Drawing.Size(200, 29);
            // 
            // lblMarca
            // 
            lblMarca.AutoSize = true;
            lblMarca.Font = new System.Drawing.Font("Segoe UI", 12F);
            lblMarca.Location = new System.Drawing.Point(30, 80);
            lblMarca.Name = "lblMarca";
            lblMarca.Size = new System.Drawing.Size(56, 21);
            lblMarca.Text = "Marca:";
            // 
            // txtMarca
            // 
            txtMarca.Font = new System.Drawing.Font("Segoe UI", 12F);
            txtMarca.Location = new System.Drawing.Point(160, 76);
            txtMarca.Name = "txtMarca";
            txtMarca.Size = new System.Drawing.Size(200, 29);
            // 
            // lblModelo
            // 
            lblModelo.AutoSize = true;
            lblModelo.Font = new System.Drawing.Font("Segoe UI", 12F);
            lblModelo.Location = new System.Drawing.Point(30, 130);
            lblModelo.Name = "lblModelo";
            lblModelo.Size = new System.Drawing.Size(67, 21);
            lblModelo.Text = "Modelo:";
            // 
            // txtModelo
            // 
            txtModelo.Font = new System.Drawing.Font("Segoe UI", 12F);
            txtModelo.Location = new System.Drawing.Point(160, 126);
            txtModelo.Name = "txtModelo";
            txtModelo.Size = new System.Drawing.Size(200, 29);
            // 
            // btnSalvar
            // 
            btnSalvar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            btnSalvar.Location = new System.Drawing.Point(160, 180);
            btnSalvar.Name = "btnSalvar";
            btnSalvar.Size = new System.Drawing.Size(100, 35);
            btnSalvar.Text = "Salvar";
            btnSalvar.UseVisualStyleBackColor = true;
            btnSalvar.Click += btnSalvar_Click;
            // 
            // UcEquipmentRegister
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            Controls.Add(lblEquipamento);
            Controls.Add(cmbEquipamento);
            Controls.Add(lblMarca);
            Controls.Add(txtMarca);
            Controls.Add(lblModelo);
            Controls.Add(txtModelo);
            Controls.Add(btnSalvar);
            Name = "UcEquipmentRegister";
            Size = new System.Drawing.Size(450, 250);
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
