using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu.DAL
{
    public interface IKoliSatisiDeposu
    {
        void Ekle(KoliSatisi satis);
        void Sil(KoliSatisi satis);
        KoliSatisi[] Listele();
    }
}
