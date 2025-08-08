using System;
using System.Windows.Forms;

namespace SGE
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();

            // Quando clicar em um item do TreeView, executa o método abaixo
            treeMenu.AfterSelect += TreeMenu_AfterSelect;
        }

        /// <summary>
        /// Detecta o clique no TreeView e carrega o UserControl correspondente
        /// </summary>
        private void TreeMenu_AfterSelect(object sender, TreeViewEventArgs e)
        {
            switch (e.Node.Name)
            {
                case "Computers":
                    CarregarControle(new UcComputers());
                    break;

                case "Monitors":
                    CarregarControle(new UcMonitors());
                    break;

                case "Printers":
                    CarregarControle(new UcPrinters());
                    break;

                    
                case "Equipments":
                    CarregarControle(new UcEquipmentRegister());
                    break;

                case "Locations":
                    CarregarControle(new UcLocationsRegister());
                    break;

                case "CreateTransfer":
                    CarregarControle(new UcNewTransfer());
                    break;

                case "History":
                    CarregarControle(new UcTransferHistory());
                    break;

                case "Reports":
                    CarregarControle(new UcReports());
                    break;
            }
        }

        /// <summary>
        /// Limpa o painel e carrega um novo controle
        /// </summary>
        private void CarregarControle(UserControl controle)
        {
            panelConteudo.Controls.Clear();
            controle.Dock = DockStyle.Fill;
            panelConteudo.Controls.Add(controle);
        }
    }
}
