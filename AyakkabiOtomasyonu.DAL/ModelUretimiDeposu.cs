using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu.DAL
{
    public class ModelUretimiDeposu : IModelUretimiDeposu
    {
        private readonly List<ModelUretimi> _uretimler = new List<ModelUretimi>();

        public void Ekle(ModelUretimi uretim)
        {
            _uretimler.Add(uretim);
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
