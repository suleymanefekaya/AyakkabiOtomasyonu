using AyakkabiOtomasyonu.Entities;
using MySqlConnector;

namespace AyakkabiOtomasyonu.DAL
{
    public class MySqlKoliSatisiDeposu : IKoliSatisiDeposu
    {
        private readonly MySqlBaglantisi _baglanti;
        private readonly IModelUretimiDeposu _uretimDeposu;

        public MySqlKoliSatisiDeposu(MySqlBaglantisi baglanti, IModelUretimiDeposu uretimDeposu)
        {
            _baglanti = baglanti;
            _uretimDeposu = uretimDeposu;
        }

        public void Ekle(KoliSatisi satis)
        {
            using MySqlConnection baglanti = _baglanti.Ac();

            const string sql =
                "INSERT INTO koli_satisi (uretim_id, musteri_adi, koli_sayisi, tarih)" +
                " VALUES (@uretimId, @musteriAdi, @koliSayisi, @tarih);";

            using MySqlCommand komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@uretimId", satis.Uretim.Id);
            komut.Parameters.AddWithValue("@musteriAdi", satis.MusteriAdi);
            komut.Parameters.AddWithValue("@koliSayisi", satis.KoliSayisi);
            komut.Parameters.AddWithValue("@tarih", satis.Tarih);
            komut.ExecuteNonQuery();
            satis.KayitBilgisiVer((int)komut.LastInsertedId);
        }

        public void Sil(KoliSatisi satis)
        {
            using MySqlConnection baglanti = _baglanti.Ac();

            const string sql = "DELETE FROM koli_satisi WHERE id = @id;";

            using MySqlCommand komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@id", satis.Id);

            if (komut.ExecuteNonQuery() != 1)
                throw new KayitDegistiHatasi();
        }

        public KoliSatisi[] Listele()
        {
            ModelUretimi[] uretimler = _uretimDeposu.Listele();
            List<KoliSatisi> satislar = new List<KoliSatisi>();
            using MySqlConnection baglanti = _baglanti.Ac();

            const string sql = "SELECT id, uretim_id, musteri_adi, koli_sayisi, tarih FROM koli_satisi ORDER BY id;";

            using MySqlCommand komut = new MySqlCommand(sql, baglanti);
            using MySqlDataReader okuyucu = komut.ExecuteReader();
            while (okuyucu.Read())
            {
                int uretimId = okuyucu.GetInt32(1);

                foreach (ModelUretimi uretim in uretimler)
                {
                    if (uretim.Id == uretimId)
                    {
                        KoliSatisi satis = new KoliSatisi(uretim, okuyucu.GetString(2),
                            okuyucu.GetInt32(3), okuyucu.GetDateTime(4));
                        satis.KayitBilgisiVer(okuyucu.GetInt32(0));
                        satislar.Add(satis);
                    }
                }
            }

            return satislar.ToArray();
        }
    }
}
