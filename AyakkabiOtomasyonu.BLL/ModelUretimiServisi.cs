using AyakkabiOtomasyonu.DAL;
using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu.BLL
{
    public class ModelUretimiServisi
    {
        private readonly IModelUretimiDeposu _depo = new ModelUretimiDeposu();
        private readonly IKoliSatisiDeposu _satisDeposu = new KoliSatisiDeposu();
        private readonly List<IslemKaydi> _gecmis = new List<IslemKaydi>();

        public ModelUretimi[] Listele()
        {
            return _depo.Listele();
        }

        public ModelUretimi[] Ara(string aranan, string asortiAdi)
        {
            string metin = BuyukHarfYap(aranan);
            List<ModelUretimi> bulunanlar = new List<ModelUretimi>();

            foreach (ModelUretimi uretim in _depo.Listele())
            {
                bool asortiUygun = asortiAdi.Length == 0 || uretim.Asorti.Ad == asortiAdi;

                if (asortiUygun && BuyukHarfYap(uretim.TamAd).Contains(metin))
                    bulunanlar.Add(uretim);
            }

            return bulunanlar.ToArray();
        }

        public IslemKaydi[] GecmisiAl()
        {
            return _gecmis.ToArray();
        }

        public bool ModelEkle(ModelUretimi uretim)
        {
            if (AyniModelVar(uretim.TamAd, uretim))
                return false;

            _depo.Ekle(uretim);
            _gecmis.Add(new IslemKaydi(uretim.TamAd, "Saya malzemesi girildi", uretim.SayaMalzemesiCift + " çift"));
            return true;
        }

        public bool ModelDuzelt(ModelUretimi uretim, string modelAdi, Asorti asorti, int sayaCift)
        {
            if (AyniModelVar(asorti.TamAdOlustur(modelAdi.Trim()), uretim))
                return false;

            if (!uretim.Duzelt(modelAdi, asorti, sayaCift))
                return false;

            _gecmis.Add(new IslemKaydi(uretim.TamAd, "Kayıt düzeltildi", uretim.SayaMalzemesiCift + " çift"));
            return true;
        }

        public bool ModelSil(ModelUretimi uretim)
        {
            if (uretim.UretimBasladi)
                return false;

            _depo.Sil(uretim);
            _gecmis.Add(new IslemKaydi(uretim.TamAd, "Kayıt silindi", uretim.SayaMalzemesiCift + " çift"));
            return true;
        }

        public bool BantBasinaVer(ModelUretimi uretim, int cift)
        {
            if (!uretim.BantBasinaVer(cift))
                return false;

            _gecmis.Add(new IslemKaydi(uretim.TamAd, "Bant başına verildi", cift + " çift"));
            return true;
        }

        public bool BandaGonder(ModelUretimi uretim, int cift)
        {
            if (!uretim.BandaGonder(cift))
                return false;

            _gecmis.Add(new IslemKaydi(uretim.TamAd, "Banda gönderildi", cift + " çift"));
            return true;
        }

        public bool KoliKapat(ModelUretimi uretim, int koliSayisi)
        {
            if (!uretim.KoliKapat(koliSayisi))
                return false;

            _gecmis.Add(new IslemKaydi(uretim.TamAd, "Koli kapatıldı", koliSayisi + " koli (" + koliSayisi * uretim.KoliBasinaCift + " çift)"));
            return true;
        }

        public bool KoliSat(ModelUretimi uretim, string musteriAdi, int koliSayisi)
        {
            if (string.IsNullOrWhiteSpace(musteriAdi))
                return false;

            if (!uretim.KoliSat(koliSayisi))
                return false;

            KoliSatisi satis = new KoliSatisi(uretim, musteriAdi, koliSayisi);
            _satisDeposu.Ekle(satis);
            _gecmis.Add(new IslemKaydi(uretim.TamAd, "Koli satıldı: " + satis.MusteriAdi, koliSayisi + " koli (" + satis.CiftSayisi + " çift)"));
            return true;
        }

        public KoliSatisi[] SatislariAl()
        {
            return _satisDeposu.Listele();
        }

        public UretimRaporu RaporAl()
        {
            return new UretimRaporu(Listele(), SatislariAl());
        }

        private bool AyniModelVar(string tamAd, ModelUretimi haric)
        {
            foreach (ModelUretimi kayitli in _depo.Listele())
            {
                if (kayitli != haric && BuyukHarfYap(kayitli.TamAd) == BuyukHarfYap(tamAd))
                    return true;
            }

            return false;
        }

        // ı ve İ harfleri I sayılır; böylece büyük/küçük harf farkı aramayı etkilemez.
        private static string BuyukHarfYap(string yazi)
        {
            string sonuc = "";

            foreach (char harf in yazi.Trim())
            {
                if (harf == 'ı' || harf == 'İ')
                    sonuc = sonuc + 'I';
                else
                    sonuc = sonuc + harf;
            }

            return sonuc.ToUpperInvariant();
        }
    }
}
