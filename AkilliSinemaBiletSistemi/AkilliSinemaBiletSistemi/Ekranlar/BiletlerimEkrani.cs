using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using SinemaCekirdek.Modeller;
using SinemaCekirdek.Veritabani;
using static AkilliSinemaBiletSistemi.Arayuz.Tema;

namespace AkilliSinemaBiletSistemi.Ekranlar
{
    public class BiletlerimEkrani : EkranTabani
    {
        private readonly BiletRepository _biletRepo;
        private GridControl grdBiletler;
        private GridView grvBiletler;
        private LabelControl lblDurum;
        private Kullanici _kullanici;

        public BiletlerimEkrani(BiletRepository biletRepo)
        {
            _biletRepo = biletRepo;
            ArayuzuKur();
        }

        // Giriş yapılınca kullanıcı, çıkış yapılınca null verilir.
        public void KullaniciAyarla(Kullanici kullanici)
        {
            _kullanici = kullanici;
            grdBiletler.DataSource = null;
        }

        public override void EkranAcildi()
        {
            if (_kullanici != null)
                BiletleriYukle();
        }

        private void ArayuzuKur()
        {
            grdBiletler = new GridControl { Dock = DockStyle.Fill };
            grvBiletler = new GridView(grdBiletler);
            grdBiletler.MainView = grvBiletler;
            grvBiletler.OptionsBehavior.Editable = false;
            grvBiletler.OptionsView.ShowGroupPanel = false;
            grvBiletler.OptionsView.EnableAppearanceEvenRow = true;
            grvBiletler.Appearance.EvenRow.BackColor = Color.FromArgb(248, 250, 252);
            grvBiletler.Appearance.EvenRow.Options.UseBackColor = true;
            BaslikStiliUygula(grvBiletler);

            var pnlBaslik = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.White };
            var lblBaslik = new LabelControl { Text = "Biletlerim", Location = new Point(16, 14) };
            lblBaslik.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblDurum = new LabelControl { Location = new Point(16, 48) };
            pnlBaslik.Controls.AddRange(new Control[] { lblBaslik, lblDurum });

            Controls.Add(grdBiletler);
            Controls.Add(pnlBaslik);
        }

        private void BiletleriYukle()
        {
            try
            {
                var liste = _biletRepo.BiletleriGetir(_kullanici.MusteriId);
                grdBiletler.DataSource = liste;
                lblDurum.Text = liste.Count == 0
                    ? $"{_kullanici.AdSoyad}, henüz biletin yok."
                    : $"{_kullanici.AdSoyad} adına {liste.Count} bilet var.";

                BiletGridiniAyarla();
            }
            catch (Exception ex)
            {
                HataGoster("Biletler yüklenemedi", ex);
            }
        }

        private void BiletGridiniAyarla()
        {
            if (grvBiletler.Columns.Count == 0)
                return;

            grvBiletler.Columns["BiletId"].Visible = false;
            grvBiletler.Columns["FilmAd"].Caption = "Film";
            grvBiletler.Columns["SalonAd"].Caption = "Salon";
            grvBiletler.Columns["BaslangicZamani"].Caption = "Seans";
            grvBiletler.Columns["BaslangicZamani"].DisplayFormat.FormatType = FormatType.DateTime;
            grvBiletler.Columns["BaslangicZamani"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            grvBiletler.Columns["Koltuk"].Caption = "Koltuk";
            grvBiletler.Columns["Fiyat"].Caption = "Fiyat (TL)";
            grvBiletler.Columns["Fiyat"].DisplayFormat.FormatType = FormatType.Numeric;
            grvBiletler.Columns["Fiyat"].DisplayFormat.FormatString = "N2";
            grvBiletler.Columns["SatisZamani"].Caption = "Satın alma";
            grvBiletler.Columns["SatisZamani"].DisplayFormat.FormatType = FormatType.DateTime;
            grvBiletler.Columns["SatisZamani"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            grvBiletler.BestFitColumns();
        }
    }
}