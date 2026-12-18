using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;
using SinemaCekirdek.Istisnalar;
using SinemaCekirdek.Modeller;
using SinemaCekirdek.Veritabani;

namespace AkilliSinemaBiletSistemi
{
    public partial class AkilliSinemaBiletSistemi : Form
    {
        private const int KoltukBoyutu = 40;
        private const int KoltukAralik = 6;

        private readonly KatalogRepository _katalog;
        private readonly SeansRepository _seansRepo;
        private readonly BiletRepository _biletRepo;

        private readonly HashSet<int> _secili = new HashSet<int>();
        private readonly Dictionary<int, SimpleButton> _koltukButonlari = new Dictionary<int, SimpleButton>();
        private SeansKaydi _secilenSeans;

        private Panel pnlSecim;
        private Panel pnlKoltuk;
        private Panel pnlHarita;
        private ComboBoxEdit cmbSehir;
        private ComboBoxEdit cmbSinema;
        private GridControl grdSeanslar;
        private GridView grvSeanslar;
        private LabelControl lblBaslik;
        private LabelControl lblOzet;
        private TextEdit txtAd;
        private TextEdit txtSoyad;
        private TextEdit txtEposta;

        public AkilliSinemaBiletSistemi()
        {
            InitializeComponent();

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
                foreach (var sehir in _katalog.SehirleriGetir())
                    cmbSehir.Properties.Items.Add(sehir);

                if (cmbSehir.Properties.Items.Count > 0)
                    cmbSehir.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Şehirler yüklenemedi: " + ex.Message);
            }
        }

        private void ArayuzuOlustur()
        {
            Text = "Akıllı Sinema Bilet Sistemi";
            ClientSize = new Size(980, 660);
            StartPosition = FormStartPosition.CenterScreen;

            pnlSecim = new Panel { Dock = DockStyle.Fill };
            pnlKoltuk = new Panel { Dock = DockStyle.Fill, Visible = false };

            SecimEkraniniKur();
            KoltukEkraniniKur();

            Controls.Add(pnlKoltuk);
            Controls.Add(pnlSecim);
        }

        private void SecimEkraniniKur()
        {
            var lblSehir = new LabelControl { Text = "Şehir", Location = new Point(20, 20) };
            cmbSehir = new ComboBoxEdit { Location = new Point(20, 42), Size = new Size(200, 24) };
            cmbSehir.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            cmbSehir.SelectedIndexChanged += (s, e) => SinemalariYukle();

            var lblSinema = new LabelControl { Text = "Sinema", Location = new Point(240, 20) };
            cmbSinema = new ComboBoxEdit { Location = new Point(240, 42), Size = new Size(280, 24) };
            cmbSinema.Properties.TextEditStyle = TextEditStyles.DisableTextEditor;
            cmbSinema.SelectedIndexChanged += (s, e) => SeanslariYukle();

            grdSeanslar = new GridControl { Location = new Point(20, 80), Size = new Size(940, 500) };
            grvSeanslar = new GridView(grdSeanslar);
            grdSeanslar.MainView = grvSeanslar;
            grvSeanslar.OptionsBehavior.Editable = false;
            grvSeanslar.OptionsView.ShowGroupPanel = false;
            grdSeanslar.DoubleClick += (s, e) => KoltukEkraninaGec();

            var btnKoltukSec = new SimpleButton
            {
                Text = "Koltukları Seç",
                Location = new Point(20, 595),
                Size = new Size(180, 36)
            };
            btnKoltukSec.Click += (s, e) => KoltukEkraninaGec();

            pnlSecim.Controls.AddRange(new Control[]
            {
                lblSehir, cmbSehir, lblSinema, cmbSinema, grdSeanslar, btnKoltukSec
            });
        }

        private void KoltukEkraniniKur()
        {
            lblBaslik = new LabelControl { Location = new Point(20, 15) };
            pnlHarita = new Panel
            {
                Location = new Point(20, 50),
                Size = new Size(600, 520),
                AutoScroll = true
            };

            var lblAd = new LabelControl { Text = "Ad", Location = new Point(650, 60) };
            txtAd = new TextEdit { Location = new Point(650, 80), Size = new Size(280, 24) };

            var lblSoyad = new LabelControl { Text = "Soyad", Location = new Point(650, 115) };
            txtSoyad = new TextEdit { Location = new Point(650, 135), Size = new Size(280, 24) };

            var lblEposta = new LabelControl { Text = "E-posta", Location = new Point(650, 170) };
            txtEposta = new TextEdit { Location = new Point(650, 190), Size = new Size(280, 24) };

            lblOzet = new LabelControl { Location = new Point(650, 240) };

            var btnSatinAl = new SimpleButton
            {
                Text = "Satın Al",
                Location = new Point(650, 330),
                Size = new Size(180, 40)
            };
            btnSatinAl.Click += (s, e) => SatinAlTiklandi();

            var btnGeri = new SimpleButton
            {
                Text = "Geri",
                Location = new Point(20, 595),
                Size = new Size(120, 36)
            };
            btnGeri.Click += (s, e) => SecimEkranina();

            pnlKoltuk.Controls.AddRange(new Control[]
            {
                lblBaslik, pnlHarita, lblAd, txtAd, lblSoyad, txtSoyad,
                lblEposta, txtEposta, lblOzet, btnSatinAl, btnGeri
            });
        }

        private void SinemalariYukle()
        {
            grdSeanslar.DataSource = null;
            cmbSinema.Properties.Items.Clear();

            if (!(cmbSehir.SelectedItem is Sehir sehir))
                return;

            try
            {
                foreach (var sinema in _katalog.SinemalariGetir(sehir.SehirId))
                    cmbSinema.Properties.Items.Add(sinema);

                if (cmbSinema.Properties.Items.Count > 0)
                    cmbSinema.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Sinemalar yüklenemedi: " + ex.Message);
            }
        }

        private void SeanslariYukle()
        {
            grdSeanslar.DataSource = null;

            if (!(cmbSinema.SelectedItem is Sinema sinema))
                return;

            try
            {
                grdSeanslar.DataSource = _katalog.YaklasanSeanslariGetir(sinema.SinemaId);
                SeansGridiniAyarla();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Seanslar yüklenemedi: " + ex.Message);
            }
        }

        private void SeansGridiniAyarla()
        {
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
            lblBaslik.Text = $"{secilen.FilmAd}  |  {secilen.SalonAd}  |  " +
                             $"{secilen.BaslangicZamani:dd.MM.yyyy HH:mm}";

            HaritayiYukle();
            OzetGuncelle();

            pnlSecim.Visible = false;
            pnlKoltuk.Visible = true;
        }

        private void SecimEkranina()
        {
            pnlKoltuk.Visible = false;
            pnlSecim.Visible = true;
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

                int genislik = koltuklar.Max(k => k.Numara) * (KoltukBoyutu + KoltukAralik);
                var perde = new LabelControl
                {
                    Text = "PERDE",
                    Location = new Point(0, 0),
                    Size = new Size(genislik, 24)
                };
                perde.Appearance.TextOptions.HAlignment = HorzAlignment.Center;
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
                    btn.Appearance.BackColor = k.Dolu ? Color.Gray : Color.LightGreen;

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
                btn.Appearance.BackColor = Color.LightGreen;
            }
            else
            {
                _secili.Add(koltukId);
                btn.Appearance.BackColor = Color.SteelBlue;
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

        private void SatinAlTiklandi()
        {
            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();
            string eposta = txtEposta.Text.Trim();

            if (_secili.Count == 0)
            {
                XtraMessageBox.Show("En az bir koltuk seçmelisiniz.");
                return;
            }

            if (ad.Length == 0 || soyad.Length == 0)
            {
                XtraMessageBox.Show("Ad ve soyad alanları boş bırakılamaz.");
                return;
            }

            if (!eposta.Contains("@"))
            {
                XtraMessageBox.Show("Geçerli bir e-posta adresi girin.");
                return;
            }

            decimal toplam = _secili.Count * _secilenSeans.Fiyat;
            var onay = XtraMessageBox.Show(
                $"{_secili.Count} koltuk için {toplam:N2} TL ödeme simüle edilecek. Onaylıyor musunuz?",
                "Ödeme",
                MessageBoxButtons.YesNo);

            if (onay != DialogResult.Yes)
                return;

            try
            {
                _biletRepo.SatinAl(_secilenSeans.SeansId, _secili.ToList(), ad, soyad, eposta);

                XtraMessageBox.Show("Biletleriniz başarıyla alındı.");
                txtAd.Text = txtSoyad.Text = txtEposta.Text = string.Empty;
                SecimEkranina();
            }
            catch (KoltukDoluException ex)
            {
                XtraMessageBox.Show(ex.Message);
                _secili.Clear();
                HaritayiYukle();
                OzetGuncelle();
            }
            catch (Exception ex)
            {
                XtraMessageBox.Show("Satın alma tamamlanamadı: " + ex.Message);
            }
        }
    }
}