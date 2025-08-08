using System;
using System.Windows.Forms;

namespace SGE
{
    public partial class UcEquipmentRegister : UserControl
    {
        public UcEquipmentRegister()
        {
            InitializeComponent();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            string equipamento = cmbEquipamento.SelectedItem?.ToString() ?? "";
            string marca = txtMarca.Text.Trim();
            string modelo = txtModelo.Text.Trim();

            if (string.IsNullOrEmpty(equipamento) || string.IsNullOrEmpty(marca) || string.IsNullOrEmpty(modelo))
            {
                MessageBox.Show("Por favor, preencha todos os campos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Equipamento cadastrado:\n\nTipo: {equipamento}\nMarca: {marca}\nModelo: {modelo}", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Limpar campos
            cmbEquipamento.SelectedIndex = -1;
            txtMarca.Clear();
            txtModelo.Clear();
        }
    }
}
