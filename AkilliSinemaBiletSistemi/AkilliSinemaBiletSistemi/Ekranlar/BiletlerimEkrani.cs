using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrintingLinks;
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
        private SimpleButton btnPdf;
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
            btnPdf.Enabled = false;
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
            TabloStiliUygula(grvBiletler);

            var pnlBaslik = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.White };
            var lblBaslik = new LabelControl { Text = "Biletlerim", Location = new Point(16, 14) };
            lblBaslik.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblDurum = new LabelControl { Location = new Point(16, 48) };

            btnPdf = IkincilButon("PDF olarak kaydet", new Point(pnlBaslik.Width - 176, 22), new Size(160, 36));
            btnPdf.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnPdf.Enabled = false;
            btnPdf.Click += (s, e) => PdfKaydetTiklandi();
            pnlBaslik.Controls.AddRange(new Control[] { lblBaslik, lblDurum, btnPdf });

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

                btnPdf.Enabled = liste.Count > 0;

                BiletGridiniAyarla();
            }
            catch (Exception ex)
            {
                HataGoster("Biletler yüklenemedi", ex);
            }
        }

        private void PdfKaydetTiklandi()
        {
            using var pencere = new SaveFileDialog { Filter = "PDF dosyası|*.pdf", FileName = "Biletlerim.pdf" };
            if (pencere.ShowDialog(this) != DialogResult.OK)
                return;

            try
            {
                PdfOlustur(pencere.FileName);
                XtraMessageBox.Show("Biletlerin PDF olarak kaydedildi.");
            }
            catch (Exception ex)
            {
                HataGoster("PDF kaydedilemedi", ex);
            }
        }

        // Ekrandaki tabloyu, üstüne başlık ve bilet sahibini ekleyerek PDF'e yazar.
        private void PdfOlustur(string dosyaYolu)
        {
            using var sistem = new PrintingSystemBase();
            using var belge = new PrintableComponentLinkBase(sistem) { Component = grdBiletler, Landscape = true };

            belge.CreateReportHeaderArea += (s, e) =>
            {
                float genislik = e.Graph.ClientPageSize.Width;

                e.Graph.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
                e.Graph.DrawString("Akıllı Sinema Bilet Sistemi", Koyu, new RectangleF(0, 0, genislik, 34), BorderSide.None);

                e.Graph.Font = new Font("Segoe UI", 10F);
                e.Graph.DrawString($"{_kullanici.AdSoyad} - Biletlerim ({DateTime.Now:dd.MM.yyyy HH:mm})",
                                   Koyu, new RectangleF(0, 36, genislik, 30), BorderSide.None);
            };

            belge.CreateDocument();
            belge.ExportToPdf(dosyaYolu);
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