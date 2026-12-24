using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.DXErrorProvider;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using SinemaCekirdek.Istisnalar;
using SinemaCekirdek.Modeller;
using SinemaCekirdek.Odeme;
using SinemaCekirdek.Veritabani;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AkilliSinemaBiletSistemi
{
    public partial class AkilliSinemaBiletSistemi : Form
    {
        // Renk paleti
        private static readonly Color Koyu = Color.FromArgb(30, 41, 59);
        private static readonly Color Zemin = Color.FromArgb(241, 245, 249);
        private static readonly Color BosKoltuk = Color.FromArgb(134, 239, 172);
        private static readonly Color SeciliKoltuk = Color.FromArgb(59, 130, 246);
        private static readonly Color DoluKoltuk = Color.FromArgb(156, 163, 175);
        private static readonly Color Vurgu = Color.FromArgb(37, 99, 235);
        private static readonly Color Soluk = Color.FromArgb(148, 163, 184);

        private const int KoltukBoyutu = 44;
        private const int KoltukAralik = 8;

        private readonly KatalogRepository _katalog;
        private readonly SeansRepository _seansRepo;
        private readonly BiletRepository _biletRepo;
        private readonly IOdemeServisi _odemeServisi = new SimulasyonOdemeServisi();
        private readonly DXErrorProvider _hata = new DXErrorProvider();

        private readonly HashSet<int> _secili = new HashSet<int>();
        private readonly Dictionary<int, SimpleButton> _koltukButonlari = new Dictionary<int, SimpleButton>();
        private SeansKaydi _secilenSeans;
        private List<SeansKaydi> _tumSeanslar = new List<SeansKaydi>();
        private string _secilenTur;
        private string _secilenSalon;
        private string _sonEposta = string.Empty;
        private bool _kartFormatliyor;

        private Panel pnlUst, pnlAdim, pnlIcerik, pnlSecim, pnlKoltuk, pnlOdeme, pnlSonuc, pnlBiletler, pnlHarita;
        private FlowLayoutPanel pnlSehirChip, pnlSinemaChip, pnlTurChip, pnlSalonChip;
        private GridControl grdSeanslar, grdBiletler;
        private GridView grvSeanslar, grvBiletler;
        private LabelControl lblBaslik, lblOzet, lblOdemeOzet, lblSonuc, lblAdim1, lblAdim2, lblAdim3;
        private DateEdit dtTarih;
        private TextEdit txtAd, txtSoyad, txtEposta, txtKartSahibi, txtKartNo, txtSkt, txtCvv, txtAramaEposta;
        private PictureBox picPoster;

        public AkilliSinemaBiletSistemi()
        {
            InitializeComponent();
            UserLookAndFeel.Default.SetSkinStyle("Office 2019 Colorful");

            var veritabani = new SinemaVeritabani(Veritabani.Baglanti.DizeAl());
            _katalog = new KatalogRepository(veritabani);
            _seansRepo = new SeansRepository(veritabani);
            _biletRepo = new BiletRepository(veritabani);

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
            pnlUst = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Koyu };

            var lblUst = new LabelControl { Text = "Akıllı Sinema Bilet Sistemi", Location = new Point(24, 14) };
            lblUst.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblUst.Appearance.ForeColor = Color.White;
            lblUst.Appearance.Options.UseForeColor = true;

            var lblAltBaslik = new LabelControl { Text = "Seans seç, koltuğunu belirle, biletini al", Location = new Point(26, 44) };
            lblAltBaslik.Appearance.ForeColor = Color.FromArgb(203, 213, 225);
            lblAltBaslik.Appearance.Options.UseForeColor = true;

            var btnSeanslar = IkincilButon("Seanslar", new Point(420, 19), new Size(100, 32));
            btnSeanslar.Click += (s, e) => EkraniGoster(pnlSecim);

            var btnBiletlerim = IkincilButon("Biletlerim", new Point(530, 19), new Size(100, 32));
            btnBiletlerim.Click += (s, e) =>
            {
                txtAramaEposta.Text = _sonEposta;
                EkraniGoster(pnlBiletler);
                if (_sonEposta.Length > 0)
                    BiletleriYukle();
            };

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
            dtTarih.DateTime = DateTime.Today;
            dtTarih.EditValueChanged += (s, e) => FiltreyiUygula();

            pnlUst.Controls.Add(lblTarih);
            pnlUst.Controls.Add(dtTarih);
            pnlUst.Controls.AddRange(new Control[] { lblUst, lblAltBaslik, btnSeanslar, btnBiletlerim });

            // Adım göstergesi
            pnlAdim = new Panel { Dock = DockStyle.Top, Height = 38, BackColor = Color.White };
            lblAdim1 = new LabelControl { Text = "1  Seans", Location = new Point(24, 10) };
            var ok1 = new LabelControl { Text = "›", Location = new Point(118, 8) };
            lblAdim2 = new LabelControl { Text = "2  Koltuk", Location = new Point(140, 10) };
            var ok2 = new LabelControl { Text = "›", Location = new Point(230, 8) };
            lblAdim3 = new LabelControl { Text = "3  Ödeme", Location = new Point(252, 10) };
            pnlAdim.Controls.AddRange(new Control[] { lblAdim1, ok1, lblAdim2, ok2, lblAdim3 });

            // İçerik ekranları
            pnlIcerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
            pnlSecim = new Panel { Dock = DockStyle.Fill, Visible = false };
            pnlKoltuk = new Panel { Dock = DockStyle.Fill, Visible = false };
            pnlOdeme = new Panel { Dock = DockStyle.Fill, Visible = false };
            pnlSonuc = new Panel { Dock = DockStyle.Fill, Visible = false };
            pnlBiletler = new Panel { Dock = DockStyle.Fill, Visible = false };

            SecimEkraniniKur();
            KoltukEkraniniKur();
            OdemeEkraniniKur();
            SonucEkraniniKur();
            BiletlerimiKur();

            pnlIcerik.Controls.AddRange(new Control[] { pnlBiletler, pnlSonuc, pnlOdeme, pnlKoltuk, pnlSecim });

            // Fill panel önce, üst paneller sonra eklenmeli.
            Controls.Add(pnlIcerik);
            Controls.Add(pnlAdim);
            Controls.Add(pnlUst);

            EtiketleriDuzenle(this);
            EkraniGoster(pnlSecim);
        }

        private void EkraniGoster(Panel hedef)
        {
            foreach (Control c in pnlIcerik.Controls)
            {
                if (c is Panel p)
                    p.Visible = p == hedef;
            }

            int adim = hedef == pnlSecim ? 1 : hedef == pnlKoltuk ? 2 : hedef == pnlOdeme ? 3 : 0;
            pnlAdim.Visible = adim > 0;
            if (adim > 0)
                AdimGuncelle(adim);
        }

        private void AdimGuncelle(int adim)
        {
            var etiketler = new[] { lblAdim1, lblAdim2, lblAdim3 };
            for (int i = 0; i < etiketler.Length; i++)
            {
                bool aktif = i + 1 == adim;
                etiketler[i].Appearance.ForeColor = aktif ? Vurgu : Soluk;
                etiketler[i].Appearance.Font = new Font("Segoe UI", 10F, aktif ? FontStyle.Bold : FontStyle.Regular);
                etiketler[i].Appearance.Options.UseForeColor = true;
                etiketler[i].Appearance.Options.UseFont = true;
            }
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
            grvSeanslar.Appearance.HeaderPanel.BackColor = Koyu;
            grvSeanslar.Appearance.HeaderPanel.ForeColor = Color.White;
            grvSeanslar.Appearance.HeaderPanel.Options.UseBackColor = true;
            grvSeanslar.Appearance.HeaderPanel.Options.UseForeColor = true;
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
            _secilenTur = null;
            _secilenSalon = null;

            try
            {
                _tumSeanslar = _katalog.YaklasanSeanslariGetir(sinema.SinemaId);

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

            var lblAd = new LabelControl { Text = "Ad", Location = new Point(20, 20) };
            txtAd = GirisOlustur(new Point(20, 42), 280);

            var lblSoyad = new LabelControl { Text = "Soyad", Location = new Point(20, 90) };
            txtSoyad = GirisOlustur(new Point(20, 112), 280);

            var lblEposta = new LabelControl { Text = "E-posta", Location = new Point(20, 160) };
            txtEposta = GirisOlustur(new Point(20, 182), 280);

            lblOzet = new LabelControl { Location = new Point(20, 228) };
            lblOzet.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            picPoster = new PictureBox
            {
                Location = new Point(20, 300),
                Size = new Size(120, 170),
                SizeMode = PictureBoxSizeMode.Zoom,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Zemin
            };

            var btnOdemeyeGec = BirincilButon("Ödemeye Geç", new Point(20, 490), new Size(280, 44));
            btnOdemeyeGec.Click += (s, e) => OdemeEkraninaGec();

            pnlSag.Controls.AddRange(new Control[]
            {
                lblAd, txtAd, lblSoyad, txtSoyad, lblEposta, txtEposta, lblOzet, picPoster, btnOdemeyeGec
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
            var secilen = grvSeanslar.GetFocusedRow() as SeansKaydi;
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

        private void KoltukEkranaDon()
        {
            EkraniGoster(pnlKoltuk);
        }

        // ---------- 3. Ödeme ----------

        private void OdemeEkraniniKur()
        {
            var lblOdemeBaslik = new LabelControl { Text = "Ödeme", Location = new Point(0, 0) };
            lblOdemeBaslik.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

            var pnlKart = new Panel
            {
                Location = new Point(0, 50),
                Size = new Size(460, 380),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblKartBaslik = new LabelControl { Text = "Kart Bilgileri (simülasyon)", Location = new Point(20, 16) };
            lblKartBaslik.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            var lblSahip = new LabelControl { Text = "Kart Sahibi", Location = new Point(20, 56) };
            txtKartSahibi = GirisOlustur(new Point(20, 78), 420);

            var lblNo = new LabelControl { Text = "Kart Numarası", Location = new Point(20, 118) };
            txtKartNo = GirisOlustur(new Point(20, 140), 420);
            txtKartNo.Properties.MaxLength = 19;
            txtKartNo.TextChanged += (s, e) => KartNoFormatla();

            var lblSkt = new LabelControl { Text = "Son Kullanma (AA/YY)", Location = new Point(20, 180) };
            txtSkt = GirisOlustur(new Point(20, 202), 200);
            txtSkt.Properties.MaxLength = 5;
            txtSkt.TextChanged += (s, e) => SktFormatla();

            var lblCvv = new LabelControl { Text = "CVV", Location = new Point(240, 180) };
            txtCvv = GirisOlustur(new Point(240, 202), 200);
            txtCvv.Properties.MaxLength = 4;
            txtCvv.Properties.PasswordChar = '*';

            var lblGuvenlik = new LabelControl
            {
                Text = "Kart bilgileri kaydedilmez. Test kartı: 4000 0000 0000 0002 (reddedilir)\n" +
                       "Onay testi için \"Test kartı üret\" butonunu kullanın.",
                Location = new Point(20, 250),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(420, 40)
            };
            lblGuvenlik.Appearance.ForeColor = Color.FromArgb(100, 116, 139);

            var btnTestKart = IkincilButon("Test kartı üret", new Point(20, 300), new Size(180, 30));
            btnTestKart.Click += (s, e) =>
            {
                txtKartNo.Text = OdemeBilgisi.TestKartNumarasiUret();
                txtSkt.Text = DateTime.Today.AddYears(3).ToString("MM/yy", CultureInfo.InvariantCulture);
                txtCvv.Text = "123";
            };

            pnlKart.Controls.AddRange(new Control[]
            {
                lblKartBaslik, lblSahip, txtKartSahibi, lblNo, txtKartNo,
                lblSkt, txtSkt, lblCvv, txtCvv, lblGuvenlik, btnTestKart
            });

            lblOdemeOzet = new LabelControl { Location = new Point(490, 50) };
            lblOdemeOzet.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);

            var btnOdemeGeri = IkincilButon("Geri", new Point(0, 460), new Size(120, 42));
            btnOdemeGeri.Click += (s, e) => KoltukEkranaDon();

            var btnOde = BirincilButon("Öde", new Point(490, 460), new Size(200, 44));
            btnOde.Click += (s, e) => OdemeYapTiklandi();

            pnlOdeme.Controls.AddRange(new Control[]
            {
                lblOdemeBaslik, pnlKart, lblOdemeOzet, btnOdemeGeri, btnOde
            });
        }

        private void OdemeEkraninaGec()
        {
            _hata.ClearErrors();

            if (_secili.Count == 0)
            {
                XtraMessageBox.Show("En az bir koltuk seçmelisiniz.");
                return;
            }

            bool gecerli = true;

            if (txtAd.Text.Trim().Length == 0)
            {
                _hata.SetError(txtAd, "Ad boş bırakılamaz.");
                gecerli = false;
            }

            if (txtSoyad.Text.Trim().Length == 0)
            {
                _hata.SetError(txtSoyad, "Soyad boş bırakılamaz.");
                gecerli = false;
            }

            if (!txtEposta.Text.Contains("@"))
            {
                _hata.SetError(txtEposta, "Geçerli bir e-posta adresi girin.");
                gecerli = false;
            }

            if (!gecerli)
                return;

            decimal toplam = _secili.Count * _secilenSeans.Fiyat;
            lblOdemeOzet.Text =
                $"Film: {_secilenSeans.FilmAd}\n" +
                $"Seans: {_secilenSeans.BaslangicZamani:dd.MM.yyyy HH:mm}\n" +
                $"Koltuk adedi: {_secili.Count}\n\n" +
                $"Ödenecek tutar:\n{toplam:N2} TL";

            txtKartSahibi.Text = string.Empty;
            txtKartNo.Text = string.Empty;
            txtSkt.Text = string.Empty;
            txtCvv.Text = string.Empty;

            EkraniGoster(pnlOdeme);
        }

        private void OdemeYapTiklandi()
        {
            _hata.ClearErrors();

            OdemeBilgisi bilgi;
            try
            {
                bilgi = new OdemeBilgisi(txtKartSahibi.Text, txtKartNo.Text, txtSkt.Text, txtCvv.Text);
            }
            catch (ArgumentException ex)
            {
                KartHatasiGoster(ex.Message);
                return;
            }

            decimal toplam = _secili.Count * _secilenSeans.Fiyat;
            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();
            string eposta = txtEposta.Text.Trim();

            OdemeSonucu sonuc = _odemeServisi.Ode(bilgi, toplam);
            if (!sonuc.Basarili)
            {
                XtraMessageBox.Show("Ödeme alınamadı: " + sonuc.Mesaj);
                return;
            }

            try
            {
                _biletRepo.SatinAl(_secilenSeans.SeansId, _secili.ToList(), ad, soyad, eposta);
            }
            catch (KoltukDoluException ex)
            {
                _odemeServisi.Iade(sonuc.IslemNo);
                XtraMessageBox.Show(ex.Message + " Ödemeniz iade edildi.");
                _secili.Clear();
                HaritayiYukle();
                OzetGuncelle();
                EkraniGoster(pnlKoltuk);
                return;
            }
            catch (Exception ex)
            {
                _odemeServisi.Iade(sonuc.IslemNo);
                XtraMessageBox.Show("Bilet kaydedilemedi, ödemeniz iade edildi: " + ex.Message);
                return;
            }

            _sonEposta = eposta;
            lblSonuc.Text =
                $"Ödeme alındı.\nİşlem no: {sonuc.IslemNo}\nKart: {bilgi.MaskeliNo}\n\n" +
                "Biletleriniz hazır. Tüm biletlerinizi \"Biletlerim\" bölümünden görebilirsiniz.";

            txtAd.Text = txtSoyad.Text = txtEposta.Text = string.Empty;
            txtKartSahibi.Text = txtKartNo.Text = txtSkt.Text = txtCvv.Text = string.Empty;

            EkraniGoster(pnlSonuc);
        }

        private void KartHatasiGoster(string mesaj)
        {
            string kucuk = mesaj.ToLowerInvariant();

            if (kucuk.Contains("kart sahibi"))
                _hata.SetError(txtKartSahibi, mesaj);
            else if (kucuk.Contains("numarası"))
                _hata.SetError(txtKartNo, mesaj);
            else if (kucuk.Contains("son kullanma"))
                _hata.SetError(txtSkt, mesaj);
            else if (kucuk.Contains("cvv"))
                _hata.SetError(txtCvv, mesaj);
            else
                XtraMessageBox.Show(mesaj);
        }

        // Kart numarasını 4'lü gruplara böler: 4111 1111 1111 1111
        private void KartNoFormatla()
        {
            if (_kartFormatliyor)
                return;

            _kartFormatliyor = true;
            string rakam = new string(txtKartNo.Text.Where(char.IsDigit).Take(19).ToArray());
            int grupSayisi = (rakam.Length + 3) / 4;
            string biçimli = string.Join(" ", Enumerable.Range(0, grupSayisi)
                .Select(i => rakam.Substring(i * 4, Math.Min(4, rakam.Length - i * 4))));

            txtKartNo.Text = biçimli;
            txtKartNo.SelectionStart = biçimli.Length;
            _kartFormatliyor = false;
        }

        // Son kullanma alanına AA/YY biçimini kendiliğinden uygular.
        private void SktFormatla()
        {
            if (_kartFormatliyor)
                return;

            _kartFormatliyor = true;
            string rakam = new string(txtSkt.Text.Where(char.IsDigit).Take(4).ToArray());
            string biçimli = rakam.Length > 2 ? rakam.Substring(0, 2) + "/" + rakam.Substring(2) : rakam;

            txtSkt.Text = biçimli;
            txtSkt.SelectionStart = biçimli.Length;
            _kartFormatliyor = false;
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
            btnBiletlerim.Click += (s, e) =>
            {
                txtAramaEposta.Text = _sonEposta;
                EkraniGoster(pnlBiletler);
                BiletleriYukle();
            };

            pnlSonuc.Controls.AddRange(new Control[] { lblSonucBaslik, lblSonuc, btnYeni, btnBiletlerim });
        }

        // ---------- 7. Biletlerim ----------

        private void BiletlerimiKur()
        {
            grdBiletler = new GridControl { Dock = DockStyle.Fill };
            grvBiletler = new GridView(grdBiletler);
            grdBiletler.MainView = grvBiletler;
            grvBiletler.OptionsBehavior.Editable = false;
            grvBiletler.OptionsView.ShowGroupPanel = false;
            grvBiletler.OptionsView.EnableAppearanceEvenRow = true;
            grvBiletler.Appearance.EvenRow.BackColor = Color.FromArgb(248, 250, 252);
            grvBiletler.Appearance.EvenRow.Options.UseBackColor = true;
            grvBiletler.Appearance.HeaderPanel.BackColor = Koyu;
            grvBiletler.Appearance.HeaderPanel.ForeColor = Color.White;
            grvBiletler.Appearance.HeaderPanel.Options.UseBackColor = true;
            grvBiletler.Appearance.HeaderPanel.Options.UseForeColor = true;

            var pnlArama = new Panel { Dock = DockStyle.Top, Height = 80, BackColor = Color.White };
            var lblArama = new LabelControl { Text = "Biletlerinizi görmek için e-posta adresinizi girin", Location = new Point(16, 12) };
            txtAramaEposta = GirisOlustur(new Point(16, 36), 320);

            var btnAra = BirincilButon("Biletlerimi Göster", new Point(350, 32), new Size(200, 34));
            btnAra.Click += (s, e) => BiletleriYukle();

            pnlArama.Controls.AddRange(new Control[] { lblArama, txtAramaEposta, btnAra });

            pnlBiletler.Controls.Add(grdBiletler);
            pnlBiletler.Controls.Add(pnlArama);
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
                XtraMessageBox.Show("Biletler yüklenemedi: " + ex.Message);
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

        private static TextEdit GirisOlustur(Point konum, int genislik)
        {
            return new TextEdit { Location = konum, Size = new Size(genislik, 26) };
        }

        private static SimpleButton BirincilButon(string metin, Point konum, Size boyut)
        {
            var btn = new SimpleButton { Text = metin, Location = konum, Size = boyut };
            btn.Appearance.BackColor = Vurgu;
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Appearance.Options.UseFont = true;
            return btn;
        }

        private static SimpleButton IkincilButon(string metin, Point konum, Size boyut)
        {
            var btn = new SimpleButton { Text = metin, Location = konum, Size = boyut };
            btn.Appearance.BackColor = Color.White;
            btn.Appearance.ForeColor = Koyu;
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            return btn;
        }
    }
}