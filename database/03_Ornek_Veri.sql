INSERT IGNORE INTO model_uretimi
    (model_adi, asorti, tam_ad, saya_malzemesi_cift, bant_basina_verilen_cift, banda_gonderilen_cift, koliye_giren_cift)
VALUES
    ('Nize Airfry', 'Garson', 'Nize Airfry 2', 480, 120, 120, 64),
    ('Pura Terfi', 'Merdane', 'Pura Terfi', 240, 0, 0, 0),
    ('Abidas Tren', 'Merdane', 'Abidas Tren', 600, 80, 40, 0);

INSERT INTO koli_satisi (uretim_id, musteri_adi, koli_sayisi, tarih)
SELECT m.id, 'Örnek Müşteri', 5, NOW()
FROM model_uretimi AS m
WHERE m.tam_ad = 'Nize Airfry 2'
  AND m.koliye_giren_cift >= 40
  AND NOT EXISTS (SELECT 1 FROM koli_satisi AS s WHERE s.uretim_id = m.id);
