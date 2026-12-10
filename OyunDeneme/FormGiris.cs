using System;
using System.Windows.Forms;

namespace OyunDeneme
{


    public partial class FormGiris : Form
    {
        public FormGiris()
        {
            InitializeComponent();
        }

        // --- GİRİŞ YAP BUTONU ---
        private void btnGirisYap_Click(object sender, EventArgs e)
        {
           
          
            string sifre = ""; 
           
            
         
            Control[] matches = this.Controls.Find("txtSifre", true);
            if (matches.Length > 0) sifre = matches[0].Text;
            
            // KONTROLLER
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) || string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show("Lütfen Ad Soyad ve Şifre giriniz!", "Uyarı");
                return;
            }

            VeriTabani db = new VeriTabani();
            
            bool girisBasarili = db.KullaniciGiris(txtAdSoyad.Text, sifre);

            if (girisBasarili)
            {
                // Oturum Bilgilerini Kaydet
              
                Oturum.AdSoyad = txtAdSoyad.Text; 
                
                MessageBox.Show("Giriş Başarılı! Hoşgeldiniz " + Oturum.AdSoyad);
                
                // Ana Menüye Dön
                FormAnaMenu anaMenu = new FormAnaMenu(); 
                anaMenu.Show();
                this.Hide(); 
            }
            else
            {
                MessageBox.Show("Kullanıcı adı veya şifre hatalı!", "Hata");
            }
        }

        // --- GERİ BUTONU (<--) ---
        private void btnGeri_Click(object sender, EventArgs e)
        {
            // Ana Menüye Geri Dönüş (Giriş yapmadan)
            FormAnaMenu anaMenu = new FormAnaMenu();
            anaMenu.Show();
            this.Hide();
        }

        // --- KAYIT OL LİNKİ ---
        private void lnkKayitOl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormKayit kayit = new FormKayit();
            kayit.Show();
            this.Hide();
        }

        // --- ŞİFREMİ UNUTTUM LİNKİ ---
        private void lblSifreUnuttum_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormSifreUnuttum frm = new FormSifreUnuttum();
            frm.ShowDialog(); // Bu komut formu açar ve kapatılana kadar arkadakine dokundurtmaz.
        }

        private void FormGiris_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
        }
    }
}