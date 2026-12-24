using System;
using System.Globalization;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using SinemaCekirdek.Istisnalar;
using SinemaCekirdek.Modeller;
using SinemaCekirdek.Odeme;
using SinemaCekirdek.Veritabani;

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

        private const int KoltukBoyutu = 44;
        private const int KoltukAralik = 8;

        private readonly KatalogRepository _katalog;
        private readonly SeansRepository _seansRepo;
        private readonly BiletRepository _biletRepo;
        private readonly IOdemeServisi _odemeServisi = new SimulasyonOdemeServisi();

        private readonly HashSet<int> _secili = new HashSet<int>();
        private readonly Dictionary<int, SimpleButton> _koltukButonlari = new Dictionary<int, SimpleButton>();
        private SeansKaydi _secilenSeans;

        private Panel pnlUst;
        private Panel pnlIcerik;
        private Panel pnlSecim;
        private Panel pnlKoltuk;
        private Panel pnlOdeme;
        private Panel pnlHarita;
        private FlowLayoutPanel pnlSehirChip;
        private FlowLayoutPanel pnlSinemaChip;
        private FlowLayoutPanel pnlTurChip;
        private List<SeansKaydi> _tumSeanslar = new List<SeansKaydi>();
        private string _secilenTur;
        private GridControl grdSeanslar;
        private GridView grvSeanslar;
        private LabelControl lblBaslik;
        private LabelControl lblOzet;
        private LabelControl lblOdemeOzet;
        private TextEdit txtAd;
        private TextEdit txtSoyad;
        private TextEdit txtEposta;
        private TextEdit txtKartSahibi;
        private TextEdit txtKartNo;
        private TextEdit txtSkt;
        private TextEdit txtCvv;
        private SimpleButton btnOde;
        private SimpleButton btnTestKart;
        private FlowLayoutPanel pnlSalonChip;
        private string _secilenSalon;
        private DateEdit dtTarih;
        private LabelControl lblTarih;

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

        private void SinemalariYukle(Sehir sehir)
        {
            _tumSeanslar.Clear();
            grdSeanslar.DataSource = null;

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

        private static void ChipleriOlustur<T>(FlowLayoutPanel panel, IEnumerable<T> ogeler,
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
        // ---------- Genel yerleşim ----------

        private void ArayuzuOlustur()
        {
            Text = "Akıllı Sinema Bilet Sistemi";
            ClientSize = new Size(1000, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Zemin;
            Font = new Font("Segoe UI", 9.5F);

            pnlUst = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Koyu };
            var lblUst = new LabelControl { Text = "Akıllı Sinema Bilet Sistemi", Location = new Point(24, 14) };
            lblUst.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblUst.Appearance.ForeColor = Color.White;
            var lblAltBaslik = new LabelControl { Text = "Seans seç, koltuğunu belirle, biletini al", Location = new Point(26, 44) };
            lblAltBaslik.Appearance.ForeColor = Color.FromArgb(203, 213, 225);
            pnlUst.Controls.Add(lblUst);
            pnlUst.Controls.Add(lblAltBaslik);

            lblTarih = new LabelControl
            {
                Text = "Tarih",
                Location = new Point(ClientSize.Width - 204, 14),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            lblTarih.Appearance.ForeColor = Color.White;
            lblTarih.Appearance.Options.UseForeColor = true;

            dtTarih = new DateEdit
            {
                Location = new Point(ClientSize.Width - 204, 36),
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

            pnlIcerik = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };
            pnlSecim = new Panel { Dock = DockStyle.Fill };
            pnlKoltuk = new Panel { Dock = DockStyle.Fill, Visible = false };
            pnlOdeme = new Panel { Dock = DockStyle.Fill, Visible = false };

            SecimEkraniniKur();
            KoltukEkraniniKur();
            OdemeEkraniniKur();

            pnlIcerik.Controls.Add(pnlOdeme);
            pnlIcerik.Controls.Add(pnlKoltuk);
            pnlIcerik.Controls.Add(pnlSecim);

            // Fill panel önce, üst panel sonra eklenmeli.
            Controls.Add(pnlIcerik);
            Controls.Add(pnlUst);
            EtiketleriDuzenle(this);
        }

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

        private void SeansGridiniAyarla()
        {
            if (grvSeanslar.Columns.Count == 0)
                return;
            grvSeanslar.Columns["SeansId"].Visible = false;
            grvSeanslar.Columns["FilmAd"].Caption = "Film";
            grvSeanslar.Columns["Tur"].Caption = "Tür";
            grvSeanslar.Columns["SalonAd"].Caption = "Salon";
            grvSeanslar.Columns["BaslangicZamani"].Caption = "Başlangıç";
            grvSeanslar.Columns["BaslangicZamani"].DisplayFormat.FormatType = FormatType.DateTime;
            grvSeanslar.Columns["BaslangicZamani"].DisplayFormat.FormatString = "dd.MM.yyyy HH:mm";
            grvSeanslar.Columns["Fiyat"].Caption = "Fiyat (TL)";
            grvSeanslar.Columns["Fiyat"].DisplayFormat.FormatType = FormatType.Numeric;
            grvSeanslar.Columns["Fiyat"].DisplayFormat.FormatString = "N2";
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
            txtAd = new TextEdit { Location = new Point(20, 42), Size = new Size(280, 24) };

            var lblSoyad = new LabelControl { Text = "Soyad", Location = new Point(20, 90) };
            txtSoyad = new TextEdit { Location = new Point(20, 112), Size = new Size(280, 24) };

            var lblEposta = new LabelControl { Text = "E-posta", Location = new Point(20, 160) };
            txtEposta = new TextEdit { Location = new Point(20, 182), Size = new Size(280, 24) };

            lblOzet = new LabelControl { Location = new Point(20, 240) };
            lblOzet.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            var btnOdemeyeGec = BirincilButon("Ödemeye Geç", new Point(20, 400), new Size(280, 44));
            btnOdemeyeGec.Click += (s, e) => OdemeEkraninaGec();

            pnlSag.Controls.AddRange(new Control[]
            {
                lblAd, txtAd, lblSoyad, txtSoyad, lblEposta, txtEposta, lblOzet, btnOdemeyeGec
            });

            var btnGeri = IkincilButon("Geri", new Point(0, 500), new Size(120, 40));
            btnGeri.Click += (s, e) => SecimEkranina();

            pnlKoltuk.Controls.AddRange(new Control[] { lblBaslik, pnlHarita, btnGeri, pnlSag });
        }

        private void KoltukEkraninaGec()
        {
            var secilen = grvSeanslar.GetFocusedRow() as SeansKaydi;
            if (secilen == null)
            {
                XtraMessageBox.Show("Lütfen önce bir seans seçin.");
                return;
            }

            _secilenSeans = secilen;
            _secili.Clear();
            lblBaslik.Text = $"{secilen.FilmAd}   |   {secilen.SalonAd}   |   {secilen.BaslangicZamani:dd.MM.yyyy HH:mm}";

            HaritayiYukle();
            OzetGuncelle();

            pnlSecim.Visible = false;
            pnlKoltuk.Visible = true;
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
                perde.Appearance.ForeColor = Koyu;
                perde.Appearance.Options.UseForeColor = true;
                pnlHarita.Controls.Add(perde);
                perde.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
                perde.Appearance.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                pnlHarita.Controls.Add(perde);

                foreach (var k in koltuklar)
                {
                    var btn = new SimpleButton
                    {
                        Text = k.Satir + k.Numara,
                        Size = new Size(KoltukBoyutu, KoltukBoyutu),
                        Location = new Point(
                            (k.Numara - 1) * (KoltukBoyutu + KoltukAralik),
                            30 + (k.Satir[0] - 'A') * (KoltukBoyutu + KoltukAralik)),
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

            var lblSkt = new LabelControl { Text = "Son Kullanma (AA/YY)", Location = new Point(20, 180) };
            txtSkt = GirisOlustur(new Point(20, 202), 200);
            txtSkt.Properties.MaxLength = 5;

            var lblCvv = new LabelControl { Text = "CVV", Location = new Point(240, 180) };
            txtCvv = GirisOlustur(new Point(240, 202), 200);
            txtCvv.Properties.MaxLength = 4;
            txtCvv.Properties.PasswordChar = '*';

            var lblGuvenlik = new LabelControl
            {
                Text = "Kart bilgileri kaydedilmez. Test kartı: 4000 0000 0000 0002 (reddedilir)\n" +
                       "Onay testi için Luhn geçerli herhangi bir numara ve gelecek bir tarih kullanın.",
                Location = new Point(20, 260),
                AutoSizeMode = LabelAutoSizeMode.None,
                Size = new Size(420, 60)
            };
            lblGuvenlik.Appearance.ForeColor = Color.FromArgb(100, 116, 139);

            btnTestKart = IkincilButon("Test kartı üret", new Point(20, 330), new Size(180, 30));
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

            btnOde = BirincilButon("Öde", new Point(490, 460), new Size(200, 44));
            btnOde.Click += (s, e) => OdemeYapTiklandi();

            pnlOdeme.Controls.AddRange(new Control[]
            {
                lblOdemeBaslik, pnlKart, lblOdemeOzet, btnOdemeGeri, btnOde
            });
        }


        private void OdemeEkraninaGec()
        {
            if (_secili.Count == 0)
            {
                XtraMessageBox.Show("En az bir koltuk seçmelisiniz.");
                return;
            }

            if (txtAd.Text.Trim().Length == 0 || txtSoyad.Text.Trim().Length == 0)
            {
                XtraMessageBox.Show("Ad ve soyad alanları boş bırakılamaz.");
                return;
            }

            if (!txtEposta.Text.Contains("@"))
            {
                XtraMessageBox.Show("Geçerli bir e-posta adresi girin.");
                return;
            }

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

            pnlKoltuk.Visible = false;
            pnlOdeme.Visible = true;
        }

        private void KoltukEkranaDon()
        {
            pnlOdeme.Visible = false;
            pnlKoltuk.Visible = true;
        }

        private void OdemeYapTiklandi()
        {
            OdemeBilgisi bilgi;
            try
            {
                bilgi = new OdemeBilgisi(txtKartSahibi.Text, txtKartNo.Text, txtSkt.Text, txtCvv.Text);
            }
            catch (ArgumentException ex)
            {
                XtraMessageBox.Show(ex.Message);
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
                KoltukEkranaDon();
                return;
            }
            catch (Exception ex)
            {
                _odemeServisi.Iade(sonuc.IslemNo);
                XtraMessageBox.Show("Bilet kaydedilemedi, ödemeniz iade edildi: " + ex.Message);
                return;
            }

            XtraMessageBox.Show(
                $"Ödeme alındı.\nİşlem no: {sonuc.IslemNo}\nKart: {bilgi.MaskeliNo}\n\nBiletleriniz hazır.",
                "Teşekkürler");

            txtAd.Text = txtSoyad.Text = txtEposta.Text = string.Empty;
            txtKartSahibi.Text = txtKartNo.Text = txtSkt.Text = txtCvv.Text = string.Empty;
            SecimEkranina();
        }

        // ---------- Ortak ----------

        private void SecimEkranina()
        {
            _secili.Clear();
            _koltukButonlari.Clear();
            pnlHarita.Controls.Clear();
            pnlOdeme.Visible = false;
            pnlKoltuk.Visible = false;
            pnlSecim.Visible = true;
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