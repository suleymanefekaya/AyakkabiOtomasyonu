# Proje kapsamı

## Uygulama ne yapar?

Ayakkabı fabrikasında bir modelin saya malzemesinin girilmesini, sayanın bant başına verilmesini, bant başından banda gönderilmesini ve banttan çıkan çiftlerin koliye girmesini ve kolilerin müşteriye satılmasını takip eder.

## Kim kullanır?

| Kullanıcı | Uygulamada ne yapar? |
|---|---|
| Planlamacı | Model adını ve verdiği saya malzemesinin çift sayısını elle girer (ör. Nize Airfry, 480 çift). |
| Saya tarafı | Banda iş gönderen kişiye verdiği çifti girer (ör. 120 çift). |
| Bant başındaki kişi | Banda gönderdiği çifti girer (ör. 120 çift). |
| Paketlemeci | Kapattığı koli sayısını girer (ör. 8 koli = 64 çift). |
| Depocu | Müşteri adını ve müşteriye satılan koli sayısını girer (ör. 5 koli). |
| Üretim müdürü | Bütün modellerin toplamını ve satışları görür, raporu dosyaya kaydeder. |

## Örnek modeller

Programda hazır model yoktur, model adlarını planlamacı kendisi yazar. Aşağıdakiler yalnızca örnektir. Her modelin hem Merdane hem Garson üretimi olur. Garson olanların adının sonuna "2" eklenir.

| Model | Merdane (40-44) | Garson (36-40) |
|---|---|---|
| Nize Airfry | Nize Airfry | Nize Airfry 2 |
| Pura Terfi | Pura Terfi | Pura Terfi 2 |
| Abidas Tren | Abidas Tren | Abidas Tren 2 |

## Örnek akış: Nize Airfry 2 (Garson)

| Adım | Giriş | Bekleyen saya | Bant başında | Bantta | Kapatılan koli |
|---|---|---|---|---|---|
| 1 | Planlamacı 480 çiftlik saya malzemesi girdi | 480 | 0 | 0 | 0 |
| 2 | Saya tarafı 120 çifti bant başına verdi | 360 | 120 | 0 | 0 |
| 3 | Bant başı 120 çifti banda gönderdi | 360 | 0 | 120 | 0 |
| 4 | Paketlemeci 8 koli kapattı (64 çift) | 360 | 0 | 56 | 8 |

Ardından depocu bir müşteriye 5 koli satarsa depoda 3 koli kalır.

## Asortiler

1 koli = 8 çift. Bir modelin bütün kolileri aynı asortidedir.

| Asorti | Numaralar | Dağılım |
|---|---|---|
| Garson | 36-40 | 36-1, 37-2, 38-2, 39-2, 40-1 |
| Merdane | 40-44 | 40-1, 41-2, 42-2, 43-2, 44-1 |

## Sınıflar

| Sınıf | Açıklama |
|---|---|
| ModelUretimi | Model adı, asorti, saya malzemesi çifti; Duzelt / SayaEkle / BantBasinaVer / BandaGonder / KoliKapat / KoliSat ve geri alma metotları; tam ad, bekleyen saya, bant başında bekleyen çift, banttaki çift, kapatılan, depodaki ve satılan koli |
| Asorti (soyut) | Asortinin adı; NumaraDagilimi (abstract), TamAdOlustur (virtual) |
| GarsonAsorti : Asorti | Garson dağılımı; model adının sonuna "2" ekler |
| MerdaneAsorti : Asorti | Merdane dağılımı; model adını değiştirmez |
| KoliSatisi | Bir satış: model, müşteri adı, koli sayısı, tarih |
| IslemKaydi | İşlem geçmişinin bir satırı: model, işlem, miktar |
| UretimRaporu | Bütün modellerin toplamları; RaporSatirlari |
| IModelUretimiDeposu (arayüz) | Ekle, Guncelle, Sil, Listele |
| ModelUretimiDeposu : IModelUretimiDeposu | Kayıtları bellekte tutar (Bağlanmadan dene) |
| MySqlModelUretimiDeposu : IModelUretimiDeposu | Kayıtları MySQL'de tutar |
| IKoliSatisiDeposu (arayüz) | Ekle, Sil, Listele |
| KoliSatisiDeposu : IKoliSatisiDeposu | Satışları bellekte tutar (Bağlanmadan dene) |
| MySqlKoliSatisiDeposu : IKoliSatisiDeposu | Satışları MySQL'de tutar |
| MySqlBaglantisi | Bağlantıyı açar, hata kodlarını açıklar |
| BaglantiAyari | Sunucu, port, veri tabanı ve kullanıcı adı |
| BaglantiAyariDeposu | Bağlantı ayarını appsettings.Local.json dosyasından okur |
| KayitDegistiHatasi : Exception | Kayıt başka bir yerde değiştiyse oluşur |
| ModelUretimiServisi | Formların çağırdığı işlemler; aynı model kontrolü, arama ve işlem geçmişi |

## Formlar

| Form | Kim kullanır? | Ne yapar? |
|---|---|---|
| BaglantiFormu | Herkes | Veri tabanı bilgilerini ayar dosyasından getirir, parolayı alır ve bağlanır |
| AnaForm | Herkes | Diğer formları kendi penceresinin içinde gösterir; üretim durumunu ve işlem geçmişini gösterir; model adına ve asortiye göre arama yapar |
| PlanlamaciFormu | Planlamacı | Saya malzemesi kaydı ekler, kayıtlı modelin üstüne çift ekler, çift geri alır, düzeltir, siler |
| SayaFormu | Saya tarafı | Bant başına verilen çifti girer, geri alır |
| BantBasiFormu | Bant başındaki kişi | Banda gönderilen çifti girer, geri alır |
| PaketlemeFormu | Paketlemeci | Kapatılan koliyi girer, geri açar |
| DepoFormu | Depocu | Müşteriye koli satar; satışları listeler, iptal eder |
| MudurFormu | Üretim müdürü | Üretim raporunu gösterir, metin dosyasına kaydeder |

## Tablolar

| Tablo | Ne tutar? |
|---|---|
| model_uretimi | Her satır bir modelin üretimi. tam_ad benzersizdir. |
| koli_satisi | Her satır bir satış. uretim_id ile model_uretimi tablosuna bağlıdır; bir modelin birden çok satışı olabilir. |

Bekleyen saya, banttaki çift ve depodaki koli gibi değerler tabloda tutulmaz, hesaplanır. İşlem geçmişi yalnızca program açıkken tutulur.

## İş kuralları

1. **Bekleyen sayadan fazlası bant başına verilemez.**
   Örnek: 480 çiftin 360'ı bekliyor. 400 çiftlik giriş reddedilir.
2. **Bant başında bekleyenden fazlası banda gönderilemez.**
   Örnek: Bant başında 120 çift var. 150 çiftlik gönderim reddedilir.
3. **Bantta olandan fazla koli kapatılamaz.**
   Örnek: Bantta 56 çift var. 8 koli (64 çift) kapatma girişi reddedilir. 7 koli (56 çift) kabul edilir.
4. **Asorti yalnızca Garson veya Merdane olabilir.**
5. **Girilen sayılar sıfırdan büyük olmalı.**
6. **Aynı model ve asorti ikinci kez kaydedilemez.** Büyük/küçük harf farkı yeni model sayılmaz. Onay verilirse girilen çift kayıtlı modelin üstüne eklenir.
7. **Üretimi başlayan model silinemez.** Üretim, ilk çift bant başına verilince başlar. Bütün girişler geri alınırsa model silinebilir.
8. **Üretimi başlayan modelin adı ve asortisi değiştirilemez; saya çifti, bant başına verilen çiftin altına indirilemez.**
   Örnek: 120 çift bant başına verildi. Saya çiftini 100 yapma girişi reddedilir.
9. **Depoda olandan fazla koli satılamaz.** Depodaki koli = kapatılan koli - satılan koli.
   Örnek: Depoda 3 koli var. 4 kolilik satış reddedilir.
10. **Kayıt başka bir yerde değiştiyse eski bilgiyle kaydedilemez.** Tablodaki surum değeri her kayıtta artar, eşleşmezse işlem yapılmaz.
11. **Yalnızca bir sonraki adıma geçmemiş miktar geri alınabilir.** Geri alma sondan başa yapılır: satış, koli, bant, saya.
    Örnek: 8 koli kapatıldı, 5'i satıldı. Yalnızca 3 koli geri açılabilir; satış iptal edilirse 8 koli de geri açılabilir.
