using System;
using System.Windows.Forms;

namespace OyunDeneme
{
    public partial class FormSifreUnuttum : Form
    {
        public FormSifreUnuttum()
        {
            InitializeComponent();
        }

        private void FormSifreUnuttum_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
        }

        private void btnSifreDegistir_Click(object sender, EventArgs e)
        {
            // 1. Boş Alan Kontrolü
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtCevap.Text) ||
                string.IsNullOrWhiteSpace(txtYeniSifre.Text))
            {
                MessageBox.Show("Lütfen tüm alanları doldurun!", "Uyarı");
                return;
            }

            // 2. YENİ EKLENEN KISIM: Şifre Uzunluk Kontrolü
            if (txtYeniSifre.Text.Length < 4)
            {
                MessageBox.Show("Yeni şifreniz en az 4 karakter olmalıdır!", "Güvenlik Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Veritabanı İşlemi
            VeriTabani db = new VeriTabani();

            bool sonuc = db.SifreYenile(
                txtAdSoyad.Text.Trim(),
                txtCevap.Text.Trim(),
                txtYeniSifre.Text.Trim()
            );

            if (sonuc)
            {
                MessageBox.Show("Şifreniz BAŞARIYLA değiştirildi!\nYeni şifrenizle giriş yapabilirsiniz.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close(); // Formu kapat
            }
            else
            {
                MessageBox.Show("HATA: Girdiğiniz 'Ad Soyad' veya 'Güvenlik Cevabı' yanlış.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Geri butonu varsa
        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}