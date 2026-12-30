# Senaryolar

Senaryolar sırayla uygulanır; her biri bir öncekinin bıraktığı yerden devam eder. Program boş açılır.

| No | Senaryo | Tür | Sonuç |
|---|---|---|---|
| 1 | Sayadan satışa ana akış | Başarılı | Geçti |
| 2 | Bekleyen sayadan fazlasını verme | Başarısız giriş | Reddedildi |
| 3 | Bantta olandan fazla koli kapatma | Başarısız giriş | Reddedildi |
| 4 | Depoda olandan fazla koli satma | Başarısız giriş | Reddedildi |
| 5 | Aynı modeli ikinci kez kaydetme | Başarısız giriş | Reddedildi |
| 6 | Üretimi başlayan modeli silme | Başarısız giriş | Reddedildi |
| 7 | Üretimi başlamayan modeli düzeltme | Başarılı | Geçti |
| 8 | Model arama | Başarılı | Geçti |
| 9 | Üretim raporunu kaydetme | Başarılı | Geçti |

## 1. Sayadan satışa ana akış

| Adım | Form | Giriş | Beklenen sonuç |
|---|---|---|---|
| 1 | Planlamacı | Nize Airfry, Garson, 480 çift | Model "Nize Airfry 2" adıyla kaydedilir |
| 2 | Saya Tarafı | 120 çift | Bekleyen saya 360 çift |
| 3 | Bant Başı | 120 çift | Bant başında 0, bantta 120 çift |
| 4 | Paketleme | 8 koli | 64 çift koliye girer, bantta 56 çift kalır |
| 5 | Depo | Örnek Müşteri, 5 koli | Depoda 3 koli kalır, satılan 5 koli |

## 2. Bekleyen sayadan fazlasını verme

- **Giriş:** Saya Tarafı formunda 400 çift (bekleyen 360 çift).
- **Mesaj:** "Bekleyen sayadan fazlası verilemez."
- **Durum:** Bekleyen saya 360 çift olarak kalır.

## 3. Bantta olandan fazla koli kapatma

- **Giriş:** Paketleme formunda 8 koli, yani 64 çift (bantta 56 çift).
- **Mesaj:** "Bantta bu kadar koliye yetecek çift yok."
- **Durum:** Bantta 56 çift, kapatılan 8 koli olarak kalır.

## 4. Depoda olandan fazla koli satma

- **Giriş:** Depo formunda 4 koli (depoda 3 koli).
- **Mesaj:** "Depoda bu kadar koli yok."
- **Durum:** Depoda 3 koli kalır, satış listesine kayıt eklenmez.

## 5. Aynı modeli ikinci kez kaydetme

- **Giriş:** Planlamacı formunda NIZE AIRFRY, Garson, 200 çift.
- **Mesaj:** "Bu model zaten kayıtlı: NIZE AIRFRY 2"
- **Durum:** Listede tek kayıt kalır.

## 6. Üretimi başlayan modeli silme

- **Giriş:** Planlamacı formunda Nize Airfry 2 seçilip Sil'e basılır.
- **Mesaj:** "Üretimi başlayan model silinemez."
- **Durum:** Kayıt listede kalır.

## 7. Üretimi başlamayan modeli düzeltme

- **Giriş:** Pura Terfi, Merdane, 160 çift eklenir; saya çifti 240 yapılıp Düzelt'e basılır.
- **Mesaj:** "Kayıt düzeltildi."
- **Durum:** Saya malzemesi 240 çift olur.

## 8. Model arama

- **Giriş:** Ana formdaki arama kutusuna "nize" yazılır.
- **Durum:** Tabloda yalnızca Nize Airfry 2 görünür.

## 9. Üretim raporunu kaydetme

- **Giriş:** Üretim Müdürü formunda Raporu kaydet'e basılır, dosya yeri seçilir.
- **Mesaj:** "Rapor kaydedildi."
- **Durum:** Metin dosyasında toplam 720 çift saya, 8 koli kapatılan, 3 koli depoda, 5 koli satılan yazar.
