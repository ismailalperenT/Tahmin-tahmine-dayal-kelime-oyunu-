# 🎯 Tahmin@ - Tahmine Dayalı Kelime Oyunu

> 🎓 **Üniversite Mezuniyet Projesi** — **İsmail Alperen Türköz** tarafından geliştirilmiştir.

**Tahmin@**, Birleşmiş Milletler'in **17 Sürdürülebilir Kalkınma Hedefi (SKH)** üzerine kurgulanmış, C# ve Windows Forms kullanılarak geliştirilmiş tahmine dayalı bir masaüstü kelime/kavram oyunudur.

---

## 🎮 Oyun Hakkında
Oyuncular, gizli tutulan Sürdürülebilir Kalkınma Hedefini (SKH) ipuçları ve özellik eşleşmeleri yardımıyla en az denemede bulmaya çalışır.

### Oyun Modları
- **Kolay Mod (Numaralı):** Hedef numaraları ve ipuçları ile daha hızlı tahmin yapmaya uygundur.
- **Zor Mod (Numarasız):** Hedef numaraları olmadan sadece özelliklere göre tahmin yapılır.

---

## ✨ Öne Çıkan Özellikler
- **Kurulum Gerektirmeyen Veritabanı (SQLite):** Oyun ilk açılışta veritabanını (`%LocalAppData%\OyunDeneme\SKH_OyunDB.db`) ve 17 SKH hedefini otomatik olarak oluşturur. Ekstra SQL Server kurulumu gerekmez.
- **Otomatik Giriş:** Uygulama açılışında Windows kullanıcı adınızla otomatik oturum açılır. İsterseniz **Çıkış Yap** diyerek yeni hesap oluşturabilir veya mevcut hesabınızla giriş yapabilirsiniz.
- **Profil ve İstatistikler:** Profil fotoğrafı yükleme, kolay/zor mod bazında oynanan oyun sayısı ve ortalama tahmin skorlarını görüntüleme.
- **Güvenli Hesap Yönetimi:** SHA-256 ile şifrelenmiş parola saklama ve güvenlik sorusu ile şifre yenileme desteği.
- **Bilgilendirme Ekranları:** *Nasıl Oynanır?*, *Hedefler Hakkında Bilgi* ve *Hakkımızda* sayfaları.

---

## 🚀 Kurulum ve Oynama (Son Kullanıcılar İçin)

Oyunu oynamak için yalnızca kurulum dosyasını indirmeniz yeterlidir:

1. Sağdaki [**Releases**](https://github.com/ismailalperenT/Tahmin-tahmine-dayal-kelime-oyunu-/releases) bölümünden (veya `setup/setup.exe` üzerinden) kurulum dosyasını indirin.
2. `setup.exe` dosyasını çalıştırıp kurulumu tamamlayın.
3. Oyunu başlatın — veritabanı bağlantısı ve oturum açma işlemi **otomatik** olarak gerçekleşir.

---

## 🛠️ Kullanılan Teknolojiler

| Alan | Teknoloji |
| :--- | :--- |
| **Dil & Arayüz** | C#, Windows Forms (.NET Framework 4.7.2) |
| **Veritabanı** | SQLite (`System.Data.SQLite`) |
| **Kurulum Paketi** | Inno Setup 6 (`setup/OyunSetup.iss`) |
| **Geliştirme Ortamı** | Visual Studio |

---

## 💻 Geliştirici Kurulumu (Kaynak Koddan Derleme)

Projeyi kendi bilgisayarınızda derlemek isterseniz:

1. Depoyu klonlayın:
   ```bash
   git clone https://github.com/ismailalperenT/Tahmin-tahmine-dayal-kelime-oyunu-.git
   ```
2. `OyunDeneme/OyunDeneme.sln` dosyasını **Visual Studio** ile açın.
3. `System.Data.SQLite` paketini/referansını doğrulayıp **Release** modunda derleyin (`Build Solution`).
4. *(İsteğe bağlı)* Yeni kurulum paketi üretmek için **Inno Setup 6** ile `setup/OyunSetup.iss` betiğini derleyebilirsiniz.

---

## 👤 Geliştirici
- **İsmail Alperen Türköz** — Üniversite Mezuniyet Projesi
