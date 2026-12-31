SELECT DATABASE() AS secili_veritabani;

SELECT id, tam_ad, asorti, saya_malzemesi_cift, bant_basina_verilen_cift, banda_gonderilen_cift, koliye_giren_cift
FROM model_uretimi
ORDER BY id;

SELECT s.id, s.tarih, s.musteri_adi, m.tam_ad, s.koli_sayisi
FROM koli_satisi AS s
INNER JOIN model_uretimi AS m ON m.id = s.uretim_id
ORDER BY s.id;
