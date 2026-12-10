using System;
using System.Windows.Forms;

namespace OyunDeneme
{
    public partial class FormHakkimizda : Form
    {
        public FormHakkimizda()
        {
            InitializeComponent();
        }

        // Geri Butonu Kodu (Tek ve düzgün hali)
        private void btnGeri_Click(object sender, EventArgs e)
        {
            FormAnaMenu menu = new FormAnaMenu();
            menu.Show();
            this.Close();
        }

        private void FormHakkimizda_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
        }

        private void txtBizKimizMetin_TextChanged(object sender, EventArgs e)
        {

        }
    }
}