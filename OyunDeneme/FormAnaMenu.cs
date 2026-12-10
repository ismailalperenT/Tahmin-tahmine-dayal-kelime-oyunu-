using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace OyunDeneme
{
    public partial class FormAnaMenu : Form
    {
        public FormAnaMenu()
        {
            InitializeComponent();
        }

        private void FormAnaMenu_Load(object sender, EventArgs e)
        {
            // TEMA UYGULA
            Tema.Uygula(this);

            // OTURUM KONTROLÜ
            if (Oturum.GirisYapildiMi)
            {
                // --- GİRİŞ YAPILMIŞSA ---
                btnGirisYap.Visible = false;
                lblKullaniciAdi.Text = "Merhaba, " + Oturum.AdSoyad;
                lblKullaniciAdi.Visible = true;
                btnCikisYap.Visible = true;

                // Admin Butonu Kontrolü
                if (btnAdminPaneli != null)
                {
                    btnAdminPaneli.Visible = Oturum.IsAdmin;
                }

                // Profil Resmi Yükle
                if (pbAvatar != null && Oturum.ProfilResmiData != null)
                {
                    using (MemoryStream ms = new MemoryStream(Oturum.ProfilResmiData))
                    {
                        pbAvatar.Image = Image.FromStream(ms);
                        pbAvatar.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
            }
            else
            {
                // --- GİRİŞ YAPILMAMIŞSA ---
                btnGirisYap.Visible = true;
                lblKullaniciAdi.Visible = false;
                btnCikisYap.Visible = false;
                if (pbAvatar != null) pbAvatar.Image = null;

                // Admin butonunu gizle
                if (btnAdminPaneli != null) btnAdminPaneli.Visible = false;
            }
        }

        // --- YARDIMCI METOT: GENEL OYUN AÇMA ---
        // Hangi formu gönderirsek onu açar (Kod tekrarını önlemek için)
        private void OyunuAc(Form oyunFormu)
        {
            if (Oturum.GirisYapildiMi)
            {
                oyunFormu.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Oyuna başlamak için önce giriş yapmalısınız!", "Uyarı");
                FormGiris giris = new FormGiris();
                giris.Show();
                this.Hide();
            }
        }

        // --- BUTONLAR ---

        // 1. KOLAY MOD BUTONU -> FormKolayOyun açar
        private void btnKolayMod_Click(object sender, EventArgs e)
        {
            // Yeni oluşturduğun kolay oyun formunu açıyoruz
            OyunuAc(new FormKolayOyun());
        }

        // 2. ZOR MOD BUTONU -> Normal FormOyun açar
        private void btnZorMod_Click(object sender, EventArgs e)
        {
            // Orijinal formu açıyoruz (Bunun kodlarını Zor Mod olacak şekilde ayarladığını varsayıyoruz)
            OyunuAc(new FormOyun());
        }

        // 3. VARSAYILAN BAŞLA BUTONU (Varsa)
        private void btnBasla_Click(object sender, EventArgs e)
        {
            // Varsayılan olarak Kolay Mod açılsın
            OyunuAc(new FormKolayOyun());
        }

        // --- DİĞER BUTONLAR ---
        private void btnGirisYap_Click(object sender, EventArgs e)
        {
            FormGiris giris = new FormGiris();
            giris.Show();
            this.Hide();
        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            Oturum.CikisYap();
            FormGiris giris = new FormGiris();
            giris.Show();
            this.Close();
        }

        private void lblKullaniciAdi_Click(object sender, EventArgs e) { ProfilGit(); }
        private void pbAvatar_Click(object sender, EventArgs e) { ProfilGit(); }

        private void ProfilGit()
        {
            if (Oturum.GirisYapildiMi)
            {
                FormProfil profil = new FormProfil();
                profil.Show();
                this.Hide();
            }
        }

        private void btnAdminPaneli_Click(object sender, EventArgs e)
        {
            FormAdminPaneli admin = new FormAdminPaneli();
            admin.Show();
            this.Hide();
        }

        // --- LİNKLER ---
        private void linkNasılOynanır_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormNasilOynanir nasil = new FormNasilOynanir();
            nasil.Show();
            this.Hide();
        }

        private void linkHakkimizda_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormHakkimizda hak = new FormHakkimizda();
            hak.Show();
            this.Hide();
        }

        private void lnkBilgi_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FormBilgi bilgi = new FormBilgi();
            bilgi.Show();
            this.Hide();
        }

        private void lblTahminEt_Click(object sender, EventArgs e) { }
    }
}
