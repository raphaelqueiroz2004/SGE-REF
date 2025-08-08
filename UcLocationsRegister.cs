using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SGE
{
    public partial class UcLocationsRegister : UserControl
    {
        public UcLocationsRegister()
        {
            InitializeComponent();

            Label lblTitle = new Label();
            lblTitle.Text = "Cadastro de Localizações";
            lblTitle.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(20, 20);

            Label lblLocation = new Label();
            lblLocation.Text = "Nome da Localização:";
            lblLocation.Location = new Point(20, 80);
            lblLocation.AutoSize = true;

            TextBox txtLocation = new TextBox();
            txtLocation.Location = new Point(180, 75);
            txtLocation.Size = new Size(250, 30);

            Button btnAdd = new Button();
            btnAdd.Text = "Adicionar";
            btnAdd.Location = new Point(450, 75);
            btnAdd.Size = new Size(100, 30);

            // Aqui você pode adicionar evento para adicionar à lista, salvar no banco, etc.

            // Adiciona os controles ao UserControl
            Controls.Add(lblTitle);
            Controls.Add(lblLocation);
            Controls.Add(txtLocation);
            Controls.Add(btnAdd);
        }
    }
}