using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu.DAL
{
    public class ModelUretimiDeposu : IModelUretimiDeposu
    {
        private readonly List<ModelUretimi> _uretimler = new List<ModelUretimi>();
        private int _sonId = 0;

        public bool Ekle(ModelUretimi uretim)
        {
            _sonId = _sonId + 1;
            uretim.KayitBilgisiVer(_sonId, 1);
            _uretimler.Add(uretim);
            return true;
        }

        public void Guncelle(ModelUretimi uretim)
        {
            uretim.KayitBilgisiVer(uretim.Id, uretim.Surum + 1);
        }

        public void Sil(ModelUretimi uretim)
        {
            _uretimler.Remove(uretim);
        }

        public ModelUretimi[] Listele()
        {
            return _uretimler.ToArray();
        }
    }
}
