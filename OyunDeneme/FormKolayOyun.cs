using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OyunDeneme
{
    public partial class FormKolayOyun : Form
    {
        List<SKH_Hedef> tumHedefler;
        SKH_Hedef dogruCevap;
        int tahminSayaci = 0;

        // --- AYARLAR ---
        int KUTU_BOYUTU = 55;
        int BOSLUK = 3;
        int ANIMASYON_HIZI = 400;

        public FormKolayOyun()
        {
            InitializeComponent();
        }

        private void FormOyun_Load(object sender, EventArgs e)
        {
            Tema.Uygula(this);
            if (lblKullaniciAdi != null) lblKullaniciAdi.Text = Oturum.AdSoyad;

            // Avatar Yükleme
            if (Oturum.ProfilResmiData != null && pbAvatar != null)
            {
                using (System.IO.MemoryStream ms = new System.IO.MemoryStream(Oturum.ProfilResmiData))
                {
                    pbAvatar.Image = Image.FromStream(ms);
                    pbAvatar.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }

            // Başlık
            this.Text = "Oyun - KOLAY MOD (Numaralı)";

            cmbTahmin.DropDownStyle = ComboBoxStyle.DropDownList;
            OyunuBaslat();
        }

        private void OyunuBaslat()
        {
            VeriTabani db = new VeriTabani();
            tumHedefler = db.TumHedefleriGetir();

            if (tumHedefler.Count == 0)
            {
                MessageBox.Show("Veri çekilemedi!");
                return;
            }

            Random rnd = new Random();
            dogruCevap = tumHedefler[rnd.Next(tumHedefler.Count)];
            tahminSayaci = 0;

            cmbTahmin.Items.Clear();

            // KOLAY MOD: Numaralı Liste
            foreach (var h in tumHedefler.OrderBy(x => x.SKH_ID))
            {
                cmbTahmin.Items.Add(h.SKH_ID + " - " + h.Ad);
            }
        }

        private async void btnTahminEt_Click(object sender, EventArgs e)
        {
            string girilenTahmin = cmbTahmin.Text.Trim();
            if (string.IsNullOrEmpty(girilenTahmin)) return;

            // İsim Ayıklama
            string aranacakIsim = girilenTahmin;
            if (girilenTahmin.Contains(" - "))
            {
                string[] parcalar = girilenTahmin.Split(new string[] { " - " }, StringSplitOptions.None);
                if (parcalar.Length > 1) aranacakIsim = parcalar[1].Trim();
            }

            SKH_Hedef tahminEdilen = tumHedefler.FirstOrDefault(h => h.Ad.ToLower() == aranacakIsim.ToLower());

            if (tahminEdilen == null)
            {
                MessageBox.Show("Lütfen listeden geçerli bir hedef seçin!");
                return;
            }

            btnTahminEt.Enabled = false;
            cmbTahmin.Enabled = false;
            tahminSayaci++;

            Panel satirPaneli = new Panel();
            satirPaneli.Size = new Size(flpTahminler.Width - 25, KUTU_BOYUTU + 5);
            satirPaneli.Margin = new Padding(0, 0, 0, 3);
            satirPaneli.BackColor = Color.Transparent;

            flpTahminler.Controls.Add(satirPaneli);
            flpTahminler.Controls.SetChildIndex(satirPaneli, 0);

            // --- KUTULAR (6 Adet - Numaralı ve Oklu) ---

            // 1. KUTU: NUMARA (Ok İşaretli)
            string numaraMetni = tahminEdilen.SKH_ID.ToString();
            if (tahminEdilen.SKH_ID < dogruCevap.SKH_ID) numaraMetni += " ▲";
            else if (tahminEdilen.SKH_ID > dogruCevap.SKH_ID) numaraMetni += " ▼";

            await EkleKareKutuAsync(satirPaneli, numaraMetni, 0, tahminEdilen.SKH_ID == dogruCevap.SKH_ID);

            // 2. KUTU: İSİM
            await EkleKareKutuAsync(satirPaneli, tahminEdilen.Ad, 1, tahminEdilen.Ad == dogruCevap.Ad);

            // 3. KUTU: KATEGORİ
            await EkleKareKutuAsync(satirPaneli, tahminEdilen.Temel_Kategori, 2, tahminEdilen.Temel_Kategori == dogruCevap.Temel_Kategori);

            // 4. KUTU: ODAK
            await EkleKareKutuAsync(satirPaneli, tahminEdilen.Odak_Alani, 3, tahminEdilen.Odak_Alani == dogruCevap.Odak_Alani);

            // 5. KUTU: G.O. ODAĞI
            string goText = tahminEdilen.GO_Ulke_Odagi ? "Evet" : "Hayır";
            await EkleKareKutuAsync(satirPaneli, goText, 4, tahminEdilen.GO_Ulke_Odagi == dogruCevap.GO_Ulke_Odagi);

            // 6. KUTU: BÜTÇE
            await EkleKareKutuAsync(satirPaneli, tahminEdilen.Butce_Yogunlugu, 5, tahminEdilen.Butce_Yogunlugu == dogruCevap.Butce_Yogunlugu);

            // --------------------------------

            btnTahminEt.Enabled = true;
            cmbTahmin.Enabled = true;
            cmbTahmin.Text = "";
            cmbTahmin.Focus();

            if (tahminEdilen.SKH_ID == dogruCevap.SKH_ID)
            {
                VeriTabani db = new VeriTabani();

                // DÜZELTME: Buraya "Kolay" eklendi.
                db.OyunKaydet(Oturum.KullaniciID, tahminSayaci, "Kolay");

                await Task.Delay(500);

                // True = Kolay Moddan geldik
                FormOyunBitti bitis = new FormOyunBitti(dogruCevap.Ad, tahminSayaci, true);
                bitis.Show();
                this.Close();
            }
        }

        private async Task EkleKareKutuAsync(Panel satir, string yazi, int siraIndex, bool dogruMu, Color? ozelRenk = null)
        {
            Label lbl = new Label();
            lbl.Text = yazi;
            lbl.AutoSize = false;
            lbl.Size = new Size(KUTU_BOYUTU, KUTU_BOYUTU);
            int xKonumu = siraIndex * (KUTU_BOYUTU + BOSLUK);
            lbl.Location = new Point(xKonumu, 0);
            lbl.TextAlign = ContentAlignment.MiddleCenter;
            lbl.BorderStyle = BorderStyle.None;
            lbl.Font = Tema.KutuFont;
            lbl.ForeColor = Color.White;
            if (ozelRenk.HasValue) lbl.BackColor = ozelRenk.Value;
            else lbl.BackColor = dogruMu ? Tema.DogruYesil : Tema.YanlisKirmizi;
            satir.Controls.Add(lbl);
            satir.Refresh();
            await Task.Delay(ANIMASYON_HIZI);
        }

        private void btnCikisYap_Click(object sender, EventArgs e) { Oturum.CikisYap(); new FormGiris().Show(); this.Close(); }
        private void btnGeri_Click(object sender, EventArgs e) { new FormAnaMenu().Show(); this.Close(); }
        private void btnIpucuAl_Click(object sender, EventArgs e) { MessageBox.Show("Doğru Cevap: " + dogruCevap.Ad); }
        private void btnBilgiAc_Click(object sender, EventArgs e)
        {
            FormBilgi bilgiFormu = new FormBilgi();
            Control[] geriButonlari = bilgiFormu.Controls.Find("btnGeri", true);
            if (geriButonlari.Length > 0) geriButonlari[0].Visible = false;
            bilgiFormu.TopMost = true;
            bilgiFormu.Show();
        }
        private void cmbTahmin_KeyDown(object sender, KeyEventArgs e) { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnTahminEt.PerformClick(); } }
        private void txtTahminGiris_TextChanged(object sender, EventArgs e) { }
        private void lstHedefler_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}