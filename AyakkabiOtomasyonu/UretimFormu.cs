using AyakkabiOtomasyonu.BLL;
using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu
{
    public partial class UretimFormu : Form
    {
        private ModelUretimiServisi _servis = new ModelUretimiServisi();

        public UretimFormu()
        {
            InitializeComponent();

            cmbModelAdi.Items.Add("Nize Airfry");
            cmbModelAdi.Items.Add("Pura Terfi");
            cmbModelAdi.Items.Add("Abidas Tren");

            cmbAsorti.Items.Add("Merdane");
            cmbAsorti.Items.Add("Garson");

            cmbUretim.DisplayMember = nameof(ModelUretimi.TamAd);
        }

        private void btnModelEkle_Click(object? sender, EventArgs e)
        {
            string modelAdi = cmbModelAdi.Text.Trim();
            if (modelAdi.Length == 0)
            {
                lblMesaj.Text = "Model adını girin.";
                return;
            }

            if (cmbAsorti.SelectedItem is not string asortiAdi)
            {
                lblMesaj.Text = "Asortiyi seçin.";
                return;
            }

            int sayaCift = SayiOku(txtSayaCift.Text);
            if (sayaCift <= 0)
            {
                lblMesaj.Text = "Saya çiftine sıfırdan büyük bir sayı girin.";
                return;
            }

            ModelUretimi uretim = new ModelUretimi(modelAdi, asortiAdi, sayaCift);
            if (!_servis.ModelEkle(uretim))
            {
                lblMesaj.Text = "Bu model ve asorti zaten kayıtlı.";
                return;
            }

            lstGecmis.Items.Add(uretim.TamAd + " saya malzemesi girildi: " + sayaCift + " çift");
            lblMesaj.Text = "Saya malzemesi kaydedildi.";
            ModelleriYenile(uretim);
        }

        private void btnBantBasinaVer_Click(object? sender, EventArgs e)
        {
            if (cmbUretim.SelectedItem is not ModelUretimi secili)
            {
                lblMesaj.Text = "Önce üretimdeki modeli seçin.";
                return;
            }

            int cift = SayiOku(txtBantBasinaCift.Text);
            if (cift <= 0)
            {
                lblMesaj.Text = "Çift sayısına sıfırdan büyük bir sayı girin.";
                return;
            }

            if (!secili.BantBasinaVer(cift))
            {
                lblMesaj.Text = "Bekleyen sayadan fazlası verilemez. Bekleyen saya: " + secili.BekleyenSaya + " çift";
                return;
            }

            lstGecmis.Items.Add(secili.TamAd + " bant başına verildi: " + cift + " çift");
            lblMesaj.Text = "Bant başına verme kaydedildi.";
            DurumuGoster();
        }

        private void btnBandaGonder_Click(object? sender, EventArgs e)
        {
            if (cmbUretim.SelectedItem is not ModelUretimi secili)
            {
                lblMesaj.Text = "Önce üretimdeki modeli seçin.";
                return;
            }

            int cift = SayiOku(txtBandaCift.Text);
            if (cift <= 0)
            {
                lblMesaj.Text = "Çift sayısına sıfırdan büyük bir sayı girin.";
                return;
            }

            if (!secili.BandaGonder(cift))
            {
                lblMesaj.Text = "Bant başında bekleyenden fazlası gönderilemez. Bant başında: " + secili.BantBasindaBekleyenCift + " çift";
                return;
            }

            lstGecmis.Items.Add(secili.TamAd + " banda gönderildi: " + cift + " çift");
            lblMesaj.Text = "Banda gönderme kaydedildi.";
            DurumuGoster();
        }

        private void btnKoliKapat_Click(object? sender, EventArgs e)
        {
            if (cmbUretim.SelectedItem is not ModelUretimi secili)
            {
                lblMesaj.Text = "Önce üretimdeki modeli seçin.";
                return;
            }

            int koliSayisi = SayiOku(txtKoliSayisi.Text);
            if (koliSayisi <= 0)
            {
                lblMesaj.Text = "Koli sayısına sıfırdan büyük bir sayı girin.";
                return;
            }

            if (!secili.KoliKapat(koliSayisi))
            {
                lblMesaj.Text = "Bantta yeterli çift yok. Bantta: " + secili.BanttakiCift + " çift";
                return;
            }

            lstGecmis.Items.Add(secili.TamAd + " koli kapatıldı: " + koliSayisi + " koli (" + koliSayisi * secili.KoliBasinaCift + " çift)");
            lblMesaj.Text = "Koli kapatma kaydedildi.";
            DurumuGoster();
        }

        private void cmbUretim_SelectedIndexChanged(object? sender, EventArgs e)
        {
            DurumuGoster();
        }

        private void ModelleriYenile(ModelUretimi secilecek)
        {
            cmbUretim.Items.Clear();

            foreach (ModelUretimi uretim in _servis.Listele())
            {
                cmbUretim.Items.Add(uretim);
            }

            cmbUretim.SelectedItem = secilecek;
        }

        private void DurumuGoster()
        {
            if (cmbUretim.SelectedItem is not ModelUretimi secili)
            {
                lblDurum.Text = "Seçili model yok.";
                return;
            }

            lblDurum.Text = secili.Aciklama() + Environment.NewLine + "Asorti dağılımı: " + secili.AsortiDagilimi();
        }

        private int SayiOku(string metin)
        {
            int sayi;
            if (!int.TryParse(metin.Trim(), out sayi))
                return 0;

            return sayi;
        }

        private void cmbModelAdi_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
