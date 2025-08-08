namespace SGE
{
    partial class Menu
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            TreeNode nodeComputers = new TreeNode("Computadores") { Name = "Computers" };
            TreeNode nodeMonitors = new TreeNode("Monitores") { Name = "Monitors" };
            TreeNode nodePrinters = new TreeNode("Impressoras") { Name = "Printers" };
            TreeNode nodeEquipList = new TreeNode("Equipamentos", new TreeNode[] { nodeComputers, nodeMonitors, nodePrinters }) { Name = "EquipmentList" };

            TreeNode nodeRegisterEquip = new TreeNode("Equipamentos") { Name = "Equipments" };
            TreeNode nodeRegisterLoc = new TreeNode("Localizações") { Name = "Locations" };
            TreeNode nodeRegister = new TreeNode("Cadastros", new TreeNode[] { nodeRegisterEquip, nodeRegisterLoc }) { Name = "Register" };

            TreeNode nodeNewTransfer = new TreeNode("Incluir Transferência") { Name = "CreateTransfer" };
            TreeNode nodeHistory = new TreeNode("Histórico") { Name = "History" };
            TreeNode nodeTransfers = new TreeNode("Transferências", new TreeNode[] { nodeNewTransfer, nodeHistory }) { Name = "Transfers" };

            TreeNode nodeReports = new TreeNode("Relatórios") { Name = "Reports" };

            this.panelMenu = new System.Windows.Forms.Panel();
            this.treeMenu = new System.Windows.Forms.TreeView();
            this.panelConteudo = new System.Windows.Forms.Panel();

            this.panelMenu.SuspendLayout();
            this.SuspendLayout();

            // panelMenu
            this.panelMenu.Controls.Add(this.treeMenu);
            this.panelMenu.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelMenu.Location = new System.Drawing.Point(0, 0);
            this.panelMenu.Name = "panelMenu";
            this.panelMenu.Size = new System.Drawing.Size(200, 795);
            this.panelMenu.TabIndex = 0;

            // treeMenu
            this.treeMenu.BackColor = System.Drawing.Color.LightSteelBlue;
            this.treeMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.treeMenu.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.treeMenu.HideSelection = false;
            this.treeMenu.Location = new System.Drawing.Point(0, 0);
            this.treeMenu.Name = "treeMenu";
            this.treeMenu.Nodes.AddRange(new TreeNode[] {
                nodeEquipList,
                nodeRegister,
                nodeTransfers,
                nodeReports
            });
            this.treeMenu.Size = new System.Drawing.Size(200, 795);
            this.treeMenu.TabIndex = 0;
            this.treeMenu.ExpandAll();

            // panelConteudo
            this.panelConteudo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelConteudo.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelConteudo.Location = new System.Drawing.Point(200, 0);
            this.panelConteudo.Name = "panelConteudo";
            this.panelConteudo.Size = new System.Drawing.Size(1082, 795);
            this.panelConteudo.TabIndex = 1;

            // Menu
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1282, 795);
            this.Controls.Add(this.panelConteudo);
            this.Controls.Add(this.panelMenu);
            this.Name = "Menu";
            this.Text = "Sistema de Gestão de Equipamentos";
            this.panelMenu.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.TreeView treeMenu;
        private System.Windows.Forms.Panel panelConteudo;
    }
}
