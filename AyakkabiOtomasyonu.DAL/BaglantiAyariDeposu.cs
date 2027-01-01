using System.Text.Json;
using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu.DAL
{
    public class BaglantiAyariDeposu
    {
        public BaglantiAyari Oku()
        {
            string dosyaYolu = Path.Combine(AppContext.BaseDirectory, "appsettings.Local.json");

            if (!File.Exists(dosyaYolu))
                return new BaglantiAyari();

            string metin = File.ReadAllText(dosyaYolu);
            BaglantiAyari? ayar = JsonSerializer.Deserialize<BaglantiAyari>(metin);

            if (ayar == null)
                return new BaglantiAyari();

            return ayar;
        }
    }
}