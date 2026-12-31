namespace AyakkabiOtomasyonu.Entities
{
    public class KoliSatisi
    {
        public int Id { get; private set; }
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
            : this(uretim, musteriAdi, koliSayisi, DateTime.Now)
        {
        }

        public KoliSatisi(ModelUretimi uretim, string musteriAdi, int koliSayisi, DateTime tarih)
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
            Tarih = tarih;
        }

        public void KayitBilgisiVer(int id)
        {
            Id = id;
        }
    }
}
