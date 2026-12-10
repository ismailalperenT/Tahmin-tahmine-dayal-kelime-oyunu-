using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using OyunDeneme;

public class VeriTabani
{
    private static readonly object _kilit = new object();
    private static bool _hazirlandi = false;
    private readonly string baglantiAdresi;

    public VeriTabani()
    {
        baglantiAdresi = BaglantiAdresiOlustur();
        VeritabaniniHazirla();
    }

    private static string BaglantiAdresiOlustur()
    {
        string ayar = ConfigurationManager.ConnectionStrings["OyunBaglantisi"]?.ConnectionString;
        if (string.IsNullOrWhiteSpace(ayar))
        {
            string varsayilanYol = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "OyunDeneme",
                "SKH_OyunDB.db");
            return $"Data Source={varsayilanYol};Version=3;";
        }

        string genisletilmis = Environment.ExpandEnvironmentVariables(ayar);
        return genisletilmis;
    }

    private void VeritabaniniHazirla()
    {
        if (_hazirlandi) return;

        lock (_kilit)
        {
            if (_hazirlandi) return;

            var builder = new SQLiteConnectionStringBuilder(baglantiAdresi);
            string dbDosyaYolu = builder.DataSource;
            if (!string.IsNullOrWhiteSpace(dbDosyaYolu))
            {
                string klasor = Path.GetDirectoryName(dbDosyaYolu);
                if (!string.IsNullOrEmpty(klasor) && !Directory.Exists(klasor))
                {
                    Directory.CreateDirectory(klasor);
                }
            }

            using (var baglanti = new SQLiteConnection(baglantiAdresi))
            {
                baglanti.Open();

                string tabloSorgusu = @"
                    CREATE TABLE IF NOT EXISTS AnaSKH_Hedefler (
                        SKH_ID INTEGER PRIMARY KEY,
                        Ad TEXT NOT NULL,
                        Temel_Kategori TEXT NOT NULL,
                        Odak_Alani TEXT NOT NULL,
                        GO_Ulke_Odagi INTEGER NOT NULL,
                        Butce_Yogunlugu TEXT NOT NULL
                    );

                    CREATE TABLE IF NOT EXISTS Kullanicilar (
                        KullaniciID INTEGER PRIMARY KEY AUTOINCREMENT,
                        AdSoyad TEXT NOT NULL,
                        Email TEXT NOT NULL UNIQUE,
                        Sifre TEXT NOT NULL,
                        KayitTarihi TEXT DEFAULT CURRENT_TIMESTAMP,
                        ProfilResmi BLOB NULL,
                        IsAdmin INTEGER DEFAULT 0,
                        GuvenlikSorusu TEXT NULL,
                        GuvenlikCevabi TEXT NULL
                    );

                    CREATE TABLE IF NOT EXISTS OyunKayitlari (
                        KayitID INTEGER PRIMARY KEY AUTOINCREMENT,
                        KullaniciID INTEGER NULL,
                        TahminSayisi INTEGER NULL,
                        Tarih TEXT DEFAULT CURRENT_TIMESTAMP,
                        OyunModu TEXT DEFAULT 'Zor',
                        FOREIGN KEY (KullaniciID) REFERENCES Kullanicilar(KullaniciID)
                    );";

                using (var komut = new SQLiteCommand(tabloSorgusu, baglanti))
                {
                    komut.ExecuteNonQuery();
                }

                HedefleriYukle(baglanti);
            }

            _hazirlandi = true;
        }
    }

    private static void HedefleriYukle(SQLiteConnection baglanti)
    {
        using (var sayKomut = new SQLiteCommand("SELECT COUNT(*) FROM AnaSKH_Hedefler", baglanti))
        {
            long adet = Convert.ToInt64(sayKomut.ExecuteScalar());
            if (adet > 0) return;
        }

        var hedefler = new[]
        {
            (1, "Yoksulluğa Son", "İnsanlar", "Sosyal Güvenlik", 1, "Yüksek"),
            (2, "Açlığa Son", "İnsanlar", "Gıda Sistemi", 1, "Yüksek"),
            (3, "Sağlıklı ve Kaliteli Yaşam", "İnsanlar", "Sağlık", 0, "Yüksek"),
            (4, "Nitelikli Eğitim", "İnsanlar", "Eğitim", 0, "Orta"),
            (5, "Toplumsal Cinsiyet Eşitliği", "İnsanlar", "Haklar", 0, "Düşük"),
            (6, "Temiz Su ve Sanitasyon", "Gezegen", "Doğal Kaynak", 1, "Yüksek"),
            (7, "Erişilebilir ve Temiz Enerji", "Refah", "Altyapı/Enerji", 1, "Yüksek"),
            (8, "İnsana Yakışır İş ve Ekonomik Büyüme", "Refah", "Ekonomi/İstihdam", 1, "Orta"),
            (9, "Sanayi, Yenilikçilik ve Altyapı", "Refah", "Altyapı/Enerji", 0, "Yüksek"),
            (10, "Eşitsizliklerin Azaltılması", "Refah", "Eşitlik/Kapsayıcılık", 0, "Düşük"),
            (11, "Sürdürülebilir Şehirler ve Yaşam Alanları", "Refah", "Altyapı/Enerji", 0, "Orta"),
            (12, "Sorumlu Tüketim ve Üretim", "Gezegen", "Tüketim", 0, "Düşük"),
            (13, "İklim Eylemi", "Gezegen", "İklim/Sistem", 0, "Yüksek"),
            (14, "Sudaki Yaşam", "Gezegen", "Doğal Kaynak", 0, "Orta"),
            (15, "Karasal Yaşam", "Gezegen", "Doğal Kaynak", 0, "Orta"),
            (16, "Barış, Adalet ve Güçlü Kurumlar", "Barış/Adalet", "Yönetişim", 0, "Düşük"),
            (17, "Hedefler İçin Ortaklıklar", "Ortaklık", "Küresel Sistem", 1, "Düşük")
        };

        using (var islem = baglanti.BeginTransaction())
        using (var ekleKomut = new SQLiteCommand(
            "INSERT INTO AnaSKH_Hedefler (SKH_ID, Ad, Temel_Kategori, Odak_Alani, GO_Ulke_Odagi, Butce_Yogunlugu) VALUES (@id, @ad, @kat, @odak, @go, @butce)",
            baglanti,
            islem))
        {
            ekleKomut.Parameters.Add("@id", DbType.Int32);
            ekleKomut.Parameters.Add("@ad", DbType.String);
            ekleKomut.Parameters.Add("@kat", DbType.String);
            ekleKomut.Parameters.Add("@odak", DbType.String);
            ekleKomut.Parameters.Add("@go", DbType.Int32);
            ekleKomut.Parameters.Add("@butce", DbType.String);

            foreach (var h in hedefler)
            {
                ekleKomut.Parameters["@id"].Value = h.Item1;
                ekleKomut.Parameters["@ad"].Value = h.Item2;
                ekleKomut.Parameters["@kat"].Value = h.Item3;
                ekleKomut.Parameters["@odak"].Value = h.Item4;
                ekleKomut.Parameters["@go"].Value = h.Item5;
                ekleKomut.Parameters["@butce"].Value = h.Item6;
                ekleKomut.ExecuteNonQuery();
            }

            islem.Commit();
        }
    }

    // --- OTOMATİK GİRİŞ: Kurulum sonrası şifresiz otomatik oturum açma ---
    public bool OtomatikGirisYap()
    {
        using (var baglanti = new SQLiteConnection(baglantiAdresi))
        {
            try
            {
                baglanti.Open();

                string kullaniciAdi = Environment.UserName;
                if (string.IsNullOrWhiteSpace(kullaniciAdi) || kullaniciAdi.Length < 3)
                {
                    kullaniciAdi = "Oyuncu";
                }
                string yerelEmail = kullaniciAdi + "@yerel.oyun";

                string secSorgu = "SELECT KullaniciID, IsAdmin, AdSoyad FROM Kullanicilar WHERE Email = @email LIMIT 1";
                using (var komut = new SQLiteCommand(secSorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@email", yerelEmail);
                    using (var oku = komut.ExecuteReader())
                    {
                        if (oku.Read())
                        {
                            Oturum.KullaniciID = Convert.ToInt32(oku["KullaniciID"]);
                            Oturum.AdSoyad = oku["AdSoyad"].ToString();
                            try { Oturum.IsAdmin = Convert.ToBoolean(oku["IsAdmin"]); } catch { Oturum.IsAdmin = false; }
                            Oturum.ProfilResmiData = ProfilResmiGetir(Oturum.KullaniciID);
                            return true;
                        }
                    }
                }

                string ekleSorgu = "INSERT INTO Kullanicilar (AdSoyad, Email, Sifre, IsAdmin) VALUES (@ad, @email, @sifre, 0); SELECT last_insert_rowid();";
                using (var ekleKomut = new SQLiteCommand(ekleSorgu, baglanti))
                {
                    ekleKomut.Parameters.AddWithValue("@ad", kullaniciAdi);
                    ekleKomut.Parameters.AddWithValue("@email", yerelEmail);
                    ekleKomut.Parameters.AddWithValue("@sifre", Sifrele(Guid.NewGuid().ToString()));
                    Oturum.KullaniciID = Convert.ToInt32(ekleKomut.ExecuteScalar());
                    Oturum.AdSoyad = kullaniciAdi;
                    Oturum.IsAdmin = false;
                    Oturum.ProfilResmiData = null;
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }

    // --- KULLANICIYA ÖZEL ÖZET RAPOR ---
    public DataTable KullaniciRaporuGetir(int kullaniciID)
    {
        using (var baglanti = new SQLiteConnection(baglantiAdresi))
        {
            try
            {
                baglanti.Open();
                string sorgu = @"
                    SELECT 
                        k.AdSoyad AS 'Üye Adı',
                        COUNT(CASE WHEN o.OyunModu = 'Kolay' THEN 1 END) AS 'Kolay(Oyun)',
                        CAST(IFNULL(AVG(CASE WHEN o.OyunModu = 'Kolay' THEN o.TahminSayisi END), 0) AS INTEGER) AS 'Kolay(Ort)',
                        COUNT(CASE WHEN o.OyunModu = 'Zor' OR o.OyunModu IS NULL THEN 1 END) AS 'Zor(Oyun)',
                        CAST(IFNULL(AVG(CASE WHEN o.OyunModu = 'Zor' OR o.OyunModu IS NULL THEN o.TahminSayisi END), 0) AS INTEGER) AS 'Zor(Ort)'
                    FROM 
                        Kullanicilar k
                    LEFT JOIN 
                        OyunKayitlari o ON k.KullaniciID = o.KullaniciID
                    WHERE
                        k.KullaniciID = @id
                    GROUP BY 
                        k.KullaniciID, k.AdSoyad";

                using (var komut = new SQLiteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@id", kullaniciID);
                    using (var da = new SQLiteDataAdapter(komut))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        return dt;
                    }
                }
            }
            catch { return new DataTable(); }
        }
    }

    // 1. KULLANICI KAYIT
    public bool KullaniciKayit(string adSoyad, string email, string sifre, string soru, string cevap)
    {
        using (var baglanti = new SQLiteConnection(baglantiAdresi))
        {
            try
            {
                baglanti.Open();
                string guvenliSifre = Sifrele(sifre);
                string guvenliCevap = Sifrele(cevap.ToLower().Trim());

                string sorgu = "INSERT INTO Kullanicilar (AdSoyad, Email, Sifre, GuvenlikSorusu, GuvenlikCevabi, IsAdmin) VALUES (@p1, @p2, @p3, @p4, @p5, 0)";
                using (var komut = new SQLiteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@p1", adSoyad);
                    komut.Parameters.AddWithValue("@p2", email);
                    komut.Parameters.AddWithValue("@p3", guvenliSifre);
                    komut.Parameters.AddWithValue("@p4", soru);
                    komut.Parameters.AddWithValue("@p5", guvenliCevap);
                    komut.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kayıt Hatası: " + ex.Message);
                return false;
            }
        }
    }

    // 2. GÜVENLİK SORUSUNU GETİR
    public string GuvenlikSorusuGetir(string adSoyad)
    {
        using (var baglanti = new SQLiteConnection(baglantiAdresi))
        {
            try
            {
                baglanti.Open();
                string sorgu = "SELECT GuvenlikSorusu FROM Kullanicilar WHERE AdSoyad = @p1";
                using (var komut = new SQLiteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@p1", adSoyad);
                    object sonuc = komut.ExecuteScalar();
                    return sonuc?.ToString();
                }
            }
            catch { return null; }
        }
    }

    // 3. ŞİFRE YENİLEME
    public bool SifreYenile(string adSoyad, string girilenCevap, string yeniSifre)
    {
        using (var baglanti = new SQLiteConnection(baglantiAdresi))
        {
            try
            {
                baglanti.Open();
                string guvenliGirilenCevap = Sifrele(girilenCevap.ToLower().Trim());
                string guvenliYeniSifre = Sifrele(yeniSifre);

                string kontrolSorgu = "SELECT COUNT(*) FROM Kullanicilar WHERE AdSoyad=@p1 AND GuvenlikCevabi=@p2";
                using (var kontrolKomut = new SQLiteCommand(kontrolSorgu, baglanti))
                {
                    kontrolKomut.Parameters.AddWithValue("@p1", adSoyad);
                    kontrolKomut.Parameters.AddWithValue("@p2", guvenliGirilenCevap);

                    long dogruMu = Convert.ToInt64(kontrolKomut.ExecuteScalar());
                    if (dogruMu > 0)
                    {
                        string guncelleSorgu = "UPDATE Kullanicilar SET Sifre=@sifre WHERE AdSoyad=@ad";
                        using (var guncelleKomut = new SQLiteCommand(guncelleSorgu, baglanti))
                        {
                            guncelleKomut.Parameters.AddWithValue("@sifre", guvenliYeniSifre);
                            guncelleKomut.Parameters.AddWithValue("@ad", adSoyad);
                            guncelleKomut.ExecuteNonQuery();
                        }
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Hata: " + ex.Message);
                return false;
            }
        }
    }

    // 4. KULLANICI GİRİŞ
    public bool KullaniciGiris(string adSoyad, string girilenSifre)
    {
        using (var baglanti = new SQLiteConnection(baglantiAdresi))
        {
            try
            {
                baglanti.Open();
                string guvenliSifre = Sifrele(girilenSifre);
                string sorgu = "SELECT KullaniciID, IsAdmin, AdSoyad FROM Kullanicilar WHERE AdSoyad=@p1 AND Sifre=@p2";

                using (var komut = new SQLiteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@p1", adSoyad);
                    komut.Parameters.AddWithValue("@p2", guvenliSifre);
                    using (var oku = komut.ExecuteReader())
                    {
                        if (oku.Read())
                        {
                            string dbdekiAd = oku["AdSoyad"].ToString();
                            if (dbdekiAd != adSoyad) // Büyük/Küçük harf kontrolü
                            {
                                return false;
                            }

                            Oturum.KullaniciID = Convert.ToInt32(oku["KullaniciID"]);
                            Oturum.AdSoyad = dbdekiAd;
                            try { Oturum.IsAdmin = Convert.ToBoolean(oku["IsAdmin"]); } catch { Oturum.IsAdmin = false; }
                        }
                        else
                        {
                            return false;
                        }
                    }
                }

                Oturum.ProfilResmiData = ProfilResmiGetir(Oturum.KullaniciID);
                return true;
            }
            catch (Exception ex) { MessageBox.Show("Giriş Hatası: " + ex.Message); return false; }
        }
    }

    // 5. OYUN HEDEFLERİNİ ÇEKME
    public List<SKH_Hedef> TumHedefleriGetir()
    {
        var hedeflerListesi = new List<SKH_Hedef>();
        using (var baglanti = new SQLiteConnection(baglantiAdresi))
        {
            try
            {
                baglanti.Open();
                string sorgu = "SELECT * FROM AnaSKH_Hedefler";
                using (var komut = new SQLiteCommand(sorgu, baglanti))
                using (var oku = komut.ExecuteReader())
                {
                    while (oku.Read())
                    {
                        SKH_Hedef hedef = new SKH_Hedef();
                        hedef.SKH_ID = Convert.ToInt32(oku["SKH_ID"]);
                        hedef.Ad = oku["Ad"].ToString();
                        hedef.Temel_Kategori = oku["Temel_Kategori"].ToString();
                        hedef.Odak_Alani = oku["Odak_Alani"].ToString();
                        hedef.GO_Ulke_Odagi = Convert.ToBoolean(oku["GO_Ulke_Odagi"]);
                        hedef.Butce_Yogunlugu = oku["Butce_Yogunlugu"].ToString();
                        hedeflerListesi.Add(hedef);
                    }
                }
            }
            catch { }
        }
        return hedeflerListesi;
    }

    // 6. OYUNU KAYDETME
    public void OyunKaydet(int kullaniciId, int tahminSayisi, string oyunModu)
    {
        using (var baglanti = new SQLiteConnection(baglantiAdresi))
        {
            try
            {
                baglanti.Open();
                string sorgu = "INSERT INTO OyunKayitlari (KullaniciID, TahminSayisi, OyunModu) VALUES (@p1, @p2, @p3)";
                using (var komut = new SQLiteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@p1", kullaniciId);
                    komut.Parameters.AddWithValue("@p2", tahminSayisi);
                    komut.Parameters.AddWithValue("@p3", oyunModu);
                    komut.ExecuteNonQuery();
                }
            }
            catch { }
        }
    }

    // 7. İSTATİSTİKLERİ GETİR (Profil Ekranındaki Label'lar için)
    public int[] IstatistikleriGetir(int kullaniciId)
    {
        int[] sonuclar = { 0, 0, 0, 0 };
        using (var baglanti = new SQLiteConnection(baglantiAdresi))
        {
            try
            {
                baglanti.Open();
                string sorgu = @"
                SELECT 
                    COUNT(CASE WHEN OyunModu = 'Kolay' THEN 1 END) as KolaySayi,
                    CAST(IFNULL(AVG(CASE WHEN OyunModu = 'Kolay' THEN TahminSayisi END), 0) AS INTEGER) as KolayOrt,
                    COUNT(CASE WHEN OyunModu = 'Zor' OR OyunModu IS NULL THEN 1 END) as ZorSayi,
                    CAST(IFNULL(AVG(CASE WHEN OyunModu = 'Zor' OR OyunModu IS NULL THEN TahminSayisi END), 0) AS INTEGER) as ZorOrt
                FROM OyunKayitlari 
                WHERE KullaniciID = @p1";

                using (var komut = new SQLiteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@p1", kullaniciId);
                    using (var oku = komut.ExecuteReader())
                    {
                        if (oku.Read())
                        {
                            sonuclar[0] = Convert.ToInt32(oku["KolaySayi"]);
                            sonuclar[1] = Convert.ToInt32(oku["KolayOrt"]);
                            sonuclar[2] = Convert.ToInt32(oku["ZorSayi"]);
                            sonuclar[3] = Convert.ToInt32(oku["ZorOrt"]);
                        }
                    }
                }
            }
            catch { }
        }
        return sonuclar;
    }

    // 8. PROFİL RESMİ GÜNCELLEME
    public bool ProfilResmiGuncelle(int kullaniciId, byte[] resimData)
    {
        using (var baglanti = new SQLiteConnection(baglantiAdresi))
        {
            try
            {
                baglanti.Open();
                string sorgu = "UPDATE Kullanicilar SET ProfilResmi = @p1 WHERE KullaniciID = @p2";
                using (var komut = new SQLiteCommand(sorgu, baglanti))
                {
                    komut.Parameters.Add("@p1", DbType.Binary).Value = resimData;
                    komut.Parameters.AddWithValue("@p2", kullaniciId);
                    komut.ExecuteNonQuery();
                }
                return true;
            }
            catch { return false; }
        }
    }

    // 9. PROFİL RESMİ GETİRME
    public byte[] ProfilResmiGetir(int kullaniciId)
    {
        using (var baglanti = new SQLiteConnection(baglantiAdresi))
        {
            try
            {
                baglanti.Open();
                string sorgu = "SELECT ProfilResmi FROM Kullanicilar WHERE KullaniciID = @p1";
                using (var komut = new SQLiteCommand(sorgu, baglanti))
                {
                    komut.Parameters.AddWithValue("@p1", kullaniciId);
                    object sonuc = komut.ExecuteScalar();
                    if (sonuc != DBNull.Value && sonuc != null) return (byte[])sonuc;
                    return null;
                }
            }
            catch { return null; }
        }
    }

    // 10. ADMIN PANELİ VERİSİ
    public DataTable TumKullanicilariGetir()
    {
        using (var baglanti = new SQLiteConnection(baglantiAdresi))
        {
            try
            {
                baglanti.Open();
                string sorgu = @"
                    SELECT 
                        k.AdSoyad AS 'Üye Adı',
                        COUNT(CASE WHEN o.OyunModu = 'Kolay' THEN 1 END) AS 'Kolay(Oyun)',
                        CAST(IFNULL(AVG(CASE WHEN o.OyunModu = 'Kolay' THEN o.TahminSayisi END), 0) AS INTEGER) AS 'Kolay(Ort)',
                        COUNT(CASE WHEN o.OyunModu = 'Zor' OR o.OyunModu IS NULL THEN 1 END) AS 'Zor(Oyun)',
                        CAST(IFNULL(AVG(CASE WHEN o.OyunModu = 'Zor' OR o.OyunModu IS NULL THEN o.TahminSayisi END), 0) AS INTEGER) AS 'Zor(Ort)'
                    FROM 
                        Kullanicilar k
                    LEFT JOIN 
                        OyunKayitlari o ON k.KullaniciID = o.KullaniciID
                    GROUP BY 
                        k.KullaniciID, k.AdSoyad
                    ORDER BY 
                        COUNT(o.KayitID) DESC";

                using (var da = new SQLiteDataAdapter(sorgu, baglanti))
                {
                    DataTable tablo = new DataTable();
                    da.Fill(tablo);
                    return tablo;
                }
            }
            catch { return null; }
        }
    }

    // 11. ŞİFRELEME METODU
    private string Sifrele(string veri)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(veri));
            StringBuilder builder = new StringBuilder();
            foreach (byte b in bytes) builder.Append(b.ToString("x2"));
            return builder.ToString();
        }
    }

    // 12. KULLANICI GEÇMİŞİNİ LİSTELEME
    public DataTable KullaniciGecmisiniGetir(int kullaniciID)
    {
        using (var baglanti = new SQLiteConnection(baglantiAdresi))
        {
            string sorgu = @"
            SELECT 
                k.AdSoyad as [Oyuncu],
                IFNULL(o.OyunModu, 'Zor') as [Mod], 
                CAST(o.TahminSayisi as TEXT) || ' Tahminde Bildi' as [Sonuç]
            FROM OyunKayitlari o
            INNER JOIN Kullanicilar k ON o.KullaniciID = k.KullaniciID
            WHERE o.KullaniciID = @id
            ORDER BY o.KayitID DESC";

            using (var da = new SQLiteDataAdapter(sorgu, baglanti))
            {
                da.SelectCommand.Parameters.AddWithValue("@id", kullaniciID);
                DataTable tablo = new DataTable();
                try { da.Fill(tablo); } catch { }
                return tablo;
            }
        }
    }
}
