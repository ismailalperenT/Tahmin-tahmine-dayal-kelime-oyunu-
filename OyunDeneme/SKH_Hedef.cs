namespace OyunDeneme
{
    // Veritabanındaki bir satırı temsil eden kalıp
    public class SKH_Hedef
    {
        public int SKH_ID { get; set; }
        public string Ad { get; set; }
        public string Temel_Kategori { get; set; }
        public string Odak_Alani { get; set; }
        public bool GO_Ulke_Odagi { get; set; }
        public string Butce_Yogunlugu { get; set; }

        // Tahmin kontrolü için küçük harfli isim (Kolaylık olsun diye)
        public string Ad_Lower => Ad.ToLowerInvariant();
    }
}