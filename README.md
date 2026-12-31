# Ayakkabı Üreticileri İçin Otomasyon Sistemi

IYZ2209 Nesne Yönelimli Programlama dönem projesi (2026–2027 Güz), grup G03.

## Amaç

Ayakkabı fabrikasında bir modelin saya malzemesinin girilmesini, sayanın bant başına verilmesini, bant başından banda gönderilmesini ve banttan çıkan çiftlerin koliye girmesini ve kolilerin müşteriye satılmasını takip eden bir Windows Forms masaüstü uygulaması.

Kullanıcılar: Planlamacı, saya tarafı, bant başındaki kişi, paketlemeci, depocu, üretim müdürü.

Ayrıntılı kapsam ve iş kuralları: [docs/kapsam.md](docs/kapsam.md)

Sınıf diyagramı: [docs/uml.md](docs/uml.md)

Senaryolar: [docs/senaryolar.md](docs/senaryolar.md)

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

GitHub Projects pano bağlantısı: (eklenecek)

## Kurulum

1. `AyakkabiOtomasyonu.slnx` dosyasını Visual Studio 2026 ile açın.
2. Başlangıç projesi olarak `AyakkabiOtomasyonu` seçili olsun.
3. Okul dışındaysanız üniversitenin VPN bağlantısını açın.
4. phpMyAdmin veya MySQL Workbench'te kendi veri tabanınızı seçip `database/01_Kurulum.sql` dosyasını çalıştırın.
5. F5 ile çalıştırın. Açılan ekrana sunucu, port, veri tabanı, kullanıcı adı ve parolayı girip Bağlan'a basın.

Bağlantı bilgileri ve parola hiçbir dosyaya yazılmaz, her açılışta elle girilir. Kayıtları veri tabanında görmek için `database/02_Kontrol.sql` kullanılır.

Bağlanmadan dene seçeneğinde kayıtlar bellekte tutulur ve program kapanınca silinir.
