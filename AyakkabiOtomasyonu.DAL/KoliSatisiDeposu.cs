using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu.DAL
{
    public class KoliSatisiDeposu : IKoliSatisiDeposu
    {
        private readonly List<KoliSatisi> _satislar = new List<KoliSatisi>();
        private int _sonId = 0;

        public void Ekle(KoliSatisi satis)
        {
            _sonId = _sonId + 1;
            satis.KayitBilgisiVer(_sonId);
            _satislar.Add(satis);
        }

        public void Sil(KoliSatisi satis)
        {
            _satislar.Remove(satis);
        }

        public KoliSatisi[] Listele()
        {
            return _satislar.ToArray();
        }
    }
}
