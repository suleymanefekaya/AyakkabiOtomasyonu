using AyakkabiOtomasyonu.Entities;
using MySqlConnector;

namespace AyakkabiOtomasyonu.DAL
{
    public class MySqlModelUretimiDeposu : IModelUretimiDeposu
    {
        private readonly MySqlBaglantisi _baglanti;

        public MySqlModelUretimiDeposu(MySqlBaglantisi baglanti)
        {
            _baglanti = baglanti;
        }

        public bool Ekle(ModelUretimi uretim)
        {
            using MySqlConnection baglanti = _baglanti.Ac();

            const string sql =
                "INSERT INTO model_uretimi (model_adi, asorti, tam_ad, saya_malzemesi_cift)" +
                " VALUES (@modelAdi, @asorti, @tamAd, @sayaCift);";

            using MySqlCommand komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@modelAdi", uretim.ModelAdi);
            komut.Parameters.AddWithValue("@asorti", uretim.Asorti.Ad);
            komut.Parameters.AddWithValue("@tamAd", uretim.TamAd);
            komut.Parameters.AddWithValue("@sayaCift", uretim.SayaMalzemesiCift);

            try
            {
                komut.ExecuteNonQuery();
                uretim.KayitBilgisiVer((int)komut.LastInsertedId, 1);
                return true;
            }
            catch (MySqlException ex) when (ex.Number == 1062)
            {
                return false;
            }
        }

        public void Guncelle(ModelUretimi uretim)
        {
            using MySqlConnection baglanti = _baglanti.Ac();

            const string sql =
                "UPDATE model_uretimi SET model_adi = @modelAdi, asorti = @asorti, tam_ad = @tamAd," +
                " saya_malzemesi_cift = @sayaCift, bant_basina_verilen_cift = @bantBasina," +
                " banda_gonderilen_cift = @banda, koliye_giren_cift = @koliye, surum = surum + 1" +
                " WHERE id = @id AND surum = @surum;";

            using MySqlCommand komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@modelAdi", uretim.ModelAdi);
            komut.Parameters.AddWithValue("@asorti", uretim.Asorti.Ad);
            komut.Parameters.AddWithValue("@tamAd", uretim.TamAd);
            komut.Parameters.AddWithValue("@sayaCift", uretim.SayaMalzemesiCift);
            komut.Parameters.AddWithValue("@bantBasina", uretim.BantBasinaVerilenCift);
            komut.Parameters.AddWithValue("@banda", uretim.BandaGonderilenCift);
            komut.Parameters.AddWithValue("@koliye", uretim.KoliyeGirenCift);
            komut.Parameters.AddWithValue("@id", uretim.Id);
            komut.Parameters.AddWithValue("@surum", uretim.Surum);

            if (komut.ExecuteNonQuery() != 1)
                throw new KayitDegistiHatasi();

            uretim.KayitBilgisiVer(uretim.Id, uretim.Surum + 1);
        }

        public void Sil(ModelUretimi uretim)
        {
            using MySqlConnection baglanti = _baglanti.Ac();

            const string sql = "DELETE FROM model_uretimi WHERE id = @id AND surum = @surum;";

            using MySqlCommand komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddWithValue("@id", uretim.Id);
            komut.Parameters.AddWithValue("@surum", uretim.Surum);

            if (komut.ExecuteNonQuery() != 1)
                throw new KayitDegistiHatasi();
        }

        public ModelUretimi[] Listele()
        {
            List<ModelUretimi> uretimler = new List<ModelUretimi>();
            using MySqlConnection baglanti = _baglanti.Ac();

            const string sql =
                "SELECT m.id, m.surum, m.model_adi, m.asorti, m.saya_malzemesi_cift," +
                " m.bant_basina_verilen_cift, m.banda_gonderilen_cift, m.koliye_giren_cift," +
                " (SELECT CAST(COALESCE(SUM(s.koli_sayisi), 0) AS SIGNED)" +
                " FROM koli_satisi AS s WHERE s.uretim_id = m.id) AS satilan_koli" +
                " FROM model_uretimi AS m ORDER BY m.id;";

            using MySqlCommand komut = new MySqlCommand(sql, baglanti);
            using MySqlDataReader okuyucu = komut.ExecuteReader();
            while (okuyucu.Read())
            {
                ModelUretimi uretim = new ModelUretimi(
                    okuyucu.GetString(2),
                    AsortiOlustur(okuyucu.GetString(3)),
                    okuyucu.GetInt32(4),
                    okuyucu.GetInt32(5),
                    okuyucu.GetInt32(6),
                    okuyucu.GetInt32(7),
                    okuyucu.GetInt32(8));

                uretim.KayitBilgisiVer(okuyucu.GetInt32(0), okuyucu.GetInt32(1));
                uretimler.Add(uretim);
            }

            return uretimler.ToArray();
        }

        private static Asorti AsortiOlustur(string ad)
        {
            if (ad == "Garson")
                return new GarsonAsorti();

            return new MerdaneAsorti();
        }
    }
}
