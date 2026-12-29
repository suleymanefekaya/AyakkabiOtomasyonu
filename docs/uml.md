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
        +Duzelt(string modelAdi, Asorti asorti, int sayaMalzemesiCift) bool
        +BantBasinaVer(int cift) bool
        +BandaGonder(int cift) bool
        +KoliKapat(int koliSayisi) bool
        +KoliSat(int koliSayisi) bool
    }
    class KoliSatisi {
        +ModelUretimi Uretim
        +string MusteriAdi
        +int KoliSayisi
        +DateTime Tarih
        +int CiftSayisi
    }
    class IslemKaydi {
        +string ModelAdi
        +string Islem
        +string Miktar
    }
    class IModelUretimiDeposu {
        <<interface>>
        +Ekle(ModelUretimi uretim) void
        +Sil(ModelUretimi uretim) void
        +Listele() ModelUretimi[]
    }
    class IKoliSatisiDeposu {
        <<interface>>
        +Ekle(KoliSatisi satis) void
        +Listele() KoliSatisi[]
    }
    class ModelUretimiDeposu
    class KoliSatisiDeposu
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
        +SatislariAl() KoliSatisi[]
    }

    Asorti <|-- GarsonAsorti
    Asorti <|-- MerdaneAsorti
    ModelUretimi --> Asorti
    KoliSatisi --> ModelUretimi
    IModelUretimiDeposu <|.. ModelUretimiDeposu
    IKoliSatisiDeposu <|.. KoliSatisiDeposu
    ModelUretimiDeposu o-- ModelUretimi
    KoliSatisiDeposu o-- KoliSatisi
    ModelUretimiServisi --> IModelUretimiDeposu
    ModelUretimiServisi --> IKoliSatisiDeposu
    ModelUretimiServisi o-- IslemKaydi
```

Formlar (AnaForm, PlanlamaciFormu, SayaFormu, BantBasiFormu, PaketlemeFormu, DepoFormu) işlemleri `ModelUretimiServisi` üzerinden yapar; depolara doğrudan erişmez.
