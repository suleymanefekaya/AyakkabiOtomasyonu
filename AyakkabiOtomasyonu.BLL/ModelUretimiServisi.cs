using AyakkabiOtomasyonu.DAL;
using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu.BLL
{
    public class ModelUretimiServisi
    {
        private readonly IModelUretimiDeposu _depo;
        private readonly IKoliSatisiDeposu _satisDeposu;
        private readonly List<IslemKaydi> _gecmis = new List<IslemKaydi>();

        public ModelUretimiServisi()
        {
            _depo = new ModelUretimiDeposu();
            _satisDeposu = new KoliSatisiDeposu();
        }

        public ModelUretimiServisi(string sunucu, uint port, string veritabani, string kullanici, string parola)
        {
            MySqlBaglantisi baglanti = new MySqlBaglantisi(sunucu, port, veritabani, kullanici, parola);
            _depo = new MySqlModelUretimiDeposu(baglanti);
            _satisDeposu = new MySqlKoliSatisiDeposu(baglanti, _depo);
        }

        public static BaglantiAyari BaglantiAyariniOku()
        {
            BaglantiAyariDeposu ayarDeposu = new BaglantiAyariDeposu();
            return ayarDeposu.Oku();
        }

        public static string HataAciklamasi(Exception hata)
        {
            return MySqlBaglantisi.HataAciklamasi(hata);
        }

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

            if (!_depo.Ekle(uretim))
                return false;

            _gecmis.Add(new IslemKaydi(uretim.TamAd, "Saya malzemesi girildi", uretim.SayaMalzemesiCift + " çift"));
            return true;
        }

        public bool ModelDuzelt(ModelUretimi uretim, string modelAdi, Asorti asorti, int sayaCift)
        {
            if (AyniModelVar(asorti.TamAdOlustur(modelAdi.Trim()), uretim))
                return false;

            if (!uretim.Duzelt(modelAdi, asorti, sayaCift))
                return false;

            _depo.Guncelle(uretim);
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

            _depo.Guncelle(uretim);
            _gecmis.Add(new IslemKaydi(uretim.TamAd, "Bant başına verildi", cift + " çift"));
            return true;
        }

        public bool BandaGonder(ModelUretimi uretim, int cift)
        {
            if (!uretim.BandaGonder(cift))
                return false;

            _depo.Guncelle(uretim);
            _gecmis.Add(new IslemKaydi(uretim.TamAd, "Banda gönderildi", cift + " çift"));
            return true;
        }

        public bool KoliKapat(ModelUretimi uretim, int koliSayisi)
        {
            if (!uretim.KoliKapat(koliSayisi))
                return false;

            _depo.Guncelle(uretim);
            _gecmis.Add(new IslemKaydi(uretim.TamAd, "Koli kapatıldı", koliSayisi + " koli (" + koliSayisi * uretim.KoliBasinaCift + " çift)"));
            return true;
        }

        public bool KoliSat(ModelUretimi uretim, string musteriAdi, int koliSayisi)
        {
            if (string.IsNullOrWhiteSpace(musteriAdi))
                return false;

            if (!uretim.KoliSat(koliSayisi))
                return false;

            _depo.Guncelle(uretim);
            KoliSatisi satis = new KoliSatisi(uretim, musteriAdi, koliSayisi);
            _satisDeposu.Ekle(satis);
            _gecmis.Add(new IslemKaydi(uretim.TamAd, "Koli satıldı: " + satis.MusteriAdi, koliSayisi + " koli (" + satis.CiftSayisi + " çift)"));
            return true;
        }

        public bool SayaEkle(ModelUretimi uretim, int cift)
        {
            if (!uretim.SayaEkle(cift))
                return false;

            _depo.Guncelle(uretim);
            _gecmis.Add(new IslemKaydi(uretim.TamAd, "Saya malzemesi eklendi", cift + " çift"));
            return true;
        }

        public bool SayaEksilt(ModelUretimi uretim, int cift)
        {
            if (!uretim.SayaEksilt(cift))
                return false;

            _depo.Guncelle(uretim);
            _gecmis.Add(new IslemKaydi(uretim.TamAd, "Saya malzemesi geri alındı", cift + " çift"));
            return true;
        }

        public bool SayayiGeriAl(ModelUretimi uretim, int cift)
        {
            if (!uretim.SayayiGeriAl(cift))
                return false;

            _depo.Guncelle(uretim);
            _gecmis.Add(new IslemKaydi(uretim.TamAd, "Bant başından geri alındı", cift + " çift"));
            return true;
        }

        public bool BanttanGeriAl(ModelUretimi uretim, int cift)
        {
            if (!uretim.BanttanGeriAl(cift))
                return false;

            _depo.Guncelle(uretim);
            _gecmis.Add(new IslemKaydi(uretim.TamAd, "Banttan geri alındı", cift + " çift"));
            return true;
        }

        public bool KoliGeriAc(ModelUretimi uretim, int koliSayisi)
        {
            if (!uretim.KoliGeriAc(koliSayisi))
                return false;

            _depo.Guncelle(uretim);
            _gecmis.Add(new IslemKaydi(uretim.TamAd, "Koli geri açıldı", koliSayisi + " koli (" + koliSayisi * uretim.KoliBasinaCift + " çift)"));
            return true;
        }

        public bool SatisIptal(KoliSatisi satis)
        {
            ModelUretimi uretim = satis.Uretim;

            if (!uretim.SatisiGeriAl(satis.KoliSayisi))
                return false;

            _depo.Guncelle(uretim);
            _satisDeposu.Sil(satis);
            _gecmis.Add(new IslemKaydi(uretim.TamAd, "Satış iptal edildi: " + satis.MusteriAdi, satis.KoliSayisi + " koli (" + satis.CiftSayisi + " çift)"));
            return true;
        }

        public ModelUretimi? ModelBul(string tamAd)
        {
            foreach (ModelUretimi kayitli in _depo.Listele())
            {
                if (BuyukHarfYap(kayitli.TamAd) == BuyukHarfYap(tamAd))
                    return kayitli;
            }

            return null;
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
                if (kayitli.Id != haric.Id && BuyukHarfYap(kayitli.TamAd) == BuyukHarfYap(tamAd))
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
