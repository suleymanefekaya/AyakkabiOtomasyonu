using AyakkabiOtomasyonu.BLL;
using AyakkabiOtomasyonu.Entities;

namespace AyakkabiOtomasyonu
{
    public partial class PaketlemeFormu : Form
    {
        private readonly ModelUretimiServisi _servis;

        public PaketlemeFormu(ModelUretimiServisi servis)
        {
            InitializeComponent();
            _servis = servis;

            cmbUretim.DisplayMember = nameof(ModelUretimi.TamAd);
            foreach (ModelUretimi uretim in _servis.Listele())
            {
                cmbUretim.Items.Add(uretim);
            }
        }

        private void btnKoliKapat_Click(object? sender, EventArgs e)
        {
            if (cmbUretim.SelectedItem is not ModelUretimi secili)
            {
                lblMesaj.Text = "Önce modeli seçin.";
                return;
            }

            int koliSayisi;
            if (!int.TryParse(txtKoliSayisi.Text, out koliSayisi) || koliSayisi <= 0)
            {
                lblMesaj.Text = "Koli sayısına sıfırdan büyük bir sayı girin.";
                return;
            }

            if (!_servis.KoliKapat(secili, koliSayisi))
            {
                lblMesaj.Text = "Bantta bu kadar koliye yetecek çift yok.";
                return;
            }

            txtKoliSayisi.Clear();
            lblMesaj.Text = koliSayisi + " koli (" + koliSayisi * secili.KoliBasinaCift + " çift) kapatıldı.";
            DurumuGoster();
        }

        private void cmbUretim_SelectedIndexChanged(object? sender, EventArgs e)
        {
            DurumuGoster();
        }

        private void DurumuGoster()
        {
            if (cmbUretim.SelectedItem is not ModelUretimi secili)
                return;

            lblDurum.Text = "Bantta: " + secili.BanttakiCift + " çift, kapatılan: " + secili.KapatilanKoli + " koli (" + secili.KoliyeGirenCift + " çift)"
                + Environment.NewLine + "Koli dağılımı: " + secili.Asorti.NumaraDagilimi();
        }
    }
}
