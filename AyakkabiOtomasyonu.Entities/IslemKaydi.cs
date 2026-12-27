namespace AyakkabiOtomasyonu.Entities
{
    public class IslemKaydi
    {
        public string ModelAdi { get; }
        public string Islem { get; }
        public string Miktar { get; }

        public IslemKaydi(string modelAdi, string islem, string miktar)
        {
            ModelAdi = modelAdi;
            Islem = islem;
            Miktar = miktar;
        }
    }
}
