using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu.DAL
{
    public class KoliSatisiDeposu : IKoliSatisiDeposu
    {
        private readonly List<KoliSatisi> _satislar = new List<KoliSatisi>();

        public void Ekle(KoliSatisi satis)
        {
            _satislar.Add(satis);
        }

        public KoliSatisi[] Listele()
        {
            return _satislar.ToArray();
        }
    }
}
