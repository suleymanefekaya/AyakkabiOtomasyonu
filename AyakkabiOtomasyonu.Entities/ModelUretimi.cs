namespace AyakkabiOtomasyonu.Entities
{
    public class ModelUretimi
    {
        public string ModelAdi { get; }
        public string AsortiAdi { get; }
        public int SayaMalzemesiCift { get; }

        public int BantBasinaVerilenCift { get; private set; }
        public int BandaGonderilenCift { get; private set; }
        public int KoliyeGirenCift { get; private set; }

        public string TamAd
        {
            get
            {
                if (AsortiAdi == "Garson")
                    return $"{ModelAdi} 2";

                return ModelAdi;
            }
        }

        public int KoliBasinaCift
        {
            get
            {
                return 8;
            }
        }

        public int BekleyenSaya
        {
            get
            {
                return SayaMalzemesiCift - BantBasinaVerilenCift;
            }
        }

        public int BantBasindaBekleyenCift
        {
            get
            {
                return BantBasinaVerilenCift - BandaGonderilenCift;
            }
        }

        public int BanttakiCift
        {
            get
            {
                return BandaGonderilenCift - KoliyeGirenCift;
            }
        }

        public int KapatilanKoli
        {
            get
            {
                return KoliyeGirenCift / KoliBasinaCift;
            }
        }

        public ModelUretimi(string modelAdi, string asortiAdi, int sayaMalzemesiCift)
        {
            if (string.IsNullOrWhiteSpace(modelAdi)
                || string.IsNullOrWhiteSpace(asortiAdi))
            {
                throw new ArgumentException(
                    "Model adı ve asorti zorunludur.");
            }

            if (asortiAdi.Trim() != "Garson"
                && asortiAdi.Trim() != "Merdane")
            {
                throw new ArgumentException(
                    "Asorti Garson veya Merdane olmalıdır.");
            }

            if (sayaMalzemesiCift <= 0)
            {
                throw new ArgumentException(
                    "Saya malzemesi çift sayısı sıfırdan büyük olmalıdır.");
            }

            ModelAdi = modelAdi.Trim();
            AsortiAdi = asortiAdi.Trim();
            SayaMalzemesiCift = sayaMalzemesiCift;
            BantBasinaVerilenCift = 0;
            BandaGonderilenCift = 0;
            KoliyeGirenCift = 0;
        }

        public bool BantBasinaVer(int cift)
        {
            if (cift <= 0)
                return false;

            if (cift > BekleyenSaya)
                return false;

            BantBasinaVerilenCift = BantBasinaVerilenCift + cift;
            return true;
        }

        public bool BandaGonder(int cift)
        {
            if (cift <= 0)
                return false;

            if (cift > BantBasindaBekleyenCift)
                return false;

            BandaGonderilenCift = BandaGonderilenCift + cift;
            return true;
        }

        public bool KoliKapat(int koliSayisi)
        {
            if (koliSayisi <= 0)
                return false;

            int cift = koliSayisi * KoliBasinaCift;

            if (cift > BanttakiCift)
                return false;

            KoliyeGirenCift = KoliyeGirenCift + cift;
            return true;
        }

        public string AsortiDagilimi()
        {
            if (AsortiAdi == "Garson")
                return "36-1 37-2 38-2 39-2 40-1";

            return "40-1 41-2 42-2 43-2 44-1";
        }

        public string Aciklama()
        {
            return $"{TamAd} | {AsortiAdi} | Saya malzemesi: {SayaMalzemesiCift} | Bekleyen saya: {BekleyenSaya} | Bant başında: {BantBasindaBekleyenCift} | Bantta: {BanttakiCift} | Kapatılan: {KapatilanKoli} koli ({KoliyeGirenCift} çift)";
        }
    }
}
