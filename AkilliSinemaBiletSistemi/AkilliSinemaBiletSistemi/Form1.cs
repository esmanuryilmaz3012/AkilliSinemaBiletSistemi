using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using SinemaCekirdek.Istisnalar;
using SinemaCekirdek.Modeller;
using SinemaCekirdek.Odeme;
using SinemaCekirdek.Oneri;
using SinemaCekirdek.Veritabani;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using static AkilliSinemaBiletSistemi.Arayuz.Tema;
using AkilliSinemaBiletSistemi.Arayuz;
using AkilliSinemaBiletSistemi.Ekranlar;

namespace AkilliSinemaBiletSistemi
{
    public partial class AkilliSinemaBiletSistemi : Form
    {
        private const int KoltukBoyutu = 44;
        private const int KoltukAralik = 8;

        private readonly KatalogRepository _katalog;
        private readonly SeansRepository _seansRepo;
        private readonly BiletRepository _biletRepo;
        private readonly FilmRepository _filmRepo;
        private readonly KullaniciRepository _kullaniciRepo;

        private readonly HashSet<int> _secili = new HashSet<int>();
        private readonly Dictionary<int, SimpleButton> _koltukButonlari = new Dictionary<int, SimpleButton>();
        private SeansKaydi _secilenSeans;
        private Sinema _secilenSinema;
        private bool _filmlerDegisti;
        private List<SeansKaydi> _tumSeanslar = new List<SeansKaydi>();
        private string _secilenTur;
        private string _secilenSalon;
        private Kullanici _kullanici;      // giriş yapılmadıysa null
        private Action _girisSonrasi;      // giriş tamamlanınca kalınan yerden devam etmek için

        private Panel pnlUst, pnlIcerik, pnlSecim, pnlKoltuk, pnlSonuc, pnlHarita;
        private FlowLayoutPanel pnlSehirChip, pnlSinemaChip, pnlTurChip, pnlSalonChip;
        private GridControl grdSeanslar;
        private GridView grvSeanslar;
        private LabelControl lblAltBaslik, lblBaslik, lblBiletSahibi, lblOzet, lblSonuc;
        private SimpleButton btnFilmler, btnGiris;
        private DateEdit dtTarih;
        private PictureBox picPoster;
        private BiletlerimEkrani ekrBiletlerim;
        private OdemeEkrani ekrOdeme;
        private FilmYonetimEkrani ekrFilmler;
        private GirisEkrani ekrGiris;
        private SohbetPaneli pnlSohbet;

        public AkilliSinemaBiletSistemi()
        {
            InitializeComponent();
            UserLookAndFeel.Default.SetSkinStyle("Office 2019 Colorful");

            var veritabani = new SinemaVeritabani(Veritabani.Baglanti.DizeAl());
            _katalog = new KatalogRepository(veritabani);
            _seansRepo = new SeansRepository(veritabani);
            _biletRepo = new BiletRepository(veritabani);
            _filmRepo = new FilmRepository(veritabani);
            _kullaniciRepo = new KullaniciRepository(veritabani);

            ArayuzuOlustur();
        }

        private void AkilliSinemaBiletSistemi_Load(object sender, EventArgs e)
        {
            try
            {
                ChipleriOlustur(pnlSehirChip, _katalog.SehirleriGetir(), s => s.Ad, SinemalariYukle);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Şehirler yüklenemedi: " + ex.Message);
            }
        }

        // ---------- Genel yerleşim ----------

        private void ArayuzuOlustur()
        {
            Text = "Akıllı Sinema Bilet Sistemi";
            ClientSize = new Size(1000, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Zemin;
            Font = new Font("Segoe UI", 9.5F);

            // Üst başlık
            pnlUst = new Panel { Dock = DockStyle.Top, Width = ClientSize.Width, Height = 70, BackColor = Koyu };

            var lblUst = new LabelControl { Text = "Akıllı Sinema Bilet Sistemi", Location = new Point(24, 14) };
            lblUst.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblUst.Appearance.ForeColor = Color.White;
            lblUst.Appearance.Options.UseForeColor = true;

            lblAltBaslik = new LabelControl { Location = new Point(26, 44) };
            lblAltBaslik.Appearance.ForeColor = Color.FromArgb(203, 213, 225);
            lblAltBaslik.Appearance.Options.UseForeColor = true;

            var btnSeanslar = IkincilButon("Seanslar", new Point(320, 19), new Size(100, 32));
            btnSeanslar.Click += (s, e) => EkraniGoster(pnlSecim);

            var btnBiletlerim = IkincilButon("Biletlerim", new Point(430, 19), new Size(100, 32));
            btnBiletlerim.Click += (s, e) => BiletlerimiAc();

            btnGiris = IkincilButon("", new Point(540, 19), new Size(100, 32));
            btnGiris.Click += (s, e) =>
            {
                if (_kullanici == null)
                    GirisIste(null);
                else
                    CikisYap();
            };

            btnFilmler = IkincilButon("Film Yönetimi", new Point(650, 19), new Size(120, 32));
            btnFilmler.Click += (s, e) => FilmYonetiminiAc();

            var lblTarih = new LabelControl
            {
                Text = "Tarih",
                Location = new Point(ClientSize.Width - 204, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            lblTarih.Appearance.ForeColor = Color.White;
            lblTarih.Appearance.Options.UseForeColor = true;

            dtTarih = new DateEdit
            {
                Location = new Point(ClientSize.Width - 204, 34),
                Size = new Size(180, 26),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            dtTarih.Properties.MinValue = DateTime.Today;
            dtTarih.Properties.MaxValue = DateTime.Today.AddDays(41);
            dtTarih.Properties.DisplayFormat.FormatType = FormatType.DateTime;
            dtTarih.Properties.DisplayFormat.FormatString = "dd MMMM yyyy dddd";
            dtTarih.Properties.EditFormat.FormatType = FormatType.DateTime;
            dtTarih.Properties.EditFormat.FormatString = "dd.MM.yyyy";
            dtTarih.DateTime = DateTime.Today;  // olay bağlanmadan önce değer atanır
            dtTarih.EditValueChanged += (s, e) => FiltreyiUygula();

            pnlUst.Controls.Add(lblTarih);
            pnlUst.Controls.Add(dtTarih);
            pnlUst.Controls.AddRange(new Control[] { lblUst, lblAltBaslik, btnSeanslar, btnBiletlerim, btnGiris, btnFilmler });

            // İçerik ekranları
            pnlIcerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
            pnlSecim = new Panel { Dock = DockStyle.Fill, Visible = false };
            pnlKoltuk = new Panel { Dock = DockStyle.Fill, Visible = false };
            pnlSonuc = new Panel { Dock = DockStyle.Fill, Visible = false };
            ekrBiletlerim = new BiletlerimEkrani(_biletRepo);

            ekrOdeme = new OdemeEkrani(new SimulasyonOdemeServisi(), _biletRepo);
            ekrOdeme.GeriIstendi += (s, e) => EkraniGoster(pnlKoltuk);
            ekrOdeme.KoltukDolu += (s, e) => KoltukDolduysaYenile();
            ekrOdeme.OdemeTamamlandi += (s, e) => OdemeTamamlandi(e);

            ekrFilmler = new FilmYonetimEkrani(_filmRepo);
            ekrFilmler.FilmlerDegisti += (s, e) => _filmlerDegisti = true;

            ekrGiris = new GirisEkrani(_kullaniciRepo);
            ekrGiris.GirisYapildi += (s, e) => GirisTamamlandi(e.Kullanici);

            SecimEkraniniKur();
            KoltukEkraniniKur();
            SonucEkraniniKur();
            
            pnlIcerik.Controls.AddRange(new Control[] { ekrGiris, ekrFilmler, ekrBiletlerim, pnlSonuc, ekrOdeme, pnlKoltuk, pnlSecim });

            Controls.Add(pnlIcerik);
            Controls.Add(pnlUst);
      
            EtiketleriDuzenle(this);
            SohbetiKur();
            KullaniciyiAyarla(null);
            EkraniGoster(pnlSecim);
        }

        // Sağ alt köşedeki asistan ikonu ve ona basınca açılan sohbet, bütün ekranların üstünde durur.
        private void SohbetiKur()
        {
            var ikon = new AsistanIkonu(64, true) { Anchor = AnchorStyles.Bottom | AnchorStyles.Right };
            ikon.Location = new Point(ClientSize.Width - 96, ClientSize.Height - 90);

            pnlSohbet = new SohbetPaneli(new GeminiOneriServisi(Ayarlar.GeminiAnahtari()), _katalog)
            {
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            };
            pnlSohbet.Location = new Point(ClientSize.Width - pnlSohbet.Width - 32, ikon.Top - pnlSohbet.Height - 10);

            ikon.Click += (s, e) => pnlSohbet.AcKapat();
            pnlSohbet.SeansSecildi += (s, e) =>
            {
                pnlSohbet.Visible = false;
                KoltukEkraninaGec(e.Seans);
            };

            Controls.Add(ikon);
            Controls.Add(pnlSohbet);
            ikon.BringToFront();
            pnlSohbet.BringToFront();
        }

        private void EkraniGoster(Control hedef)
        {
            foreach (Control c in pnlIcerik.Controls)
                c.Visible = c == hedef;

            if (hedef is EkranTabani ekran)
                ekran.EkranAcildi();
            else if (hedef == pnlSecim)
                SeanslariYenile();
        }

        private void BiletlerimiAc()
        {
            if (_kullanici == null)
                GirisIste(BiletlerimiAc);
            else
                EkraniGoster(ekrBiletlerim);
        }

        // Butonun gizli olması yetmez, yetki ekran açılırken de kontrol edilir.
        private void FilmYonetiminiAc()
        {
            if (_kullanici != null && _kullanici.YoneticiMi)
                EkraniGoster(ekrFilmler);
        }

        // ---------- Giriş ve çıkış ----------

        private void GirisIste(Action girisSonrasi)
        {
            _girisSonrasi = girisSonrasi;
            EkraniGoster(ekrGiris);
        }

        private void GirisTamamlandi(Kullanici kullanici)
        {
            KullaniciyiAyarla(kullanici);

            if (_girisSonrasi != null)
                _girisSonrasi();
            else if (kullanici.YoneticiMi)
                FilmYonetiminiAc();
            else
                EkraniGoster(pnlSecim);
        }

        private void CikisYap()
        {
            KullaniciyiAyarla(null);
            SecimEkranina();
        }

        // Giriş durumuna göre üst menüyü ve ekranları günceller.
        private void KullaniciyiAyarla(Kullanici kullanici)
        {
            _kullanici = kullanici;
            ekrBiletlerim.KullaniciAyarla(kullanici);

            btnFilmler.Visible = kullanici != null && kullanici.YoneticiMi;
            btnGiris.Text = kullanici == null ? "Giriş yap" : "Çıkış yap";
            lblAltBaslik.Text = kullanici == null
                ? "Seans seç, koltuğunu belirle, biletini al"
                : "Hoş geldin, " + kullanici.Ad;
            lblBiletSahibi.Text = kullanici == null
                ? "Ödemeye geçerken giriş yapman istenecek."
                : kullanici.AdSoyad + "\n" + kullanici.Eposta;
        }

        // ---------- 1. Seans seçimi ----------

        private void SecimEkraniniKur()
        {
            var pnlFiltre = new Panel { Dock = DockStyle.Top, Height = 260, BackColor = Color.White };

            pnlSehirChip = ChipAlani(new Point(16, 30));
            pnlSinemaChip = ChipAlani(new Point(16, 92));
            pnlTurChip = ChipAlani(new Point(16, 154));
            pnlSalonChip = ChipAlani(new Point(16, 216));

            pnlFiltre.Controls.AddRange(new Control[]
            {
                new LabelControl { Text = "Şehir", Location = new Point(16, 8) }, pnlSehirChip,
                new LabelControl { Text = "Sinema", Location = new Point(16, 70) }, pnlSinemaChip,
                new LabelControl { Text = "Tür", Location = new Point(16, 132) }, pnlTurChip,
                new LabelControl { Text = "Salon", Location = new Point(16, 194) }, pnlSalonChip
            });

            grdSeanslar = new GridControl { Dock = DockStyle.Fill };
            grvSeanslar = new GridView(grdSeanslar);
            grdSeanslar.MainView = grvSeanslar;
            grvSeanslar.OptionsBehavior.Editable = false;
            grvSeanslar.OptionsView.ShowGroupPanel = false;
            grvSeanslar.OptionsView.EnableAppearanceEvenRow = true;
            grvSeanslar.Appearance.EvenRow.BackColor = Color.FromArgb(248, 250, 252);
            grvSeanslar.Appearance.EvenRow.Options.UseBackColor = true;
            grvSeanslar.Appearance.FocusedRow.BackColor = Color.FromArgb(219, 234, 254);
            grvSeanslar.Appearance.FocusedRow.ForeColor = Koyu;
            grvSeanslar.Appearance.FocusedRow.Options.UseBackColor = true;
            grvSeanslar.Appearance.FocusedRow.Options.UseForeColor = true;
            BaslikStiliUygula(grvSeanslar);
            grvSeanslar.DoubleClick += (s, e) => KoltukEkraninaGec();

            var pnlAltSecim = new Panel { Dock = DockStyle.Bottom, Height = 70, BackColor = Color.White };
            var btnKoltukSec = BirincilButon("Koltukları Seç", new Point(16, 14), new Size(200, 42));
            btnKoltukSec.Click += (s, e) => KoltukEkraninaGec();
            pnlAltSecim.Controls.Add(btnKoltukSec);

            pnlSecim.Controls.Add(grdSeanslar);
            pnlSecim.Controls.Add(pnlAltSecim);
            pnlSecim.Controls.Add(pnlFiltre);
        }

        private void SinemalariYukle(Sehir sehir)
        {
            _tumSeanslar.Clear();
            grdSeanslar.DataSource = null;
            pnlTurChip.Controls.Clear();
            pnlSalonChip.Controls.Clear();

            try
            {
                ChipleriOlustur(pnlSinemaChip, _katalog.SinemalariGetir(sehir.SehirId), s => s.Ad, SeanslariYukle);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Sinemalar yüklenemedi: " + ex.Message);
            }
        }

        private void SeanslariYukle(Sinema sinema)
        {
            if (sinema == null)
                return;

            _secilenSinema = sinema;
            pnlSohbet.SinemaAyarla(sinema);
            _secilenTur = null;
            _secilenSalon = null;

            try
            {
                _tumSeanslar = _katalog.YaklasanSeanslariGetir(sinema.SinemaId);

                if (_tumSeanslar.Count > 0 &&
    !_tumSeanslar.Any(s => s.BaslangicZamani.Date == dtTarih.DateTime.Date))
                {
                    dtTarih.DateTime = _tumSeanslar.Min(s => s.BaslangicZamani.Date);
                }

                var turler = new[] { "Tümü" }.Concat(_tumSeanslar.Select(s => s.Tur).Distinct().OrderBy(t => t));
                ChipleriOlustur(pnlTurChip, turler, t => t, TurSecildi);

                var salonlar = new[] { "Tümü" }.Concat(_tumSeanslar.Select(s => s.SalonAd).Distinct().OrderBy(a => a));
                ChipleriOlustur(pnlSalonChip, salonlar, a => a, SalonSecildi);
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Seanslar yüklenemedi: " + ex.Message);
            }
        }

        // Filtreleri ve seçili satırı koruyarak seansları (boş koltuk sayılarını) tazeler.
        private void SeanslariYenile()
        {
            if (_secilenSinema == null)
                return;

            if (_filmlerDegisti)
            {
                // Film adı veya türü değişmiş olabilir, filtreler de baştan kurulur.
                _filmlerDegisti = false;
                SeanslariYukle(_secilenSinema);
                return;
            }

            try
            {
                var secili = grvSeanslar.GetFocusedRow() as SeansKaydi;
                _tumSeanslar = _katalog.YaklasanSeanslariGetir(_secilenSinema.SinemaId);
                FiltreyiUygula();

                int satir = secili == null ? -1 : grvSeanslar.LocateByValue("SeansId", secili.SeansId);
                if (satir >= 0)
                    grvSeanslar.FocusedRowHandle = satir;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Seanslar yenilenemedi: " + ex.Message);
            }
        }

        private void TurSecildi(string tur)
        {
            _secilenTur = tur == "Tümü" ? null : tur;
            FiltreyiUygula();
        }

        private void SalonSecildi(string salon)
        {
            _secilenSalon = salon == "Tümü" ? null : salon;
            FiltreyiUygula();
        }

        private void FiltreyiUygula()
        {
            if (dtTarih.EditValue == null)
                dtTarih.DateTime = DateTime.Today;

            var secilenGun = dtTarih.DateTime.Date;
            
            grdSeanslar.DataSource = _tumSeanslar
                .Where(s => s.BaslangicZamani.Date == secilenGun)
                .Where(s => _secilenTur == null || s.Tur == _secilenTur)
                .Where(s => _secilenSalon == null || s.SalonAd == _secilenSalon)
                .ToList();

            SeansGridiniAyarla();
        }

        private void SeansGridiniAyarla()
        {
            // Filtre boş sonuç dönerse kolonlar kaybolabilir, o durumda işlem yapma.
            if (grvSeanslar.Columns.Count == 0)
                return;

            grvSeanslar.Columns["SeansId"].Visible = false;
            grvSeanslar.Columns["PosterUrl"].Visible = false;
            grvSeanslar.Columns["FilmAd"].Caption = "Film";
            grvSeanslar.Columns["Tur"].Caption = "Tür";
            grvSeanslar.Columns["SalonAd"].Caption = "Salon";
            grvSeanslar.Columns["BaslangicZamani"].Caption = "Başlangıç";
            grvSeanslar.Columns["BaslangicZamani"].DisplayFormat.FormatType = FormatType.DateTime;
            grvSeanslar.Columns["BaslangicZamani"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            grvSeanslar.Columns["Fiyat"].Caption = "Fiyat (TL)";
            grvSeanslar.Columns["Fiyat"].DisplayFormat.FormatType = FormatType.Numeric;
            grvSeanslar.Columns["Fiyat"].DisplayFormat.FormatString = "N2";
            grvSeanslar.Columns["BosKoltuk"].Caption = "Boş koltuk";
            grvSeanslar.BestFitColumns();
        }

        // ---------- 2. Koltuk seçimi ----------

        private void KoltukEkraniniKur()
        {
            lblBaslik = new LabelControl { Location = new Point(0, 0) };
            lblBaslik.Appearance.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            pnlHarita = new Panel
            {
                Location = new Point(0, 44),
                Size = new Size(640, 440),
                BackColor = Color.White,
                AutoScroll = true
            };

            var pnlSag = new Panel { Dock = DockStyle.Right, Width = 320, BackColor = Color.White };

            var lblSahipBaslik = new LabelControl { Text = "Bilet sahibi", Location = new Point(20, 20) };
            lblSahipBaslik.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblBiletSahibi = new LabelControl { Location = new Point(20, 46) };

            lblOzet = new LabelControl { Location = new Point(20, 108) };
            lblOzet.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            picPoster = new PictureBox
            {
                Location = new Point(20, 180),
                Size = new Size(120, 170),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Zemin
            };

            var btnOdemeyeGec = BirincilButon("Ödemeye Geç", new Point(20, 370), new Size(280, 44));
            btnOdemeyeGec.Click += (s, e) => OdemeEkraninaGec();

            pnlSag.Controls.AddRange(new Control[]
            {
                lblSahipBaslik, lblBiletSahibi, lblOzet, picPoster, btnOdemeyeGec
            });

            var btnGeri = IkincilButon("Geri", new Point(0, 500), new Size(120, 40));
            btnGeri.Click += (s, e) => SecimEkranina();

            pnlKoltuk.Controls.AddRange(new Control[] { lblBaslik, pnlHarita, btnGeri, LejantOlustur(), pnlSag });
        }

        private Panel LejantOlustur()
        {
            var pnl = new Panel { Location = new Point(140, 500), Size = new Size(420, 40), BackColor = Zemin };

            int x = 0;
            foreach (var (renk, metin) in new[] { (BosKoltuk, "Boş"), (SeciliKoltuk, "Seçili"), (DoluKoltuk, "Dolu") })
            {
                pnl.Controls.Add(new Panel { Location = new Point(x, 12), Size = new Size(16, 16), BackColor = renk });
                pnl.Controls.Add(new LabelControl { Text = metin, Location = new Point(x + 22, 10) });
                x += 110;
            }

            return pnl;
        }

        private void KoltukEkraninaGec()
        {
            KoltukEkraninaGec(grvSeanslar.GetFocusedRow() as SeansKaydi);
        }

        private void KoltukEkraninaGec(SeansKaydi secilen)
        {
            if (secilen == null)
            {
                XtraMessageBox.Show("Lütfen önce bir seans seçin.");
                return;
            }

            if (secilen.BosKoltuk <= 0)
            {
                XtraMessageBox.Show("Bu seansta boş koltuk kalmadı.");
                return;
            }

            _secilenSeans = secilen;
            _secili.Clear();
            lblBaslik.Text = $"{secilen.FilmAd}   |   {secilen.SalonAd}   |   {secilen.BaslangicZamani:dd.MM.yyyy HH:mm}";

            PosteriYukleAsync(secilen.PosterUrl);
            HaritayiYukle();
            OzetGuncelle();
            EkraniGoster(pnlKoltuk);
        }

        private async void PosteriYukleAsync(string url)
        {
            picPoster.Image = null;
            if (string.IsNullOrWhiteSpace(url))
                return;

            try
            {
                using var http = new HttpClient();
                byte[] veri = await http.GetByteArrayAsync(url);

                using var ms = new MemoryStream(veri);
                using var kaynak = Image.FromStream(ms);
                picPoster.Image = new Bitmap(kaynak);
            }
            catch (Exception)
            {
                // Afiş yüklenemezse alan boş kalır, satın alma akışı etkilenmez.
            }
        }

        private void HaritayiYukle()
        {
            pnlHarita.Controls.Clear();
            _koltukButonlari.Clear();

            try
            {
                var koltuklar = _seansRepo.SeansKoltuklariniGetir(_secilenSeans.SeansId);
                if (koltuklar.Count == 0)
                {
                    XtraMessageBox.Show("Bu seans için koltuk bulunamadı.");
                    return;
                }

                int genislik = koltuklar.Max(k => k.Numara) * (KoltukBoyutu + KoltukAralik) - KoltukAralik;
                var perde = new LabelControl
                {
                    Text = "PERDE",
                    Location = new Point(0, 0),
                    AutoSizeMode = LabelAutoSizeMode.None,
                    Size = new Size(genislik, 26)
                };
                perde.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
                perde.Appearance.TextOptions.VAlignment = VertAlignment.Center;
                perde.Appearance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                perde.Appearance.BackColor = Color.FromArgb(226, 232, 240);
                perde.Appearance.Options.UseBackColor = true;
                pnlHarita.Controls.Add(perde);

                foreach (var k in koltuklar)
                {
                    var btn = new SimpleButton
                    {
                        Text = k.Satir + k.Numara,
                        Size = new Size(KoltukBoyutu, KoltukBoyutu),
                        Location = new Point(
                            (k.Numara - 1) * (KoltukBoyutu + KoltukAralik),
                            40 + (k.Satir[0] - 'A') * (KoltukBoyutu + KoltukAralik)),
                        Tag = k.KoltukId,
                        Enabled = !k.Dolu
                    };

                    btn.Appearance.Options.UseBackColor = true;
                    btn.Appearance.BackColor = k.Dolu ? DoluKoltuk : BosKoltuk;
                    btn.Appearance.ForeColor = Koyu;
                    btn.Appearance.Options.UseForeColor = true;

                    if (!k.Dolu)
                        btn.Click += KoltukTiklandi;

                    _koltukButonlari[k.KoltukId] = btn;
                    pnlHarita.Controls.Add(btn);
                }
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Koltuklar yüklenemedi: " + ex.Message);
            }
        }

        private void KoltukTiklandi(object sender, EventArgs e)
        {
            var btn = (SimpleButton)sender;
            int koltukId = (int)btn.Tag;

            if (_secili.Remove(koltukId))
            {
                btn.Appearance.BackColor = BosKoltuk;
                btn.Appearance.ForeColor = Koyu;
            }
            else
            {
                _secili.Add(koltukId);
                btn.Appearance.BackColor = SeciliKoltuk;
                btn.Appearance.ForeColor = Color.White;
            }

            OzetGuncelle();
        }

        private void OzetGuncelle()
        {
            if (_secilenSeans == null)
                return;

            var numaralar = _koltukButonlari
                .Where(k => _secili.Contains(k.Key))
                .Select(k => k.Value.Text)
                .ToList();

            decimal toplam = _secili.Count * _secilenSeans.Fiyat;

            lblOzet.Text =
                "Seçilen koltuklar: " + (numaralar.Count == 0 ? "-" : string.Join(", ", numaralar)) + "\n" +
                "Adet: " + _secili.Count + "\n" +
                "Toplam: " + toplam.ToString("N2") + " TL";
        }

        private void SecimEkranina()
        {
            _secili.Clear();
            _koltukButonlari.Clear();
            pnlHarita.Controls.Clear();
            EkraniGoster(pnlSecim);
        }

        // ---------- 3. Ödeme ----------

        private void OdemeEkraninaGec()
        {
            if (_secili.Count == 0)
            {
                XtraMessageBox.Show("En az bir koltuk seçmelisiniz.");
                return;
            }

            // Giriş yapılınca seçilen koltuklar kaybolmadan ödemeye devam edilir.
            if (_kullanici == null)
            {
                GirisIste(OdemeEkraninaGec);
                return;
            }

            ekrOdeme.SiparisAyarla(new Siparis(_secilenSeans, _secili, _kullanici));
            EkraniGoster(ekrOdeme);
        }

        private void KoltukDolduysaYenile()
        {
            _secili.Clear();
            HaritayiYukle();
            OzetGuncelle();
            EkraniGoster(pnlKoltuk);
        }

        private void OdemeTamamlandi(OdemeTamamlandiEventArgs e)
        {
            lblSonuc.Text =
                $"Ödeme alındı.\nİşlem no: {e.IslemNo}\nKart: {e.MaskeliKart}\n\n" +
                "Biletleriniz hazır. Tüm biletlerinizi \"Biletlerim\" bölümünden görebilirsiniz.";

            EkraniGoster(pnlSonuc);
        }

        // ---------- Satın alma sonucu ----------

        private void SonucEkraniniKur()
        {
            var lblSonucBaslik = new LabelControl { Text = "Satın alma tamamlandı", Location = new Point(0, 0) };
            lblSonucBaslik.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

            lblSonuc = new LabelControl { Location = new Point(0, 50) };
            lblSonuc.Appearance.Font = new Font("Segoe UI", 11F);

            var btnYeni = BirincilButon("Yeni bilet al", new Point(0, 240), new Size(200, 44));
            btnYeni.Click += (s, e) => SecimEkranina();

            var btnBiletlerim = IkincilButon("Biletlerimi göster", new Point(220, 240), new Size(200, 44));
            btnBiletlerim.Click += (s, e) => BiletlerimiAc();

            pnlSonuc.Controls.AddRange(new Control[] { lblSonucBaslik, lblSonuc, btnYeni, btnBiletlerim });
        }

        // ---------- Ortak yardımcılar ----------

        private void EtiketleriDuzenle(Control kok)
        {
            foreach (Control c in kok.Controls)
            {
                if (c is LabelControl lbl && kok != pnlUst)
                {
                    lbl.Appearance.ForeColor = Koyu;
                    lbl.Appearance.Options.UseForeColor = true;
                }
                EtiketleriDuzenle(c);
            }
        }

        private void ChipleriOlustur<T>(FlowLayoutPanel panel, IEnumerable<T> ogeler,
                                        Func<T, string> metin, Action<T> secildi)
        {
            panel.Controls.Clear();
            SimpleButton ilk = null;

            foreach (var oge in ogeler)
            {
                var chip = ChipButonu(metin(oge));
                chip.Click += (s, e) =>
                {
                    foreach (SimpleButton diger in panel.Controls)
                        ChipStilUygula(diger, diger == chip);
                    secildi(oge);
                };

                panel.Controls.Add(chip);
                ilk = ilk ?? chip;
            }

            ilk?.PerformClick();
        }

        private static SimpleButton ChipButonu(string metin)
        {
            var btn = new SimpleButton
            {
                Text = metin,
                Size = new Size(TextRenderer.MeasureText(metin, new Font("Segoe UI", 9.5F)).Width + 28, 30),
                Margin = new Padding(0, 0, 8, 0)
            };
            ChipStilUygula(btn, false);
            return btn;
        }

        private static void ChipStilUygula(SimpleButton btn, bool secili)
        {
            btn.Appearance.BackColor = secili ? Vurgu : Color.White;
            btn.Appearance.ForeColor = secili ? Color.White : Koyu;
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
        }

        private static FlowLayoutPanel ChipAlani(Point konum)
        {
            return new FlowLayoutPanel
            {
                Location = konum,
                Size = new Size(960, 38),
                AutoScroll = true,
                WrapContents = false,
                BackColor = Color.White
            };
        }
    }
}