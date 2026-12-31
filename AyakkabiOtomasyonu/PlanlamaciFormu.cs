using AyakkabiOtomasyonu.BLL;
using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu
{
    public partial class PlanlamaciFormu : Form
    {
        private readonly ModelUretimiServisi _servis;

        public PlanlamaciFormu(ModelUretimiServisi servis)
        {
            InitializeComponent();
            _servis = servis;

            Asorti[] asortiler = { new MerdaneAsorti(), new GarsonAsorti() };

            cmbAsorti.DisplayMember = nameof(Asorti.Ad);
            foreach (Asorti asorti in asortiler)
            {
                cmbAsorti.Items.Add(asorti);
            }

            lstModeller.DisplayMember = nameof(ModelUretimi.TamAd);
            ModelleriGoster(null);
        }

        private void btnEkle_Click(object? sender, EventArgs e)
        {
            string modelAdi = txtModelAdi.Text.Trim();
            if (modelAdi.Length == 0)
            {
                lblMesaj.Text = "Model adını girin.";
                return;
            }

            if (cmbAsorti.SelectedItem is not Asorti asorti)
            {
                lblMesaj.Text = "Asortiyi seçin.";
                return;
            }

            int sayaCift;
            if (!int.TryParse(txtSayaCift.Text, out sayaCift) || sayaCift <= 0)
            {
                lblMesaj.Text = "Saya çiftine sıfırdan büyük bir sayı girin.";
                return;
            }

            try
            {
                ModelUretimi uretim = new ModelUretimi(modelAdi, asorti, sayaCift);
                if (!_servis.ModelEkle(uretim))
                {
                    UstuneEkle(uretim.TamAd, sayaCift);
                    return;
                }

                ModelleriGoster(uretim);
                lblMesaj.Text = "Saya malzemesi kaydedildi.";
            }
            catch (Exception hata)
            {
                HatayiGoster(hata);
            }
        }

        private void UstuneEkle(string tamAd, int sayaCift)
        {
            ModelUretimi? kayitli = _servis.ModelBul(tamAd);
            if (kayitli == null)
            {
                lblMesaj.Text = "Bu model zaten kayıtlı: " + tamAd;
                return;
            }

            DialogResult cevap = MessageBox.Show(this,
                kayitli.TamAd + " zaten kayıtlı (" + kayitli.SayaMalzemesiCift + " çift). Üstüne " + sayaCift + " çift eklensin mi?",
                "Üstüne ekle", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            if (cevap != DialogResult.Yes)
            {
                lblMesaj.Text = "Ekleme yapılmadı.";
                return;
            }

            if (!_servis.SayaEkle(kayitli, sayaCift))
            {
                lblMesaj.Text = "Bu kadar çift eklenemez.";
                return;
            }

            ModelleriGoster(kayitli);
            lblMesaj.Text = sayaCift + " çift eklendi. Toplam: " + kayitli.SayaMalzemesiCift + " çift.";
        }

        private void btnDuzelt_Click(object? sender, EventArgs e)
        {
            if (lstModeller.SelectedItem is not ModelUretimi secili)
            {
                lblMesaj.Text = "Düzeltilecek modeli listeden seçin.";
                return;
            }

            string modelAdi = txtModelAdi.Text.Trim();
            if (modelAdi.Length == 0)
            {
                lblMesaj.Text = "Model adını girin.";
                return;
            }

            if (cmbAsorti.SelectedItem is not Asorti asorti)
            {
                lblMesaj.Text = "Asortiyi seçin.";
                return;
            }

            int sayaCift;
            if (!int.TryParse(txtSayaCift.Text, out sayaCift) || sayaCift <= 0)
            {
                lblMesaj.Text = "Saya çiftine sıfırdan büyük bir sayı girin.";
                return;
            }

            try
            {
                if (!_servis.ModelDuzelt(secili, modelAdi, asorti, sayaCift))
                {
                    lblMesaj.Text = secili.UretimBasladi
                        ? "Üretim başladı. Model ve asorti değişmez, saya çifti en az " + secili.BantBasinaVerilenCift + " olmalı."
                        : "Bu model zaten kayıtlı.";
                    return;
                }

                ModelleriGoster(secili);
                lblMesaj.Text = "Kayıt düzeltildi.";
            }
            catch (Exception hata)
            {
                HatayiGoster(hata);
            }
        }

        private void btnGeriAl_Click(object? sender, EventArgs e)
        {
            if (lstModeller.SelectedItem is not ModelUretimi secili)
            {
                lblMesaj.Text = "Çifti geri alınacak modeli listeden seçin.";
                return;
            }

            int cift;
            if (!int.TryParse(txtSayaCift.Text, out cift) || cift <= 0)
            {
                lblMesaj.Text = "Saya çiftine geri alınacak sayıyı girin.";
                return;
            }

            try
            {
                if (!_servis.SayaEksilt(secili, cift))
                {
                    lblMesaj.Text = cift == secili.SayaMalzemesiCift && !secili.UretimBasladi
                        ? "Çiftin tamamını geri almak için Sil'e basın."
                        : "Yalnızca bekleyen saya geri alınabilir: " + secili.BekleyenSaya + " çift. Fazlası için önce Saya Tarafı'ndan geri alın.";
                    return;
                }

                ModelleriGoster(secili);
                lblMesaj.Text = cift + " çift geri alındı. Kalan: " + secili.SayaMalzemesiCift + " çift.";
            }
            catch (Exception hata)
            {
                HatayiGoster(hata);
            }
        }

        private void btnSil_Click(object? sender, EventArgs e)
        {
            if (lstModeller.SelectedItem is not ModelUretimi secili)
            {
                lblMesaj.Text = "Silinecek modeli listeden seçin.";
                return;
            }

            if (secili.UretimBasladi)
            {
                lblMesaj.Text = "Üretimi başlayan model silinemez. Önce satışı iptal edin, sonra koli, bant ve saya girişlerini geri alın.";
                return;
            }

            DialogResult cevap = MessageBox.Show(this, secili.TamAd + " kaydı kalıcı olarak silinsin mi?",
                "Silme onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (cevap != DialogResult.Yes)
            {
                lblMesaj.Text = "Silme iptal edildi.";
                return;
            }

            try
            {
                _servis.ModelSil(secili);
                ModelleriGoster(null);
                lblMesaj.Text = "Kayıt silindi.";
            }
            catch (Exception hata)
            {
                HatayiGoster(hata);
            }
        }

        private void HatayiGoster(Exception hata)
        {
            lstModeller.Items.Clear();
            lblMesaj.Text = ModelUretimiServisi.HataAciklamasi(hata) + " Formu kapatıp yeniden açın, son durumu kontrol edin.";
        }

        private void lstModeller_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (lstModeller.SelectedItem is not ModelUretimi secili)
                return;

            txtModelAdi.Text = secili.ModelAdi;
            txtSayaCift.Text = secili.SayaMalzemesiCift.ToString();

            foreach (Asorti asorti in cmbAsorti.Items)
            {
                if (asorti.Ad == secili.Asorti.Ad)
                {
                    cmbAsorti.SelectedItem = asorti;
                    break;
                }
            }
        }

        private void cmbAsorti_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (cmbAsorti.SelectedItem is not Asorti asorti)
                return;

            lblDagilim.Text = "Koli dağılımı: " + asorti.NumaraDagilimi();
        }

        private void ModelleriGoster(ModelUretimi? secilecek)
        {
            lstModeller.Items.Clear();

            foreach (ModelUretimi uretim in _servis.Listele())
            {
                lstModeller.Items.Add(uretim);

                if (secilecek != null && uretim.Id == secilecek.Id)
                    lstModeller.SelectedItem = uretim;
            }
        }
    }
}
