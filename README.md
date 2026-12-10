# Tahmin@ - Tahmine Dayalı Kelime Oyunu

Sürdürülebilir Kalkınma Hedefleri (SKH) üzerine geliştirilmiş C# Windows Forms tahmine dayalı kelime oyunu.

## Özellikler
- **Kurulum Gerektirmeyen Veritabanı (SQLite):** Oyun ilk açılışta `%LocalAppData%\OyunDeneme\SKH_OyunDB.db` veritabanını ve 17 SKH hedefini otomatik olarak oluşturur.
- **Otomatik Giriş:** Uygulama açılışında kullanıcı adına göre otomatik oturum açılır; istenirse çıkış yapılıp yeni hesap oluşturulabilir.
- **Oyun Modları:** Kolay Mod ve Zor Mod.
- **Profil ve İstatistikler:** Profil fotoğrafı yükleme, oyun geçmişi ve tahmin ortalamaları.

## Kurulum (Son Kullanıcı)
1. [Releases](https://github.com/ismailalperenT/Tahmin-tahmine-dayal-kelime-oyunu-/releases) bölümünden veya `setup/setup.exe` dosyasını indirip çalıştırın.
2. Kurulum tamamlandıktan sonra oyunu başlatın; ek bir veritabanı ayarı gerekmez.

## Geliştirici Derlemesi
- **Gereksinimler:** Visual Studio (2022 veya üzeri), .NET Framework 4.7.2
- `OyunDeneme/OyunDeneme.sln` dosyasını açıp `Release` modunda derleyin.
- Kurulum paketi oluşturmak için Inno Setup 6 ile `setup/OyunSetup.iss` betiğini derleyebilirsiniz.
