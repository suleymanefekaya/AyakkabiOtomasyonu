using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu.DAL
{
    public interface IModelUretimiDeposu
    {
        void Ekle(ModelUretimi uretim);
        void Sil(ModelUretimi uretim);
        ModelUretimi[] Listele();
    }
}
