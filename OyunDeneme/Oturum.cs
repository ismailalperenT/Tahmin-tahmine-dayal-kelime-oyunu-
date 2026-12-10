public static class Oturum
{
    public static int KullaniciID { get; set; } = 0;
    public static string AdSoyad { get; set; } = "";
    public static byte[] ProfilResmiData { get; set; }

    // --- YENİ EKLENEN: Admin mi? ---
    public static bool IsAdmin { get; set; } = false;

    public static bool GirisYapildiMi
    {
        get { return KullaniciID > 0; }
    }

    public static void CikisYap()
    {
        KullaniciID = 0;
        AdSoyad = "";
        ProfilResmiData = null;
        IsAdmin = false; // Çıkışta yetkiyi sıfırla
    }
}