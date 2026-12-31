using MySqlConnector;

namespace AyakkabiOtomasyonu.DAL
{
    public class MySqlBaglantisi
    {
        private readonly string _baglantiDizesi;

        public MySqlBaglantisi(string sunucu, uint port, string veritabani, string kullanici, string parola)
        {
            MySqlConnectionStringBuilder ayar = new MySqlConnectionStringBuilder();
            ayar.Server = sunucu;
            ayar.Port = port;
            ayar.Database = veritabani;
            ayar.UserID = kullanici;
            ayar.Password = parola;
            ayar.CharacterSet = "utf8mb4";
            ayar.SslMode = MySqlSslMode.Preferred;
            ayar.ConnectionTimeout = 5;
            ayar.DefaultCommandTimeout = 5;

            _baglantiDizesi = ayar.ConnectionString;
        }

        public MySqlConnection Ac()
        {
            MySqlConnection baglanti = new MySqlConnection(_baglantiDizesi);
            baglanti.Open();
            return baglanti;
        }

        public static string HataAciklamasi(Exception hata)
        {
            if (hata is KayitDegistiHatasi)
                return hata.Message;

            if (hata is MySqlException mysql)
            {
                switch (mysql.Number)
                {
                    case 1045:
                        return "Kullanıcı adı veya parola yanlış.";
                    case 1044:
                    case 1142:
                        return "Bu veri tabanı için yetkiniz yok. Veri tabanı adını kontrol edin.";
                    case 1049:
                        return "Veri tabanı bulunamadı. Adını kontrol edin.";
                    case 1146:
                        return "Tablolar bulunamadı. Önce database/01_Kurulum.sql dosyasını çalıştırın.";
                    case 1062:
                        return "Bu model zaten kayıtlı.";
                    case 1042:
                    case 2002:
                    case 2003:
                        return "Sunucuya ulaşılamadı. Sunucuyu ve portu kontrol edin. Okul dışındaysanız VPN açık olmalı.";
                    default:
                        return "Veri tabanı hatası (" + mysql.Number + ").";
                }
            }

            return "İşlem tamamlanamadı.";
        }
    }
}
