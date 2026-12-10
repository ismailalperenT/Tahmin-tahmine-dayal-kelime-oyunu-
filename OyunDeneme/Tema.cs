using System.Drawing;
using System.Windows.Forms;

namespace OyunDeneme
{
    public static class Tema
    {
        // --- OKUL / ÇOCUK TEMASI RENK PALETİ ---

        // Arka Plan: Çok açık krem/sarı (Defter kağıdı gibi, göz yormaz)
        // Alternatif: Color.AliceBlue (Açık Mavi) de yapabilirsin.
        public static Color ArkaPlan = Color.FromArgb(255, 250, 240); // FloralWhite

        // Yazı Rengi: Simsiyah değil, Koyu Lacivert (Daha yumuşak)
        public static Color YaziRengi = Color.FromArgb(44, 62, 80);

        // Butonlar: Canlı Mavi (Öğrenci dostu)
        public static Color ButonArkaPlan = Color.FromArgb(52, 152, 219);
        public static Color ButonYazi = Color.White;

        // Oyun İçi Renkler (Pastel Tonlar)
        public static Color DogruYesil = Color.FromArgb(46, 204, 113); // Emerald Green
        public static Color YanlisKirmizi = Color.FromArgb(231, 76, 60); // Alizarin Red (Daha yumuşak kırmızı)
        public static Color YakinSari = Color.FromArgb(241, 196, 15); // Sunflower

        // --- FONT AYARLARI (Okunaklı ve Büyük) ---
        // Comic Sans MS çocuklara hitap eder, yoksa Segoe UI kullanılır.
        public static Font GenelFont = new Font("Comic Sans MS", 10, FontStyle.Bold);
        public static Font BaslikFont = new Font("Comic Sans MS", 22, FontStyle.Bold);
        public static Font KutuFont = new Font("Segoe UI", 8, FontStyle.Bold); // Kutulara sığması için biraz küçük

        // --- UYGULAMA METODU ---
        public static void Uygula(Form form)
        {
            form.BackColor = ArkaPlan;
            form.StartPosition = FormStartPosition.CenterScreen;

            foreach (Control c in form.Controls)
            {
                // BUTONLAR
                if (c is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.BackColor = ButonArkaPlan;
                    btn.ForeColor = ButonYazi;
                    btn.Font = GenelFont;
                    btn.Cursor = Cursors.Hand;

                    // Çıkış butonu biraz daha dikkat çekici (Turuncu/Kırmızımsı) olsun
                    if (btn.Name.Contains("Cikis"))
                    {
                        btn.BackColor = Color.FromArgb(230, 126, 34); // Havuç Rengi
                    }
                    // Geri butonu sade olsun
                    if (btn.Name.Contains("Geri"))
                    {
                        btn.BackColor = Color.Transparent;
                        btn.ForeColor = YaziRengi;
                        btn.FlatAppearance.BorderSize = 0;
                        btn.FlatStyle = FlatStyle.Flat;
                        btn.Text = "⬅ Geri"; // Ok işareti ekleyelim
                        btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                    }
                }

                // ETİKETLER (LABELS)
                if (c is Label lbl)
                {
                    lbl.ForeColor = YaziRengi;

                    // Başlıkları Büyük Yap
                    if (lbl.Name.Contains("Baslik") || lbl.Text.Contains("@"))
                    {
                        lbl.Font = BaslikFont;
                        lbl.ForeColor = Color.FromArgb(41, 128, 185); // Başlık Mavi olsun
                    }
                    else
                    {
                        lbl.Font = GenelFont;
                    }
                }

                // COMBOBOX ve TEXTBOX
                if (c is ComboBox || c is TextBox)
                {
                    c.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                    c.BackColor = Color.White;
                }
            }
        }
    }
}