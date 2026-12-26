using System.Globalization;
using DevExpress.XtraEditors;
using SinemaCekirdek.Istisnalar;
using SinemaCekirdek.Modeller;
using SinemaCekirdek.Oneri;
using static AkilliSinemaBiletSistemi.Arayuz.Tema;

namespace AkilliSinemaBiletSistemi.Ekranlar
{
    // Kullanıcının yazdığı isteğe göre yapay zekadan seans önerisi alır.
    public class OneriEkrani : EkranTabani
    {
        private readonly IOneriServisi _oneriServisi;
        private List<SeansKaydi> _seanslar = new List<SeansKaydi>();

        private LabelControl lblSinema, lblDurum;
        private MemoEdit txtIstek;
        private SimpleButton btnOner;
        private Panel pnlSonuclar;

        public OneriEkrani(IOneriServisi oneriServisi)
        {
            _oneriServisi = oneriServisi;
            ArayuzuKur();
        }

        public event EventHandler<SeansSecildiEventArgs> SeansSecildi;

        public void SeanslariAyarla(string sinemaAd, List<SeansKaydi> seanslar)
        {
            _seanslar = seanslar;
            lblSinema.Text = $"{sinemaAd} için önümüzdeki 7 günün seanslarından öneri alırsınız.";
            lblDurum.Text = string.Empty;
            SonuclariTemizle();
        }

        private void ArayuzuKur()
        {
            var pnlIstek = new Panel { Dock = DockStyle.Top, Height = 230, BackColor = Color.White };

            var lblBaslik = new LabelControl { Text = "Ne izlemek istersin?", Location = new Point(20, 16) };
            lblBaslik.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

            lblSinema = new LabelControl { Location = new Point(20, 48) };

            txtIstek = new MemoEdit { Location = new Point(20, 74), Size = new Size(600, 56) };
            txtIstek.Properties.MaxLength = 300;
            txtIstek.Properties.NullValuePrompt = "Örneğin: Yarın akşam arkadaşlarımla gülebileceğimiz bir film";

            btnOner = BirincilButon("Öneri al", new Point(640, 74), new Size(160, 56));
            btnOner.Click += async (s, e) => await OneriAlAsync();

            pnlIstek.Controls.AddRange(new Control[] { lblBaslik, lblSinema, txtIstek, btnOner });

            int x = 20;
            foreach (string ornek in new[] { "Ailece komik bir film", "Yarın akşam gerilim", "Uygun fiyatlı romantik" })
            {
                var btnOrnek = IkincilButon(ornek, new Point(x, 142), new Size(190, 32));
                btnOrnek.Click += (s, e) => txtIstek.Text = ornek;
                pnlIstek.Controls.Add(btnOrnek);
                x += 200;
            }

            lblDurum = new LabelControl { Location = new Point(20, 194) };
            lblDurum.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            pnlIstek.Controls.Add(lblDurum);

            pnlSonuclar = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(0, 12, 0, 0) };

            Controls.Add(pnlSonuclar);
            Controls.Add(pnlIstek);
        }

        private async Task OneriAlAsync()
        {
            if (string.IsNullOrWhiteSpace(txtIstek.Text))
            {
                XtraMessageBox.Show("Önce nasıl bir film istediğinizi yazın.");
                return;
            }

            if (_seanslar.Count == 0)
            {
                XtraMessageBox.Show("Bu sinemada önümüzdeki 7 günde boş seans yok.");
                return;
            }

            btnOner.Enabled = false;
            lblDurum.Text = "Yapay zeka seansları inceliyor...";
            SonuclariTemizle();

            var sorulanSeanslar = _seanslar;
            try
            {
                var oneriler = await _oneriServisi.OnerAsync(txtIstek.Text, sorulanSeanslar);

                // Cevap beklenirken başka sinemaya geçildiyse eski sonuç gösterilmez.
                if (sorulanSeanslar == _seanslar)
                    SonuclariGoster(oneriler);
            }
            catch (OneriException ex)
            {
                lblDurum.Text = ex.Message;
            }
            catch (Exception ex)
            {
                lblDurum.Text = string.Empty;
                HataGoster("Öneri alınamadı", ex);
            }
            finally
            {
                btnOner.Enabled = true;
            }
        }

        private void SonuclariGoster(List<FilmOnerisi> oneriler)
        {
            lblDurum.Text = oneriler.Count == 0
                ? "Bu isteğe uygun bir seans bulunamadı. Farklı bir şekilde yazmayı deneyin."
                : "Senin için seçtiklerim:";

            // Dock = Top olan kontrollerde son eklenen en üstte durur, bu yüzden ters sırayla eklenir.
            foreach (var oneri in Enumerable.Reverse(oneriler))
                pnlSonuclar.Controls.Add(KartOlustur(oneri));
        }

        private Panel KartOlustur(FilmOnerisi oneri)
        {
            var seans = oneri.Seans;
            var cerceve = new Panel { Dock = DockStyle.Top, Height = 122, Padding = new Padding(0, 0, 0, 12) };
            var kart = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };

            var pnlButon = new Panel { Dock = DockStyle.Right, Width = 180 };
            var btnSec = BirincilButon("Koltuk seç", new Point(10, 34), new Size(150, 42));
            btnSec.Click += (s, e) => SeansSecildi?.Invoke(this, new SeansSecildiEventArgs(seans));
            pnlButon.Controls.Add(btnSec);

            var lblFilm = new LabelControl { Text = seans.FilmAd, Dock = DockStyle.Top, Padding = new Padding(20, 12, 0, 4) };
            lblFilm.Appearance.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblFilm.Appearance.ForeColor = Koyu;

            string zaman = seans.BaslangicZamani.ToString("dd MMMM dddd HH:mm", new CultureInfo("tr-TR"));
            var lblBilgi = new LabelControl
            {
                Text = $"{seans.Tur}  •  {zaman}  •  {seans.SalonAd}  •  {seans.Fiyat:N2} TL",
                Dock = DockStyle.Top,
                Padding = new Padding(20, 0, 0, 6)
            };
            lblBilgi.Appearance.ForeColor = Vurgu;

            var lblNeden = new LabelControl
            {
                Text = oneri.Neden,
                Dock = DockStyle.Top,
                AutoSizeMode = LabelAutoSizeMode.Vertical,
                Padding = new Padding(20, 0, 10, 0)
            };
            lblNeden.Appearance.ForeColor = Koyu;

            kart.Controls.AddRange(new Control[] { lblNeden, lblBilgi, lblFilm, pnlButon });
            cerceve.Controls.Add(kart);
            return cerceve;
        }

        private void SonuclariTemizle()
        {
            foreach (Control kart in pnlSonuclar.Controls.Cast<Control>().ToList())
                kart.Dispose();
        }
    }
}
