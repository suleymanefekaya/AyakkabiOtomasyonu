CREATE TABLE IF NOT EXISTS model_uretimi (
    id INT NOT NULL AUTO_INCREMENT,
    model_adi VARCHAR(100) NOT NULL,
    asorti VARCHAR(20) NOT NULL,
    tam_ad VARCHAR(110) NOT NULL,
    saya_malzemesi_cift INT NOT NULL,
    bant_basina_verilen_cift INT NOT NULL DEFAULT 0,
    banda_gonderilen_cift INT NOT NULL DEFAULT 0,
    koliye_giren_cift INT NOT NULL DEFAULT 0,
    surum INT NOT NULL DEFAULT 1,
    PRIMARY KEY (id),
    CONSTRAINT uq_model_uretimi_tam_ad UNIQUE (tam_ad)
) ENGINE=InnoDB
  DEFAULT CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_as_ci;

CREATE TABLE IF NOT EXISTS koli_satisi (
    id INT NOT NULL AUTO_INCREMENT,
    uretim_id INT NOT NULL,
    musteri_adi VARCHAR(100) NOT NULL,
    koli_sayisi INT NOT NULL,
    tarih DATETIME NOT NULL,
    PRIMARY KEY (id),
    CONSTRAINT fk_koli_satisi_uretim FOREIGN KEY (uretim_id) REFERENCES model_uretimi (id)
) ENGINE=InnoDB
  DEFAULT CHARACTER SET utf8mb4
  COLLATE utf8mb4_0900_as_ci;
