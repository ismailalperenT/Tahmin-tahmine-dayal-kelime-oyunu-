using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Text;

namespace OyunDeneme
{
    public partial class FormProfil : Form
    {
        public FormProfil()
        {
            InitializeComponent();
        }

        // --- FORM YÜKLENİRKEN ---
        private void FormProfil_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);

            // Kullanıcı Adını Yaz
            if (lblKullaniciAdi != null) lblKullaniciAdi.Text = Oturum.AdSoyad;

            VeriTabani db = new VeriTabani();

            // 1. İSTATİSTİKLERİ LABEL OLARAK YAZDIR (Görsel bilgi)
            int[] istatistikler = db.IstatistikleriGetir(Oturum.KullaniciID);
            int toplamOyun = istatistikler[0] + istatistikler[2];

            if (lblGecmisOyunlar != null)
            {
                lblGecmisOyunlar.Text = $"Geçmiş Oyunlar: {toplamOyun}\n(Kolay: {istatistikler[0]} | Zor: {istatistikler[2]})";
            }

            if (lblOrtTahmin != null)
            {
                lblOrtTahmin.Text = $"Ortalama Tahmin:\nKolay: {istatistikler[1]} | Zor: {istatistikler[3]}";
            }

            // 2. PROFİL RESMİNİ GETİR
            byte[] resimData = db.ProfilResmiGetir(Oturum.KullaniciID);
            if (resimData != null && pbAvatar != null)
            {
                using (MemoryStream ms = new MemoryStream(resimData))
                {
                    pbAvatar.Image = Image.FromStream(ms);
                    pbAvatar.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }

            // 3. TABLOYU DOLDUR (ÖZET RAPOR ŞEKLİNDE)
            RaporlariListele();
        }

        // --- TABLOYU DOLDURMA (GÜNCELLENDİ) ---
        private void RaporlariListele()
        {
            VeriTabani db = new VeriTabani();
            if (dgvRapor != null)
            {
                // BURASI DEĞİŞTİ: Artık tek satırlık özet rapor geliyor (Admin gibi)
                dgvRapor.DataSource = db.KullaniciRaporuGetir(Oturum.KullaniciID);

                // Görünüm Ayarları
                dgvRapor.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvRapor.RowHeadersVisible = false;
                dgvRapor.AllowUserToAddRows = false;
                dgvRapor.ReadOnly = true;
            }
        }

        // --- RESİM YÜKLEME ---
        private void pbAvatar_Click(object sender, EventArgs e)
        {
            OpenFileDialog dosyaSec = new OpenFileDialog();
            dosyaSec.Filter = "Resim Dosyaları|*.jpg;*.jpeg;*.png;";

            if (dosyaSec.ShowDialog() == DialogResult.OK)
            {
                string dosyaYolu = dosyaSec.FileName;
                byte[] resimByte = File.ReadAllBytes(dosyaYolu);

                VeriTabani db = new VeriTabani();
                bool sonuc = db.ProfilResmiGuncelle(Oturum.KullaniciID, resimByte);

                if (sonuc)
                {
                    pbAvatar.Image = Image.FromFile(dosyaYolu);
                    pbAvatar.SizeMode = PictureBoxSizeMode.Zoom;
                    Oturum.ProfilResmiData = resimByte;
                    MessageBox.Show("Profil resmi güncellendi!");
                }
            }
        }

        // --- DIŞA AKTAR (EXCEL) BUTONU (btnRaporla) ---
        private void btnRaporla_Click(object sender, EventArgs e)
        {
            if (dgvRapor == null || dgvRapor.Rows.Count == 0)
            {
                MessageBox.Show("İndirilecek veri yok!", "Uyarı");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Dosyası|*.csv";
            sfd.FileName = "Oyun_Ozetim_" + DateTime.Now.ToShortDateString().Replace(".", "_");
            sfd.Title = "Raporu Kaydet";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8);

                    // Başlıklar: [Üye Adı] [Kolay(Oyun)] [Kolay(Ort)] ...
                    for (int i = 0; i < dgvRapor.Columns.Count; i++)
                    {
                        sw.Write(dgvRapor.Columns[i].HeaderText);
                        if (i < dgvRapor.Columns.Count - 1) sw.Write(";");
                    }
                    sw.WriteLine();

                    // Satırları Yaz
                    foreach (DataGridViewRow row in dgvRapor.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            for (int i = 0; i < dgvRapor.Columns.Count; i++)
                            {
                                string deger = row.Cells[i].Value?.ToString() ?? "";
                                deger = deger.Replace(";", "-").Replace("\n", " ");
                                sw.Write(deger);
                                if (i < dgvRapor.Columns.Count - 1) sw.Write(";");
                            }
                            sw.WriteLine();
                        }
                    }
                    sw.Close();
                    MessageBox.Show("Rapor başarıyla kaydedildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hata: " + ex.Message);
                }
            }
        }

        // --- NAVİGASYON ---
        private void btnGeri_Click(object sender, EventArgs e)
        {
            new FormAnaMenu().Show();
            this.Close();
        }

        private void btnCikisYap_Click(object sender, EventArgs e)
        {
            Oturum.CikisYap();
            new FormGiris().Show();
            this.Close();
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
        {
            new FormAnaMenu().Show();
            this.Close();
        }
    }
}