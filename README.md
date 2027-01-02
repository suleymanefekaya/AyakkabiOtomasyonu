# Ayakkabı Üreticileri İçin Otomasyon Sistemi

IYZ2209 Nesne Yönelimli Programlama dönem projesi (2026–2027 Güz), grup G03.

## Amaç

Ayakkabı fabrikasında bir modelin saya malzemesinin girilmesini, sayanın bant başına verilmesini, bant başından banda gönderilmesini ve banttan çıkan çiftlerin koliye girmesini ve kolilerin müşteriye satılmasını takip eden bir Windows Forms masaüstü uygulaması.

Kullanıcılar: Planlamacı, saya tarafı, bant başındaki kişi, paketlemeci, depocu, üretim müdürü.

Ayrıntılı kapsam ve iş kuralları: [docs/kapsam.md](docs/kapsam.md)

Sınıf diyagramı: [docs/uml.md](docs/uml.md)

Senaryolar: [docs/senaryolar.md](docs/senaryolar.md)

Proje raporu: [docs/Proje_Raporu.pdf](docs/Proje_Raporu.pdf)

Tanıtım videosu: [docs/Proje_Tanitim.mp4](docs/Proje_Tanitim.mp4)

## Grup üyeleri

- Süleyman Efe Kaya (bireysel proje)

## Kullanılan teknolojiler

- C# / .NET 10, Windows Forms
- Visual Studio 2026
- Veri tabanı: bölümün MySQL 8.0 sunucusu, MySqlConnector 2.6.1

## Çözümün yapısı

| Proje | Katman | Sorumluluk |
|---|---|---|
| AyakkabiOtomasyonu | UI / WinForms | Girdiyi alır, servisi çağırır, sonucu gösterir |
| AyakkabiOtomasyonu.Entities | Model | ModelUretimi, Asorti (soyut), GarsonAsorti, MerdaneAsorti, KoliSatisi, IslemKaydi, UretimRaporu |
| AyakkabiOtomasyonu.BLL | İş mantığı | Kuralları uygular, veri erişimini çağırır |
| AyakkabiOtomasyonu.DAL | Veri erişimi | Kayıtları okur ve kaydeder |

## Proje panosu

GitHub Projects panosu: [Ayakkabı Otomasyonu](https://github.com/users/suleymanefekaya/projects/1)

## Kurulum

1. `AyakkabiOtomasyonu.slnx` dosyasını Visual Studio 2026 ile açın.
2. Başlangıç projesi olarak `AyakkabiOtomasyonu` seçili olsun.
3. Okul dışındaysanız üniversitenin VPN bağlantısını açın.
4. phpMyAdmin veya MySQL Workbench'te kendi veri tabanınızı seçip `database/01_Kurulum.sql` dosyasını çalıştırın. Örnek kayıtlarla başlamak isterseniz ardından `database/03_Ornek_Veri.sql` dosyasını çalıştırın.
5. `AyakkabiOtomasyonu` klasöründeki `appsettings.Ornek.json` dosyasını aynı klasöre `appsettings.Local.json` adıyla kopyalayıp sunucu, port, veri tabanı ve kullanıcı adını yazın.
6. F5 ile çalıştırın. Bilgiler ekrana dolu gelir; parolayı girip Bağlan'a basın.

`appsettings.Local.json` depoya girmez. Dosya yoksa bilgiler ekranda elle girilir. Parola hiçbir dosyaya yazılmaz, her açılışta elle girilir. Kayıtları veri tabanında görmek için `database/02_Kontrol.sql` kullanılır.

Bağlanmadan dene seçeneğinde kayıtlar bellekte tutulur ve program kapanınca silinir.

## Kullanım

1. **Planlamacı:** Model adını yazın, asortiyi seçin, saya çiftini girip Ekle'ye basın. Garson modellerin adının sonuna "2" eklenir.
2. **Saya Tarafı:** Modeli seçin, bant başına verilen çifti girip Bant başına ver'e basın.
3. **Bant Başı:** Banda gönderilen çifti girip Banda gönder'e basın.
4. **Paketleme:** Kapatılan koli sayısını girip Koli kapat'a basın. 1 koli 8 çifttir.
5. **Depo:** Müşteri adını ve koli sayısını girip Koli sat'a basın.
6. **Üretim Müdürü:** Toplamları ve satışları görün, Raporu kaydet ile metin dosyasına kaydedin.

Ana Ekran düğmesi üretim durumunu ve işlem geçmişini gösterir; modeller ada ve asortiye göre aranabilir. Yanlış girişler aynı ekranlardaki Geri al düğmesiyle, satışlar Depo ekranındaki Seçili satışı iptal et düğmesiyle geri alınır. Kurala uymayan girişlerde uyarı gösterilir ve kayıt değişmez.
