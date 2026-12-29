namespace AyakkabiOtomasyonu.Entities
{
    public class KoliSatisi
    {
        public ModelUretimi Uretim { get; }
        public string MusteriAdi { get; }
        public int KoliSayisi { get; }
        public DateTime Tarih { get; }

        public int CiftSayisi
        {
            get
            {
                return KoliSayisi * Uretim.KoliBasinaCift;
            }
        }

        public KoliSatisi(ModelUretimi uretim, string musteriAdi, int koliSayisi)
        {
            if (string.IsNullOrWhiteSpace(musteriAdi))
            {
                throw new ArgumentException(
                    "Müşteri adı zorunludur.");
            }

            if (koliSayisi <= 0)
            {
                throw new ArgumentException(
                    "Koli sayısı sıfırdan büyük olmalıdır.");
            }

            Uretim = uretim;
            MusteriAdi = musteriAdi.Trim();
            KoliSayisi = koliSayisi;
            Tarih = DateTime.Now;
        }
    }
}
