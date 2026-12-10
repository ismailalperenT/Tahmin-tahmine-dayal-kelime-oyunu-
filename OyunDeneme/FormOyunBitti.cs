using System;
using System.Drawing;
using System.Windows.Forms;

namespace OyunDeneme
{
    public partial class FormOyunBitti : Form
    {
        private bool _kolayModMu;

        public FormOyunBitti(string dogruCevap, int denemeSayisi, bool kolayMod)
        {
            InitializeComponent();
            _kolayModMu = kolayMod;

            // 1. TEMA VE İSİM AYARI (BURAYI EKLEDİK)
            Tema.Uygula(this);

            // Sağ üstteki ismin Label adı muhtemelen 'lblKullaniciAdi' veya 'label4' gibi bir şeydir.
            // Eğer hata verirse tasarım ekranından o ismin olduğu etiketin adını kontrol et.
            if (lblKullaniciAdi != null) lblKullaniciAdi.Text = Oturum.AdSoyad;

            // 2. VERİLERİ YERLEŞTİR
            lblDogruSKH.Text = dogruCevap;
            lblTahminSayisi.Text = denemeSayisi + ". Denemede cevabı buldun!";
            lblSonucBaslik.Text = "Doğru Tahmin!";
        }

        private void FormOyunBitti_Load(object sender, EventArgs e)
        {
        }

        // --- TEKRAR OYNA ---
        private void btnTekrarOyna_Click(object sender, EventArgs e)
        {
            if (_kolayModMu) new FormKolayOyun().Show();
            else new FormOyun().Show();
            this.Close();
        }

        // --- ANA MENÜ (Çalışmıyorsa Bağlantısını Kontrol Et) ---
        private void btnAnaMenu_Click(object sender, EventArgs e)
        {
            new FormAnaMenu().Show();
            this.Close();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}