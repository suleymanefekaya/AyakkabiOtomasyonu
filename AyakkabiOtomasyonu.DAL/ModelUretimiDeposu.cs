using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu.DAL
{
    public class ModelUretimiDeposu
    {
        private List<ModelUretimi> _uretimler = new List<ModelUretimi>();

        public void Ekle(ModelUretimi uretim)
        {
            _uretimler.Add(uretim);
        }

        public List<ModelUretimi> Listele()
        {
            return _uretimler;
        }
    }
}
