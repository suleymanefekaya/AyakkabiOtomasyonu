# UML sınıf diyagramı

```mermaid
classDiagram
    direction TB

    class Asorti {
        <<abstract>>
        +string Ad
        +NumaraDagilimi()* string
        +TamAdOlustur(string modelAdi) string
    }
    class GarsonAsorti {
        +NumaraDagilimi() string
        +TamAdOlustur(string modelAdi) string
    }
    class MerdaneAsorti {
        +NumaraDagilimi() string
    }
    class ModelUretimi {
        +int Id
        +int Surum
        +string ModelAdi
        +Asorti Asorti
        +int SayaMalzemesiCift
        +int BantBasinaVerilenCift
        +int BandaGonderilenCift
        +int KoliyeGirenCift
        +int SatilanKoli
        +string TamAd
        +int KoliBasinaCift
        +int BekleyenSaya
        +int BantBasindaBekleyenCift
        +int BanttakiCift
        +int KapatilanKoli
        +int DepodakiKoli
        +bool UretimBasladi
        +KayitBilgisiVer(int id, int surum) void
        +Duzelt(string modelAdi, Asorti asorti, int sayaMalzemesiCift) bool
        +SayaEkle(int cift) bool
        +BantBasinaVer(int cift) bool
        +BandaGonder(int cift) bool
        +KoliKapat(int koliSayisi) bool
        +KoliSat(int koliSayisi) bool
        +SayaEksilt(int cift) bool
        +SayayiGeriAl(int cift) bool
        +BanttanGeriAl(int cift) bool
        +KoliGeriAc(int koliSayisi) bool
        +SatisiGeriAl(int koliSayisi) bool
    }
    class KoliSatisi {
        +int Id
        +ModelUretimi Uretim
        +string MusteriAdi
        +int KoliSayisi
        +DateTime Tarih
        +int CiftSayisi
        +KayitBilgisiVer(int id) void
    }
    class IslemKaydi {
        +string ModelAdi
        +string Islem
        +string Miktar
    }
    class UretimRaporu {
        -ModelUretimi[] _uretimler
        -KoliSatisi[] _satislar
        +int ToplamSayaCift
        +int ToplamBekleyenSaya
        +int ToplamBantBasinda
        +int ToplamBantta
        +int ToplamKapatilanKoli
        +int ToplamDepodakiKoli
        +int ToplamSatilanKoli
        +UretimleriAl() ModelUretimi[]
        +SatislariAl() KoliSatisi[]
        +RaporSatirlari() string[]
    }
    class IModelUretimiDeposu {
        <<interface>>
        +Ekle(ModelUretimi uretim) bool
        +Guncelle(ModelUretimi uretim) void
        +Sil(ModelUretimi uretim) void
        +Listele() ModelUretimi[]
    }
    class IKoliSatisiDeposu {
        <<interface>>
        +Ekle(KoliSatisi satis) void
        +Sil(KoliSatisi satis) void
        +Listele() KoliSatisi[]
    }
    class ModelUretimiDeposu
    class KoliSatisiDeposu
    class MySqlModelUretimiDeposu
    class MySqlKoliSatisiDeposu
    class BaglantiAyari {
        +string Sunucu
        +int Port
        +string Veritabani
        +string Kullanici
    }
    class BaglantiAyariDeposu {
        +Oku() BaglantiAyari
    }
    class MySqlBaglantisi {
        -string _baglantiDizesi
        +Ac() MySqlConnection
        +HataAciklamasi(Exception hata)$ string
    }
    class ModelUretimiServisi {
        +Listele() ModelUretimi[]
        +Ara(string aranan, string asortiAdi) ModelUretimi[]
        +GecmisiAl() IslemKaydi[]
        +ModelEkle(ModelUretimi uretim) bool
        +ModelDuzelt(ModelUretimi uretim, string modelAdi, Asorti asorti, int sayaCift) bool
        +ModelSil(ModelUretimi uretim) bool
        +BantBasinaVer(ModelUretimi uretim, int cift) bool
        +BandaGonder(ModelUretimi uretim, int cift) bool
        +KoliKapat(ModelUretimi uretim, int koliSayisi) bool
        +KoliSat(ModelUretimi uretim, string musteriAdi, int koliSayisi) bool
        +SayaEkle(ModelUretimi uretim, int cift) bool
        +SayaEksilt(ModelUretimi uretim, int cift) bool
        +SayayiGeriAl(ModelUretimi uretim, int cift) bool
        +BanttanGeriAl(ModelUretimi uretim, int cift) bool
        +KoliGeriAc(ModelUretimi uretim, int koliSayisi) bool
        +SatisIptal(KoliSatisi satis) bool
        +ModelBul(string tamAd) ModelUretimi
        +SatislariAl() KoliSatisi[]
        +RaporAl() UretimRaporu
    }

    Asorti <|-- GarsonAsorti
    Asorti <|-- MerdaneAsorti
    ModelUretimi --> Asorti
    KoliSatisi "0..*" --> "1" ModelUretimi
    IModelUretimiDeposu <|.. ModelUretimiDeposu
    IKoliSatisiDeposu <|.. KoliSatisiDeposu
    IModelUretimiDeposu <|.. MySqlModelUretimiDeposu
    IKoliSatisiDeposu <|.. MySqlKoliSatisiDeposu
    MySqlModelUretimiDeposu --> MySqlBaglantisi
    BaglantiAyariDeposu ..> BaglantiAyari
    ModelUretimiServisi ..> BaglantiAyariDeposu
    MySqlKoliSatisiDeposu --> MySqlBaglantisi
    MySqlKoliSatisiDeposu --> IModelUretimiDeposu
    ModelUretimiDeposu o-- ModelUretimi
    KoliSatisiDeposu o-- KoliSatisi
    ModelUretimiServisi --> IModelUretimiDeposu
    ModelUretimiServisi --> IKoliSatisiDeposu
    ModelUretimiServisi o-- IslemKaydi
    ModelUretimiServisi ..> UretimRaporu
    UretimRaporu o-- ModelUretimi
    UretimRaporu o-- KoliSatisi
```

Formlar (BaglantiFormu, AnaForm, PlanlamaciFormu, SayaFormu, BantBasiFormu, PaketlemeFormu, DepoFormu, MudurFormu) işlemleri `ModelUretimiServisi` üzerinden yapar; depolara doğrudan erişmez.
