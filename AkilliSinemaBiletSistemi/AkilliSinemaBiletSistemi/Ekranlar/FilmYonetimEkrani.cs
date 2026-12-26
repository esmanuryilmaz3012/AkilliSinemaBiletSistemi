using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using SinemaCekirdek.Istisnalar;
using SinemaCekirdek.Modeller;
using SinemaCekirdek.Veritabani;
using static AkilliSinemaBiletSistemi.Arayuz.Tema;

namespace AkilliSinemaBiletSistemi.Ekranlar
{
    // Filmleri listeler, ekler, günceller ve siler.
    public class FilmYonetimEkrani : EkranTabani
    {
        private readonly FilmRepository _filmRepo;
        private Film _seciliFilm;   // null ise yeni film ekleniyor demektir

        private GridControl grdFilmler;
        private GridView grvFilmler;
        private LabelControl lblFormBaslik;
        private TextEdit txtAd, txtPosterUrl;
        private ComboBoxEdit cmbTur;
        private SpinEdit spnSure;
        private SimpleButton btnSil;

        public FilmYonetimEkrani(FilmRepository filmRepo)
        {
            _filmRepo = filmRepo;
            ArayuzuKur();
        }

        // Kayıtlar değişince yayınlanır, form seans listesini bununla yeniler.
        public event EventHandler FilmlerDegisti;

        public override void EkranAcildi()
        {
            FilmleriYukle();
        }

        private void ArayuzuKur()
        {
            grdFilmler = new GridControl { Dock = DockStyle.Fill };
            grvFilmler = new GridView(grdFilmler);
            grdFilmler.MainView = grvFilmler;
            grvFilmler.OptionsBehavior.Editable = false;
            grvFilmler.OptionsView.ShowGroupPanel = false;
            grvFilmler.OptionsFind.AlwaysVisible = true;
            grvFilmler.OptionsFind.ShowFindButton = false;
            grvFilmler.OptionsFind.FindNullPrompt = "Film ara...";
            BaslikStiliUygula(grvFilmler);
            grvFilmler.FocusedRowChanged += (s, e) => FormuDoldur(grvFilmler.GetFocusedRow() as Film);
            grvFilmler.RowClick += (s, e) => FormuDoldur(grvFilmler.GetRow(e.RowHandle) as Film);

            var pnlForm = new Panel { Dock = DockStyle.Right, Width = 320, BackColor = Color.White };

            lblFormBaslik = new LabelControl { Location = new Point(20, 20) };
            lblFormBaslik.Appearance.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            txtAd = GirisOlustur(new Point(20, 82), 280);
            txtAd.Properties.MaxLength = 150;

            cmbTur = new ComboBoxEdit { Location = new Point(20, 152), Size = new Size(280, 26) };
            cmbTur.Properties.MaxLength = 50;

            spnSure = new SpinEdit { Location = new Point(20, 222), Size = new Size(280, 26) };
            spnSure.Properties.IsFloatValue = false;
            spnSure.Properties.MinValue = 1;
            spnSure.Properties.MaxValue = 600;

            txtPosterUrl = GirisOlustur(new Point(20, 292), 280);
            txtPosterUrl.Properties.MaxLength = 300;

            var btnKaydet = BirincilButon("Kaydet", new Point(20, 346), new Size(280, 42));
            btnKaydet.Click += (s, e) => Kaydet();

            var btnYeni = IkincilButon("Yeni film", new Point(20, 398), new Size(135, 36));
            btnYeni.Click += (s, e) => FormuDoldur(null);

            btnSil = IkincilButon("Sil", new Point(165, 398), new Size(135, 36));
            btnSil.Click += (s, e) => Sil();

            pnlForm.Controls.AddRange(new Control[]
            {
                lblFormBaslik,
                new LabelControl { Text = "Film adı", Location = new Point(20, 60) }, txtAd,
                new LabelControl { Text = "Tür", Location = new Point(20, 130) }, cmbTur,
                new LabelControl { Text = "Süre (dakika)", Location = new Point(20, 200) }, spnSure,
                new LabelControl { Text = "Afiş adresi (isteğe bağlı)", Location = new Point(20, 270) }, txtPosterUrl,
                btnKaydet, btnYeni, btnSil
            });

            Controls.Add(grdFilmler);
            Controls.Add(pnlForm);
        }

        private void FilmleriYukle(int secilecekFilmId = 0)
        {
            try
            {
                var filmler = _filmRepo.Listele();
                grdFilmler.DataSource = filmler;

                grvFilmler.Columns["FilmId"].Visible = false;
                grvFilmler.Columns["PosterUrl"].Visible = false;
                grvFilmler.Columns["Ad"].Caption = "Film";
                grvFilmler.Columns["Tur"].Caption = "Tür";
                grvFilmler.Columns["SureDakika"].Caption = "Süre (dk)";

                cmbTur.Properties.Items.Clear();
                cmbTur.Properties.Items.AddRange(filmler.Select(f => f.Tur).Distinct().OrderBy(t => t).ToArray());

                int satir = grvFilmler.LocateByValue("FilmId", secilecekFilmId);
                if (satir >= 0)
                    grvFilmler.FocusedRowHandle = satir;

                FormuDoldur(grvFilmler.GetFocusedRow() as Film);
            }
            catch (Exception ex)
            {
                HataGoster("Filmler yüklenemedi", ex);
            }
        }

        private void FormuDoldur(Film film)
        {
            _seciliFilm = film;
            lblFormBaslik.Text = film == null ? "Yeni film" : "Filmi düzenle";
            btnSil.Enabled = film != null;

            txtAd.Text = film?.Ad ?? string.Empty;
            cmbTur.Text = film?.Tur ?? string.Empty;
            spnSure.Value = film?.SureDakika ?? 120;
            txtPosterUrl.Text = film?.PosterUrl ?? string.Empty;
        }

        private void Kaydet()
        {
            try
            {
                // Doğrulama Film sınıfının içindedir, geçersiz değer ArgumentException fırlatır.
                var film = new Film
                {
                    FilmId = _seciliFilm?.FilmId ?? 0,
                    Ad = txtAd.Text,
                    Tur = cmbTur.Text,
                    SureDakika = (int)spnSure.Value,
                    PosterUrl = txtPosterUrl.Text
                };

                if (_seciliFilm == null)
                    _filmRepo.Ekle(film);
                else
                    _filmRepo.Guncelle(film);

                FilmleriYukle(film.FilmId);
                FilmlerDegisti?.Invoke(this, EventArgs.Empty);
                XtraMessageBox.Show($"\"{film.Ad}\" kaydedildi.");
            }
            catch (ArgumentException ex)
            {
                XtraMessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                HataGoster("Film kaydedilemedi", ex);
            }
        }

        private void Sil()
        {
            if (_seciliFilm == null)
                return;

            var cevap = XtraMessageBox.Show($"\"{_seciliFilm.Ad}\" silinsin mi?", "Film sil",
                                            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (cevap != DialogResult.Yes)
                return;

            try
            {
                _filmRepo.Sil(_seciliFilm.FilmId);
                FilmleriYukle();
                FilmlerDegisti?.Invoke(this, EventArgs.Empty);
            }
            catch (FilmSilinemezException ex)
            {
                XtraMessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                HataGoster("Film silinemedi", ex);
            }
        }
    }
}
