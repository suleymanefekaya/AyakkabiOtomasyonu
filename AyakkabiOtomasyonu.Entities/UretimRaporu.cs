namespace AyakkabiOtomasyonu.Entities
{
    public class UretimRaporu
    {
        private readonly ModelUretimi[] _uretimler;
        private readonly KoliSatisi[] _satislar;

        public int ToplamSayaCift { get; private set; }
        public int ToplamBekleyenSaya { get; private set; }
        public int ToplamBantBasinda { get; private set; }
        public int ToplamBantta { get; private set; }
        public int ToplamKapatilanKoli { get; private set; }
        public int ToplamDepodakiKoli { get; private set; }
        public int ToplamSatilanKoli { get; private set; }

        public UretimRaporu(ModelUretimi[] uretimler, KoliSatisi[] satislar)
        {
            _uretimler = uretimler;
            _satislar = satislar;

            foreach (ModelUretimi uretim in _uretimler)
            {
                ToplamSayaCift = ToplamSayaCift + uretim.SayaMalzemesiCift;
                ToplamBekleyenSaya = ToplamBekleyenSaya + uretim.BekleyenSaya;
                ToplamBantBasinda = ToplamBantBasinda + uretim.BantBasindaBekleyenCift;
                ToplamBantta = ToplamBantta + uretim.BanttakiCift;
                ToplamKapatilanKoli = ToplamKapatilanKoli + uretim.KapatilanKoli;
                ToplamDepodakiKoli = ToplamDepodakiKoli + uretim.DepodakiKoli;
                ToplamSatilanKoli = ToplamSatilanKoli + uretim.SatilanKoli;
            }
        }

        public ModelUretimi[] UretimleriAl()
        {
            return _uretimler;
        }

        public KoliSatisi[] SatislariAl()
        {
            return _satislar;
        }

        public string[] RaporSatirlari()
        {
            List<string> satirlar = new List<string>();

            satirlar.Add("GENEL TOPLAM");
            satirlar.Add("Saya malzemesi: " + ToplamSayaCift + " çift");
            satirlar.Add("Bekleyen saya: " + ToplamBekleyenSaya + " çift");
            satirlar.Add("Bant başında: " + ToplamBantBasinda + " çift");
            satirlar.Add("Bantta: " + ToplamBantta + " çift");
            satirlar.Add("Kapatılan: " + ToplamKapatilanKoli + " koli");
            satirlar.Add("Depoda: " + ToplamDepodakiKoli + " koli");
            satirlar.Add("Satılan: " + ToplamSatilanKoli + " koli");

            satirlar.Add("");
            satirlar.Add("MODELLER");
            foreach (ModelUretimi uretim in _uretimler)
            {
                satirlar.Add(uretim.TamAd + " (" + uretim.Asorti.Ad + "): "
                    + uretim.SayaMalzemesiCift + " çift saya, "
                    + uretim.BanttakiCift + " çift bantta, "
                    + uretim.KapatilanKoli + " koli kapatıldı, "
                    + uretim.DepodakiKoli + " koli depoda");
            }

            satirlar.Add("");
            satirlar.Add("SATIŞLAR");
            foreach (KoliSatisi satis in _satislar)
            {
                satirlar.Add(satis.Tarih + " - " + satis.MusteriAdi + ": "
                    + satis.Uretim.TamAd + ", "
                    + satis.KoliSayisi + " koli (" + satis.CiftSayisi + " çift)");
            }

            return satirlar.ToArray();
        }
    }
}
