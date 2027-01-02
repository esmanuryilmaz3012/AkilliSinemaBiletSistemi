# Akıllı Sinema Bilet Sistemi

Seans arama, koltuk seçimi, bilet satışı ve film yönetimi sunan, yapay zeka destekli bir Windows masaüstü uygulaması. Nesne Tabanlı Programlama dersi dönem projesi olarak geliştirildi.

| Seans seçimi | Koltuk seçimi |
|---|---|
| ![Seans seçimi](docs/seans-secimi.png) | ![Koltuk seçimi](docs/koltuk-secimi.png) |
| **Yapay zeka asistanı** | **Film yönetimi** |
| ![Yapay zeka asistanı](docs/sohbet.png) | ![Film yönetimi](docs/film-yonetimi.png) |

Projenin ayrıntılı anlatımı: [Dönem projesi raporu (PDF)](docs/Rapor.pdf)

Uygulamanın 2 dakikalık tanıtımı: [Demo videosu](docs/Demo.mp4)

## Özellikler

- Şehir, sinema, tarih, tür ve salona göre seans arama
- Salon haritasından koltuk seçme (aynı koltuk iki kez satılamaz)
- E-posta ve şifreyle kayıt ve giriş
- Simülasyon ödeme (gerçek para çekilmez, kart bilgisi kaydedilmez)
- Kullanıcının biletlerini listeleyen ve PDF olarak kaydeden Biletlerim ekranı
- Yalnızca yöneticiye açık film ekleme, güncelleme ve silme
- Günlük dille yazılan isteğe göre gerçek seanslardan öneri yapan yapay zeka asistanı

## Teknolojiler

- C#, .NET 10, Windows Forms
- DevExpress WinForms 26.1.7
- SQL Server LocalDB ve ADO.NET (Microsoft.Data.SqlClient)
- Google Gemini API
- .NET User Secrets

## Kurulum

**Gerekenler:** Windows, .NET 10 destekli Visual Studio, DevExpress WinForms 26.1 (deneme sürümü yeterli), SQL Server LocalDB ve `sqlcmd`.

1. Projeyi indirin ve çözüm klasörüne girin:

   ```powershell
   git clone https://github.com/esmanuryilmaz3012/AkilliSinemaBiletSistemi.git
   cd AkilliSinemaBiletSistemi\AkilliSinemaBiletSistemi
   ```

2. Boş bir veritabanı oluşturun, ardından tabloları ve örnek verileri yükleyin:

   ```powershell
   sqlcmd -S "(localdb)\MSSQLLocalDB" -E -Q "CREATE DATABASE SinemaDb"
   sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d SinemaDb -f 65001 -i Database\schema.sql
   sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d SinemaDb -f 65001 -i Database\seed.sql
   ```

   Örnek seanslar, `seed.sql` dosyasının çalıştırıldığı tarihe göre altı haftalık oluşturulur.

3. Bağlantı dizesini ve isteğe bağlı Gemini anahtarını User Secrets'a ekleyin. Bu bilgiler repoda bulunmaz:

   ```powershell
   dotnet user-secrets set "ConnectionStrings:SinemaDb" "<BAGLANTI_DIZENIZ>" --project AkilliSinemaBiletSistemi
   dotnet user-secrets set "Gemini:ApiKey" "<GEMINI_ANAHTARINIZ>" --project AkilliSinemaBiletSistemi
   ```

   Bağlantı dizesi, 2. adımdaki sunucuyu ve `SinemaDb` veritabanını Windows kimlik doğrulamasıyla göstermelidir. Gemini anahtarı [Google AI Studio](https://aistudio.google.com/apikey) üzerinden alınır. Anahtar yoksa yalnızca asistan çalışmaz.

4. `AkilliSinemaBiletSistemi.slnx` dosyasını Visual Studio'da açın, `AkilliSinemaBiletSistemi` projesini başlangıç projesi yapın ve çalıştırın.

### Yönetici hesabı

Repoda hazır yönetici şifresi yoktur. Önce uygulamadan kayıt olun, sonra kendi e-postanızla şu komutu çalıştırıp yeniden giriş yapın:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -E -d SinemaDb -Q "UPDATE Musteriler SET YoneticiMi = 1 WHERE Eposta = N'<E_POSTANIZ>'"
```

## Proje yapısı

| Klasör | İçeriği |
|---|---|
| `AkilliSinemaBiletSistemi` | Windows Forms arayüzü ve ekranlar |
| `SinemaCekirdek` | Modeller, veri erişimi, ödeme, yapay zeka, şifre koruma ve özel istisnalar |
| `Database` | Tablo ve örnek veri betikleri |

## Test kartı

Ödeme ekranındaki **Test kartı üret** butonu onaylanan bir kart numarası üretir. `4000 0000 0000 0002` numarası reddedilen ödemeyi denemek içindir.

## Yapay zeka kullanımı

Uygulamadaki film asistanı Google Gemini API ile çalışır. Geliştirme sürecinde Anthropic Claude yapay zeka aracından yararlanılmıştır.
