# Proje kapsamı

## Uygulama ne yapar?

Ayakkabı fabrikasında bir modelin saya malzemesinin girilmesini, sayanın bant başına verilmesini, bant başından banda gönderilmesini ve banttan çıkan çiftlerin koliye girmesini takip eder.

## Kim kullanır?

| Kullanıcı | Uygulamada ne yapar? |
|---|---|
| Planlamacı | Verdiği saya malzemesinin çift sayısını elle girer (ör. Nize Airfry, 480 çift). |
| Saya tarafı | Banda iş gönderen kişiye verdiği çifti girer (ör. 120 çift). |
| Bant başındaki kişi | Banda gönderdiği çifti girer (ör. 120 çift). |
| Paketlemeci | Kapattığı koli sayısını girer (ör. 8 koli = 64 çift). |

## Örnek modeller

Her modelin hem Merdane hem Garson üretimi olur. Garson olanların adının sonuna "2" eklenir.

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

## Asortiler

1 koli = 8 çift. Bir modelin bütün kolileri aynı asortidedir.

| Asorti | Numaralar | Dağılım |
|---|---|---|
| Garson | 36-40 | 36-1, 37-2, 38-2, 39-2, 40-1 |
| Merdane | 40-44 | 40-1, 41-2, 42-2, 43-2, 44-1 |

## Sınıflar

| Sınıf | Açıklama |
|---|---|
| ModelUretimi | Model adı, asorti, saya malzemesi çifti; BantBasinaVer / BandaGonder / KoliKapat; tam ad (Garson ise sonuna "2"), bekleyen saya, bant başında bekleyen çift, banttaki çift, kapatılan koli |

## İş kuralları

1. **Bekleyen sayadan fazlası bant başına verilemez.**
   Örnek: 480 çiftin 360'ı bekliyor. 400 çiftlik giriş reddedilir.
2. **Bant başında bekleyenden fazlası banda gönderilemez.**
   Örnek: Bant başında 120 çift var. 150 çiftlik gönderim reddedilir.
3. **Bantta olandan fazla koli kapatılamaz.**
   Örnek: Bantta 56 çift var. 8 koli (64 çift) kapatma girişi reddedilir. 7 koli (56 çift) kabul edilir.
4. **Asorti yalnızca Garson veya Merdane olabilir.**
5. **Girilen sayılar sıfırdan büyük olmalı.**
