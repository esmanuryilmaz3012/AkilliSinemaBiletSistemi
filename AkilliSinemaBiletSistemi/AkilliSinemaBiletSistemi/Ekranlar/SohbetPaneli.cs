using System.Globalization;
using AkilliSinemaBiletSistemi.Arayuz;
using DevExpress.XtraEditors;
using SinemaCekirdek.Istisnalar;
using SinemaCekirdek.Modeller;
using SinemaCekirdek.Oneri;
using SinemaCekirdek.Veritabani;
using static AkilliSinemaBiletSistemi.Arayuz.Tema;

namespace AkilliSinemaBiletSistemi.Ekranlar
{
    // Sağ alttaki ikona basınca açılan yapay zeka sohbeti.
    public class SohbetPaneli : UserControl
    {
        private const int Genislik = 370;
        private const int Yukseklik = 520;
        private const int Kenar = 12;
        private const int IcerikGenisligi = Genislik - 2 * Kenar - 20;  // 20: kaydırma çubuğu payı

        private readonly IOneriServisi _oneriServisi;
        private readonly KatalogRepository _katalog;
        private readonly List<SohbetMesaji> _gecmis = new List<SohbetMesaji>();
        private Sinema _sinema;
        private bool _cevapBekleniyor;
        private int _sonrakiY;

        private LabelControl lblSinema;
        private Panel pnlMesajlar;
        private TextEdit txtMesaj;
        private SimpleButton btnGonder;

        public SohbetPaneli(IOneriServisi oneriServisi, KatalogRepository katalog)
        {
            _oneriServisi = oneriServisi;
            _katalog = katalog;
            ArayuzuKur();
        }

        public event EventHandler<SeansSecildiEventArgs> SeansSecildi;

        // Öneriler seçili sinemadan yapılır. Sinema değişince sohbet baştan başlar.
        public void SinemaAyarla(Sinema sinema)
        {
            if (_sinema != null && _sinema.SinemaId == sinema.SinemaId)
                return;

            _sinema = sinema;
            lblSinema.Text = sinema.Ad + " için öneriyor";
            SohbetiBaslat();
        }

        public void AcKapat()
        {
            Visible = !Visible;
            if (Visible)
                txtMesaj.Focus();
        }

        private void ArayuzuKur()
        {
            Size = new Size(Genislik, Yukseklik);
            Padding = new Padding(1);
            BackColor = Color.FromArgb(203, 213, 225);  // 1 piksellik kenarlık rengi
            Visible = false;

            var pnlBaslik = new Panel { Dock = DockStyle.Top, Height = 60, BackColor = Koyu };
            var ikon = new AsistanIkonu(40, false) { Location = new Point(12, 10) };

            var lblBaslik = new LabelControl { Text = "Sinema Asistanı", Location = new Point(62, 11) };
            lblBaslik.Appearance.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblBaslik.Appearance.ForeColor = Color.White;

            lblSinema = new LabelControl { Location = new Point(62, 34) };
            lblSinema.Appearance.ForeColor = Color.FromArgb(203, 213, 225);

            var btnKapat = new SimpleButton
            {
                Text = "✕",
                Location = new Point(Genislik - 46, 14),
                Size = new Size(32, 32),
                PaintStyle = DevExpress.XtraEditors.Controls.PaintStyles.Light
            };
            btnKapat.Appearance.ForeColor = Color.White;
            btnKapat.Click += (s, e) => AcKapat();
            pnlBaslik.Controls.AddRange(new Control[] { ikon, lblBaslik, lblSinema, btnKapat });

            var pnlYaz = new Panel { Dock = DockStyle.Bottom, Height = 56, BackColor = Color.White };
            txtMesaj = GirisOlustur(new Point(Kenar, 16), 250);
            txtMesaj.Properties.MaxLength = 300;
            txtMesaj.Properties.NullValuePrompt = "Nasıl bir film istersin?";
            txtMesaj.KeyDown += async (s, e) =>
            {
                if (e.KeyCode != Keys.Enter)
                    return;

                e.SuppressKeyPress = true;
                await MesajGonderAsync();
            };

            btnGonder = BirincilButon("Gönder", new Point(272, 11), new Size(84, 34));
            btnGonder.Click += async (s, e) => await MesajGonderAsync();
            pnlYaz.Controls.AddRange(new Control[] { txtMesaj, btnGonder });

            pnlMesajlar = new Panel { Dock = DockStyle.Fill, BackColor = Zemin, AutoScroll = true };
            pnlMesajlar.AutoScrollMargin = new Size(0, Kenar);

            Controls.Add(pnlMesajlar);
            Controls.Add(pnlYaz);
            Controls.Add(pnlBaslik);
        }

        private void SohbetiBaslat()
        {
            _gecmis.Clear();
            foreach (Control c in pnlMesajlar.Controls.Cast<Control>().ToList())
                c.Dispose();

            _sonrakiY = Kenar;
            BalonEkle("Merhaba! Bugün nasıl bir film izlemek istersin? Türü, günü ya da bütçeni yaz, " +
                      "sana uygun seansları bulayım.", false);
        }

        private async Task MesajGonderAsync()
        {
            string metin = txtMesaj.Text.Trim();
            if (metin.Length == 0 || _cevapBekleniyor || _sinema == null)
                return;

            var sorulanSinema = _sinema;
            var soru = new SohbetMesaji(true, metin);

            txtMesaj.Text = string.Empty;
            BalonEkle(metin, true);
            _gecmis.Add(soru);

            int bekleyenY = _sonrakiY;
            var bekleyen = BalonEkle("Yazıyor...", false);
            BeklemeDurumu(true);

            OneriCevabi cevap = null;
            string hata = null;
            try
            {
                cevap = await _oneriServisi.CevaplaAsync(_gecmis, SeanslariGetir());
            }
            catch (OneriException ex)
            {
                hata = ex.Message;
            }
            catch (Exception ex)
            {
                hata = "Bir sorun oluştu: " + ex.Message;
            }

            if (IsDisposed)
                return;

            BeklemeDurumu(false);

            // Cevap beklenirken başka sinemaya geçildiyse sohbet sıfırlanmıştır, eski cevap atılır.
            if (sorulanSinema != _sinema)
                return;

            bekleyen.Dispose();
            _sonrakiY = bekleyenY;

            if (hata != null)
            {
                _gecmis.Remove(soru);
                BalonEkle(hata, false);
                return;
            }

            CevabiGoster(cevap);
        }

        private List<SeansKaydi> SeanslariGetir()
        {
            return _katalog.YaklasanSeanslariGetir(_sinema.SinemaId)
                .Where(s => s.BosKoltuk > 0 && s.BaslangicZamani < DateTime.Today.AddDays(7))
                .ToList();
        }

        private void BeklemeDurumu(bool bekleniyor)
        {
            _cevapBekleniyor = bekleniyor;
            btnGonder.Enabled = !bekleniyor;
        }

        private void CevabiGoster(OneriCevabi cevap)
        {
            int cevapY = _sonrakiY;
            BalonEkle(cevap.Mesaj, false);
            foreach (var oneri in cevap.Oneriler)
                Ekle(KartOlustur(oneri), Kenar);

            // Öneriler uzunsa sohbet cevabın başından okunabilsin.
            pnlMesajlar.AutoScrollPosition = new Point(0, cevapY - Kenar);

            // Önerilen seanslar da geçmişe yazılır ki "daha ucuzu var mı?" gibi sorular anlaşılsın.
            string gecmisMetni = cevap.Mesaj;
            if (cevap.Oneriler.Count > 0)
                gecmisMetni += " (Önerdiğim seanslar: " +
                               string.Join(", ", cevap.Oneriler.Select(o => o.Seans.SeansId + " " + o.Seans.FilmAd)) + ")";
            _gecmis.Add(new SohbetMesaji(false, gecmisMetni));
        }

        private SohbetBalonu BalonEkle(string metin, bool kullanicidan)
        {
            var balon = new SohbetBalonu(metin, kullanicidan, 270);
            Ekle(balon, kullanicidan ? Kenar + IcerikGenisligi - balon.Width : Kenar);
            return balon;
        }

        // Kontrolü sohbetin en altına ekler ve oraya kaydırır.
        private void Ekle(Control kontrol, int x)
        {
            kontrol.Location = new Point(x, _sonrakiY + pnlMesajlar.AutoScrollPosition.Y);
            pnlMesajlar.Controls.Add(kontrol);
            _sonrakiY += kontrol.Height + 10;
            pnlMesajlar.AutoScrollPosition = new Point(0, _sonrakiY);
        }

        private Panel KartOlustur(FilmOnerisi oneri)
        {
            var seans = oneri.Seans;
            var kart = new Panel { Width = IcerikGenisligi, BackColor = Color.White };

            var lblFilm = new LabelControl { Text = seans.FilmAd, Location = new Point(12, 10) };
            lblFilm.Appearance.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblFilm.Appearance.ForeColor = Koyu;

            string zaman = seans.BaslangicZamani.ToString("dd MMMM dddd HH:mm", new CultureInfo("tr-TR"));
            var lblBilgi = new LabelControl
            {
                Text = $"{seans.Tur}  •  {zaman}\n{seans.SalonAd}  •  {seans.Fiyat:N2} TL",
                Location = new Point(12, 34)
            };
            lblBilgi.Appearance.ForeColor = Vurgu;

            var lblNeden = new LabelControl
            {
                Text = oneri.Neden,
                Location = new Point(12, 72),
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Width = IcerikGenisligi - 24
            };
            lblNeden.Appearance.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap;
            lblNeden.Appearance.ForeColor = Koyu;

            kart.Controls.AddRange(new Control[] { lblFilm, lblBilgi, lblNeden });

            int butonY = lblNeden.Bottom + 10;
            var btnSec = BirincilButon("Koltuk seç", new Point(12, butonY), new Size(IcerikGenisligi - 24, 34));
            btnSec.Click += (s, e) => SeansSecildi?.Invoke(this, new SeansSecildiEventArgs(seans));
            kart.Controls.Add(btnSec);
            kart.Height = btnSec.Bottom + 12;
            return kart;
        }
    }
}
