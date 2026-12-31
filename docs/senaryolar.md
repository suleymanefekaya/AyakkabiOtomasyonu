# Senaryolar

Senaryolar sırayla uygulanır; her biri bir öncekinin bıraktığı yerden devam eder. Boş tablolarla ya da Bağlanmadan dene seçeneğiyle başlanır. Aşağıdaki sonuçlar Bağlanmadan dene seçeneğiyle alınmıştır.

| No | Senaryo | Tür | Sonuç |
|---|---|---|---|
| 1 | Sayadan satışa ana akış | Başarılı | Geçti |
| 2 | Bekleyen sayadan fazlasını verme | Başarısız giriş | Reddedildi |
| 3 | Bantta olandan fazla koli kapatma | Başarısız giriş | Reddedildi |
| 4 | Depoda olandan fazla koli satma | Başarısız giriş | Reddedildi |
| 5 | Aynı modeli ikinci kez kaydetme | Onay istenir | Geçti |
| 6 | Üretimi başlayan modeli silme | Başarısız giriş | Reddedildi |
| 7 | Üretimi başlamayan modeli düzeltme | Başarılı | Geçti |
| 8 | Model arama | Başarılı | Geçti |
| 9 | Üretim raporunu kaydetme | Başarılı | Geçti |
| 10 | Kayıtlı modelin üstüne çift ekleme | Başarılı | Geçti |
| 11 | Depoda olandan fazla koliyi geri açma | Başarısız giriş | Reddedildi |
| 12 | Bütün girişleri geri alıp modeli silme | Başarılı | Geçti |
| 13 | Planlamacının fazla girdiği çifti geri alması | Başarılı | Geçti |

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
- **Soru:** Üstüne 200 çift eklensin mi? Hayır seçilir.
- **Mesaj:** "Ekleme yapılmadı."
- **Durum:** Listede tek kayıt kalır, saya malzemesi 480 çift olarak kalır.

## 6. Üretimi başlayan modeli silme

- **Giriş:** Planlamacı formunda Nize Airfry 2 seçilip Sil'e basılır.
- **Mesaj:** "Üretimi başlayan model silinemez. Önce satışı iptal edin, sonra koli, bant ve saya girişlerini geri alın."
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

## 10. Kayıtlı modelin üstüne çift ekleme

- **Giriş:** Planlamacı formunda Nize Airfry, Garson, 120 çift girilip Ekle'ye basılır, soruya Evet denir.
- **Mesaj:** "120 çift eklendi. Toplam: 600 çift."
- **Durum:** Bekleyen saya 480 çift olur.

## 11. Depoda olandan fazla koliyi geri açma

- **Giriş:** Paketleme formunda 4 yazılıp Geri al'a basılır (depoda 3 koli).
- **Mesaj:** "Yalnızca depodaki koli geri açılabilir: 3 koli."
- **Durum:** Depoda 3 koli kalır.

## 12. Bütün girişleri geri alıp modeli silme

| Adım | Form | Giriş | Beklenen sonuç |
|---|---|---|---|
| 1 | Depo | Satış seçilir, iptal edilir | Depoda 8, satılan 0 koli |
| 2 | Paketleme | 8 koli, Geri al | Bantta 120 çift |
| 3 | Bant Başı | 120 çift, Geri al | Bant başında 120 çift |
| 4 | Saya Tarafı | 120 çift, Geri al | Bekleyen saya 600 çift |
| 5 | Planlamacı | Sil, Evet | Kayıt silinir |

## 13. Planlamacının fazla girdiği çifti geri alması

Bu senaryo boş kayıtla başlar.

- **Giriş:** Abidas Tren, Merdane, 720 çift eklenir. Model listeden seçilir, 120 yazılıp Geri al'a basılır.
- **Mesaj:** "120 çift geri alındı. Kalan: 600 çift."
- **Durum:** Saya malzemesi 600 çift olur.
