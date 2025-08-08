using System;
using System.Drawing;
using System.Drawing.Text;
using System.Reflection;
using System.Windows.Forms;

namespace SGE
{
    public partial class SplashForm : Form
    {
        private PrivateFontCollection privateFonts = new PrivateFontCollection();

        public SplashForm()
        {
            InitializeComponent();
            LoadCustomFont();
        }

        private void LoadCustomFont()
        {
            var fontStream = Assembly.GetExecutingAssembly()
                .GetManifestResourceStream("SGE.Fonts.Montserrat-Bold.ttf"); // Ajuste namespace/pasta/nome conforme seu projeto

            if (fontStream != null)
            {
                byte[] fontData = new byte[fontStream.Length];
                fontStream.Read(fontData, 0, (int)fontStream.Length);
                fontStream.Close();


                {


                    if (privateFonts.Families.Length > 0)
                    {
                        Title.Font = new Font(privateFonts.Families[0], 36F, FontStyle.Bold);
                    }

                    else
                    {
                        MessageBox.Show("Não foi possível carregar a fonte customizada.");
                    }
                }
            }
        }
        private void btnIniciar_Click(object sender, EventArgs e)
        {
            Menu menu = new Menu();
            menu.Show();
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            // Você pode adicionar ação aqui, se quiser
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Você pode adicionar ação aqui, se quiser
        }

        private void SplashForm_Load(object sender, EventArgs e)
        {
            // Centraliza o título horizontalmente
            Title.Left = (this.ClientSize.Width - Title.Width) / 2;

            // Centraliza o botão horizontalmente
            btnIniciar.Left = (this.ClientSize.Width - btnIniciar.Width) / 2;
        }
    }
}
