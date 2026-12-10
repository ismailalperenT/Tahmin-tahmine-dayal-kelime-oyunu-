using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing; // Resim işlemleri
using System.IO;      // Dosya işlemleri
using System.Linq;
using System.Text;    // Türkçe karakter (Encoding)
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OyunDeneme
{
    public partial class FormAdminPaneli : Form
    {
        public FormAdminPaneli()
        {
            InitializeComponent();
        }

        // --- FORM YÜKLENİRKEN ---
        private void FormAdminPaneli_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);

            // 1. Verileri Çek ve DOĞRU Tabloya Bas (dgvIstatistikler)
            VeriTabani db = new VeriTabani();
            dgvIstatistikler.DataSource = db.TumKullanicilariGetir();

            // 2. Tablo Görünüm Ayarları
            dgvIstatistikler.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvIstatistikler.ReadOnly = true;
            dgvIstatistikler.AllowUserToAddRows = false;
            dgvIstatistikler.RowHeadersVisible = false;

            // 3. PROFİL RESMİNİ GÖSTER
            // Giriş yapan adminin resmi Oturum hafızasında var, onu alıp kutuya koyuyoruz.
            if (Oturum.ProfilResmiData != null && Oturum.ProfilResmiData.Length > 0)
            {
                using (MemoryStream ms = new MemoryStream(Oturum.ProfilResmiData))
                {
                    pbAvatar.Image = Image.FromStream(ms);
                    pbAvatar.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
            else
            {
                pbAvatar.Image = null;
            }
        }

        // --- DIŞA AKTAR BUTONU (btnAktar) ---
        private void btnAktar_Click(object sender, EventArgs e)
        {
            // Verileri artık doğru tablodan (dgvIstatistikler) alıyoruz
            DataGridView tablo = dgvIstatistikler;

            // Tablo boş mu kontrolü
            if (tablo.Rows.Count == 0)
            {
                MessageBox.Show("Listede aktarılacak veri yok!", "Uyarı");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Excel Dosyası|*.csv";
            sfd.FileName = "Admin_Raporu_" + DateTime.Now.ToShortDateString().Replace(".", "_");
            sfd.Title = "Raporu Kaydet";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    StreamWriter sw = new StreamWriter(sfd.FileName, false, Encoding.UTF8);

                    // A) Başlıkları Yaz
                    for (int i = 0; i < tablo.Columns.Count; i++)
                    {
                        sw.Write(tablo.Columns[i].HeaderText);
                        if (i < tablo.Columns.Count - 1) sw.Write(";");
                    }
                    sw.WriteLine();

                    // B) Satırları Yaz
                    foreach (DataGridViewRow row in tablo.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            for (int i = 0; i < tablo.Columns.Count; i++)
                            {
                                string deger = row.Cells[i].Value?.ToString() ?? "";
                                deger = deger.Replace(";", "-").Replace("\n", " "); // Hataları önle
                                sw.Write(deger);
                                if (i < tablo.Columns.Count - 1) sw.Write(";");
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

        // --- DİĞER BUTONLAR ---
        private void btnGeri_Click(object sender, EventArgs e)
        {
            new FormAnaMenu().Show();
            this.Close();
        }

        private void btnAnaSayfa_Click(object sender, EventArgs e)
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

        // --- BOŞ METODLAR (Tasarım hatası vermesin diye) ---
        private void pbAvatar_Click(object sender, EventArgs e) { }
        private void dgvIstatistikler_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}