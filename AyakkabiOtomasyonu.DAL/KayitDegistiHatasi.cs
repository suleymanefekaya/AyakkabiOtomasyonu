namespace AyakkabiOtomasyonu.DAL
{
    public class KayitDegistiHatasi : Exception
    {
        public KayitDegistiHatasi() : base("Kayıt başka bir yerde değişmiş veya silinmiş. İşlem yapılmadı.")
        {
        }
    }
}
