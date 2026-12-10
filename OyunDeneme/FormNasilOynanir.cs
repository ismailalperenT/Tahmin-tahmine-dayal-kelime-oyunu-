using System;
using System.Windows.Forms;

namespace OyunDeneme
{
    public partial class FormNasilOynanir : Form
    {
        public FormNasilOynanir()
        {
            InitializeComponent();
        }

        // --- FORM YÜKLENİRKEN İSMİ YAZDIR ---
        private void FormNasilOynanir_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
            // Kullanıcı giriş yapmışsa adını yaz, yapmamışsa boş bırak veya gizle
            if (Oturum.GirisYapildiMi)
            {
                // lblKullaniciAdi isimli label'ın olduğundan emin ol
                lblKullaniciAdi.Text = Oturum.AdSoyad;
                lblKullaniciAdi.Visible = true;
            }
            else
            {
                lblKullaniciAdi.Visible = false;
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            FormAnaMenu menu = new FormAnaMenu();
            menu.Show();
            this.Close();
        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            Oturum.CikisYap();
            FormGiris giris = new FormGiris();
            giris.Show();
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
