namespace AyakkabiOtomasyonu.Entities
{
    public class ModelUretimi
    {
        public int Id { get; private set; }
        public int Surum { get; private set; }
        public string ModelAdi { get; private set; }
        public Asorti Asorti { get; private set; }
        public int SayaMalzemesiCift { get; private set; }

        public int BantBasinaVerilenCift { get; private set; }
        public int BandaGonderilenCift { get; private set; }
        public int KoliyeGirenCift { get; private set; }
        public int SatilanKoli { get; private set; }

        public string TamAd
        {
            get
            {
                return Asorti.TamAdOlustur(ModelAdi);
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

        public int DepodakiKoli
        {
            get
            {
                return KapatilanKoli - SatilanKoli;
            }
        }

        public bool UretimBasladi
        {
            get
            {
                return BantBasinaVerilenCift > 0;
            }
        }

        public ModelUretimi(string modelAdi, Asorti asorti, int sayaMalzemesiCift)
        {
            if (string.IsNullOrWhiteSpace(modelAdi))
            {
                throw new ArgumentException(
                    "Model adı zorunludur.");
            }

            if (sayaMalzemesiCift <= 0)
            {
                throw new ArgumentException(
                    "Saya malzemesi çift sayısı sıfırdan büyük olmalıdır.");
            }

            ModelAdi = modelAdi.Trim();
            Asorti = asorti;
            SayaMalzemesiCift = sayaMalzemesiCift;
            BantBasinaVerilenCift = 0;
            BandaGonderilenCift = 0;
            KoliyeGirenCift = 0;
            SatilanKoli = 0;
        }

        public ModelUretimi(string modelAdi, Asorti asorti, int sayaMalzemesiCift,
            int bantBasinaVerilenCift, int bandaGonderilenCift, int koliyeGirenCift, int satilanKoli)
            : this(modelAdi, asorti, sayaMalzemesiCift)
        {
            BantBasinaVerilenCift = bantBasinaVerilenCift;
            BandaGonderilenCift = bandaGonderilenCift;
            KoliyeGirenCift = koliyeGirenCift;
            SatilanKoli = satilanKoli;
        }

        public void KayitBilgisiVer(int id, int surum)
        {
            Id = id;
            Surum = surum;
        }

        public bool Duzelt(string modelAdi, Asorti asorti, int sayaMalzemesiCift)
        {
            if (string.IsNullOrWhiteSpace(modelAdi) || sayaMalzemesiCift <= 0)
                return false;

            if (sayaMalzemesiCift < BantBasinaVerilenCift)
                return false;

            if (UretimBasladi && (modelAdi.Trim() != ModelAdi || asorti.Ad != Asorti.Ad))
                return false;

            ModelAdi = modelAdi.Trim();
            Asorti = asorti;
            SayaMalzemesiCift = sayaMalzemesiCift;
            return true;
        }

        public bool SayaEkle(int cift)
        {
            if (cift <= 0)
                return false;

            if (cift > int.MaxValue - SayaMalzemesiCift)
                return false;

            SayaMalzemesiCift = SayaMalzemesiCift + cift;
            return true;
        }

        public bool SayaEksilt(int cift)
        {
            if (cift <= 0)
                return false;

            if (cift > BekleyenSaya || cift >= SayaMalzemesiCift)
                return false;

            SayaMalzemesiCift = SayaMalzemesiCift - cift;
            return true;
        }

        public bool SayayiGeriAl(int cift)
        {
            if (cift <= 0)
                return false;

            if (cift > BantBasindaBekleyenCift)
                return false;

            BantBasinaVerilenCift = BantBasinaVerilenCift - cift;
            return true;
        }

        public bool BanttanGeriAl(int cift)
        {
            if (cift <= 0)
                return false;

            if (cift > BanttakiCift)
                return false;

            BandaGonderilenCift = BandaGonderilenCift - cift;
            return true;
        }

        public bool KoliGeriAc(int koliSayisi)
        {
            if (koliSayisi <= 0)
                return false;

            if (koliSayisi > DepodakiKoli)
                return false;

            KoliyeGirenCift = KoliyeGirenCift - koliSayisi * KoliBasinaCift;
            return true;
        }

        public bool SatisiGeriAl(int koliSayisi)
        {
            if (koliSayisi <= 0)
                return false;

            if (koliSayisi > SatilanKoli)
                return false;

            SatilanKoli = SatilanKoli - koliSayisi;
            return true;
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

            if (koliSayisi > BanttakiCift / KoliBasinaCift)
                return false;

            KoliyeGirenCift = KoliyeGirenCift + koliSayisi * KoliBasinaCift;
            return true;
        }

        public bool KoliSat(int koliSayisi)
        {
            if (koliSayisi <= 0)
                return false;

            if (koliSayisi > DepodakiKoli)
                return false;

            SatilanKoli = SatilanKoli + koliSayisi;
            return true;
        }
    }
}
