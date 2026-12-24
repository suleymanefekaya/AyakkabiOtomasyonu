using AyakkabiOtomasyonu.DAL;
using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu.BLL
{
    public class ModelUretimiServisi
    {
        private ModelUretimiDeposu _depo = new ModelUretimiDeposu();

        public bool ModelEkle(ModelUretimi uretim)
        {
            foreach (ModelUretimi kayitli in _depo.Listele())
            {
                if (kayitli.TamAd == uretim.TamAd)
                    return false;
            }

            _depo.Ekle(uretim);
            return true;
        }

        public List<ModelUretimi> Listele()
        {
            return _depo.Listele();
        }
    }
}
