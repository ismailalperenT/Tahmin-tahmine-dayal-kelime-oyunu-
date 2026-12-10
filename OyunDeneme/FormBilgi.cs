using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace OyunDeneme
{
    public partial class FormBilgi : Form
    {
        public FormBilgi()
        {
            InitializeComponent();

            // --- BU SATIRLAR HAYAT KURTARIR ---
            // Tasarım ekranında çift tıklamayı unutsan bile, 
            // buraya yazdığımız için kod otomatik çalışacak.
            this.Load += new EventHandler(FormBilgi_Load);
            this.btnGeri.Click += new EventHandler(btnGeri_Click);
        }

        private void FormBilgi_Load(object sender, EventArgs e)
        {
            // 1. Temayı Uygula
            Tema.Uygula(this);

            // 2. Veritabanından Hedefleri Çek
            VeriTabani db = new VeriTabani();
            List<SKH_Hedef> hedefler = db.TumHedefleriGetir();

            // 3. Listeyi Tabloya Bağla
            // (Veri gelmezse boş görünür, o yüzden kontrol etmeye gerek yok)
            dgvBilgi.DataSource = hedefler;

            // 4. Sütun Başlıklarını Düzenle
            if (dgvBilgi.Columns.Count > 0)
            {
                dgvBilgi.Columns["SKH_ID"].HeaderText = "No";
                dgvBilgi.Columns["Ad"].HeaderText = "Hedef Adı";
                dgvBilgi.Columns["Temel_Kategori"].HeaderText = "Kategori";
                dgvBilgi.Columns["Odak_Alani"].HeaderText = "Odak Alanı";
                dgvBilgi.Columns["GO_Ulke_Odagi"].HeaderText = "G.O. Odağı";
                dgvBilgi.Columns["Butce_Yogunlugu"].HeaderText = "Bütçe";

                // Gereksiz "Ad_Lower" sütununu gizle
                if (dgvBilgi.Columns.Contains("Ad_Lower"))
                    dgvBilgi.Columns["Ad_Lower"].Visible = false;
            }
        }

        // Geri Dön Butonu
        private void btnGeri_Click(object sender, EventArgs e)
        {
            FormAnaMenu menu = new FormAnaMenu();
            menu.Show();
            this.Close();
        }

        // Boş tıklama (Hata vermesin diye kalsın)
        private void dgvBilgi_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}