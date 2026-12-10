using System;
using System.Windows.Forms;
using System.Text.RegularExpressions;

namespace OyunDeneme
{
    public partial class FormKayit : Form
    {
        public FormKayit()
        {
            InitializeComponent();
        }

        private bool EmailGecerliMi(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }

        private void FormKayit_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);

            // Eğer Tasarım kısmından eklediysen burayı silebilirsin.
            // Ama garanti olsun diye kodla kontrol edip ekliyoruz.
            if (cmbGuvenlikSorusu.Items.Count == 0)
            {
                // En başa "Başlık" gibi görünecek elemanı ekliyoruz
                cmbGuvenlikSorusu.Items.Add("Güvenlik Sorusu Seçin..."); // İndex 0
                cmbGuvenlikSorusu.Items.Add("İlk evcil hayvanınızın adı?");
                cmbGuvenlikSorusu.Items.Add("İlkokul öğretmeninizin adı?");
                cmbGuvenlikSorusu.Items.Add("En sevdiğiniz renk?");
                cmbGuvenlikSorusu.Items.Add("En sevdiğiniz yemek?");
                cmbGuvenlikSorusu.Items.Add("Doğduğunuz şehir?");
            }

            // Varsayılan olarak ilk sıradaki "Güvenlik Sorusu Seçin..." seçili gelsin
            cmbGuvenlikSorusu.SelectedIndex = 0;
        }

        private void btnKayitOl_Click(object sender, EventArgs e)
        {
            // A) Boş Alan Kontrolü
            // Index 0 ("Güvenlik Sorusu Seçin...") seçiliyse hata ver!
            if (string.IsNullOrWhiteSpace(txtAdSoyad.Text) ||
                string.IsNullOrWhiteSpace(txtMailKayit.Text) ||
                string.IsNullOrWhiteSpace(txtSifreKayit.Text) ||
                string.IsNullOrWhiteSpace(txtSifreDogrula.Text) ||
                cmbGuvenlikSorusu.SelectedIndex < 1 || // DİKKAT: 0. index başlık olduğu için kabul etmiyoruz
                string.IsNullOrWhiteSpace(txtGuvenlikCevabi.Text))
            {
                MessageBox.Show("Lütfen güvenlik sorusu dahil tüm alanları doldurunuz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtAdSoyad.Text.Length < 3)
            {
                MessageBox.Show("Kullanıcı adı en az 3 karakter olmalıdır!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (EmailGecerliMi(txtMailKayit.Text) == false)
            {
                MessageBox.Show("Lütfen geçerli bir E-Posta adresi giriniz!", "Hatalı E-Posta", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtSifreKayit.Text.Length < 4)
            {
                MessageBox.Show("Şifreniz en az 4 karakter olmalıdır.", "Güvenlik", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtSifreKayit.Text != txtSifreDogrula.Text)
            {
                MessageBox.Show("Şifreler birbiriyle uyuşmuyor!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            VeriTabani db = new VeriTabani();
            bool sonuc = db.KullaniciKayit(
                txtAdSoyad.Text.Trim(),
                txtMailKayit.Text.Trim(),
                txtSifreKayit.Text,
                cmbGuvenlikSorusu.Text,
                txtGuvenlikCevabi.Text.Trim()
            );

            if (sonuc)
            {
                MessageBox.Show("Kayıt Başarılı! Otomatik giriş yapılıyor...", "Başarılı");
                db.KullaniciGiris(txtAdSoyad.Text, txtSifreKayit.Text);

                FormAnaMenu anaMenu = new FormAnaMenu();
                anaMenu.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Kayıt başarısız. Kullanıcı adı veya E-Posta zaten kayıtlı olabilir.", "Hata");
            }
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            FormGiris giris = new FormGiris();
            giris.Show();
            this.Close();
        }

        // Boş Metodlar
        private void lblTahminEt_Click(object sender, EventArgs e) { }
        private void txtAdSoyad_TextChanged(object sender, EventArgs e) { }
        private void txtMailKayit_TextChanged(object sender, EventArgs e) { }
        private void txtSifreKayit_TextChanged(object sender, EventArgs e) { }
        private void txtSifreDogrula_TextChanged(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void cmbGuvenlikSorusu_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txtGuvenlikCevabi_TextChanged(object sender, EventArgs e) { }
    }
}