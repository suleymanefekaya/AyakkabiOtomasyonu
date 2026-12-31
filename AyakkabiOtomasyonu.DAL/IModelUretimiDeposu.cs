using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu.DAL
{
    public interface IModelUretimiDeposu
    {
        bool Ekle(ModelUretimi uretim);
        void Guncelle(ModelUretimi uretim);
        void Sil(ModelUretimi uretim);
        ModelUretimi[] Listele();
    }
}
