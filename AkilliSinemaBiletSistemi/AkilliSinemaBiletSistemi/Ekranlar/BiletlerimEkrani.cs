using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using SinemaCekirdek.Veritabani;
using static AkilliSinemaBiletSistemi.Arayuz.Tema;

namespace AkilliSinemaBiletSistemi.Ekranlar
{
    public class BiletlerimEkrani : EkranTabani
    {
        private readonly BiletRepository _biletRepo;
        private GridControl grdBiletler;
        private GridView grvBiletler;
        private TextEdit txtAramaEposta;

        public BiletlerimEkrani(BiletRepository biletRepo)
        {
            _biletRepo = biletRepo;
            ArayuzuKur();
        }

        public void EpostaAyarla(string eposta)
        {
            txtAramaEposta.Text = eposta;
        }

        public override void EkranAcildi()
        {
            if (txtAramaEposta.Text.Trim().Length > 0)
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

            var pnlArama = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.White };
            var lblArama = new LabelControl { Text = "Biletlerinizi görmek için e-posta adresinizi girin", Location = new Point(16, 12) };
            txtAramaEposta = GirisOlustur(new Point(16, 36), 320);

            var btnAra = BirincilButon("Biletlerimi Göster", new Point(350, 32), new Size(200, 34));
            btnAra.Click += (s, e) => BiletleriYukle();

            pnlArama.Controls.AddRange(new Control[] { lblArama, txtAramaEposta, btnAra });

            Controls.Add(grdBiletler);
            Controls.Add(pnlArama);
        }

        private void BiletleriYukle()
        {
            string eposta = txtAramaEposta.Text.Trim();
            if (!eposta.Contains("@"))
            {
                XtraMessageBox.Show("Geçerli bir e-posta adresi girin.");
                return;
            }

            try
            {
                var liste = _biletRepo.BiletleriGetir(eposta);
                grdBiletler.DataSource = liste;

                if (liste.Count == 0)
                {
                    XtraMessageBox.Show("Bu e-postaya ait bilet bulunamadı.");
                    return;
                }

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