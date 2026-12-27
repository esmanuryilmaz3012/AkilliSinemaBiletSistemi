using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using SinemaCekirdek.Istisnalar;
using SinemaCekirdek.Modeller;
using SinemaCekirdek.Veritabani;
using static AkilliSinemaBiletSistemi.Arayuz.Tema;

namespace AkilliSinemaBiletSistemi.Ekranlar
{
    // Giriş ve kayıt aynı kartta durur, alttaki butonla birinden diğerine geçilir.
    public class GirisEkrani : EkranTabani
    {
        private const int KartGenisligi = 420;
        private const int AlanGenisligi = KartGenisligi - 60;

        private readonly KullaniciRepository _kullaniciRepo;
        private readonly DXErrorProvider _hata = new DXErrorProvider();
        private bool _kayitModu;

        private Panel pnlKart, pnlAdSoyad, pnlTekrar;
        private LabelControl lblBaslik, lblAciklama;
        private TextEdit txtAd, txtSoyad, txtEposta, txtSifre, txtTekrar;
        private SimpleButton btnGonder, btnModDegistir;

        public GirisEkrani(KullaniciRepository kullaniciRepo)
        {
            _kullaniciRepo = kullaniciRepo;
            ArayuzuKur();
            ModAyarla(false);
        }

        public event EventHandler<GirisYapildiEventArgs> GirisYapildi;

        public override void EkranAcildi()
        {
            ModAyarla(false);
            txtEposta.Focus();
        }

        private void ArayuzuKur()
        {
            pnlKart = new Panel { Width = KartGenisligi, BackColor = Color.White };

            var pnlBaslik = Bolum(92);
            lblBaslik = new LabelControl { Location = new Point(30, 26) };
            lblBaslik.Appearance.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblAciklama = new LabelControl { Location = new Point(30, 62) };
            pnlBaslik.Controls.AddRange(new Control[] { lblBaslik, lblAciklama });

            pnlAdSoyad = Bolum(66);
            txtAd = AlanEkle(pnlAdSoyad, "Ad", 30, 172, 50);
            txtSoyad = AlanEkle(pnlAdSoyad, "Soyad", 218, 172, 50);

            var pnlEposta = Bolum(66);
            txtEposta = AlanEkle(pnlEposta, "E-posta", 30, AlanGenisligi, 150);

            var pnlSifre = Bolum(66);
            txtSifre = AlanEkle(pnlSifre, "Şifre", 30, AlanGenisligi, 100);
            txtSifre.Properties.UseSystemPasswordChar = true;

            pnlTekrar = Bolum(66);
            txtTekrar = AlanEkle(pnlTekrar, "Şifre (tekrar)", 30, AlanGenisligi, 100);
            txtTekrar.Properties.UseSystemPasswordChar = true;

            var pnlButonlar = Bolum(126);
            btnGonder = BirincilButon("", new Point(30, 12), new Size(AlanGenisligi, 42));
            btnGonder.Click += (s, e) => Gonder();
            btnModDegistir = IkincilButon("", new Point(30, 64), new Size(AlanGenisligi, 34));
            btnModDegistir.Click += (s, e) => ModAyarla(!_kayitModu);
            pnlButonlar.Controls.AddRange(new Control[] { btnGonder, btnModDegistir });

            // Dock = Top olan panellerde son eklenen en üstte durur.
            pnlKart.Controls.AddRange(new Control[]
            {
                pnlButonlar, pnlTekrar, pnlSifre, pnlEposta, pnlAdSoyad, pnlBaslik
            });

            Controls.Add(pnlKart);
            Resize += (s, e) => KartiOrtala();
        }

        private static Panel Bolum(int yukseklik)
        {
            return new Panel { Dock = DockStyle.Top, Height = yukseklik };
        }

        private TextEdit AlanEkle(Panel panel, string baslik, int x, int genislik, int enFazla)
        {
            var kutu = GirisOlustur(new Point(x, 22), genislik);
            kutu.Properties.MaxLength = enFazla;
            kutu.KeyDown += (s, e) =>
            {
                if (e.KeyCode != Keys.Enter)
                    return;

                e.SuppressKeyPress = true;
                Gonder();
            };

            panel.Controls.Add(new LabelControl { Text = baslik, Location = new Point(x, 2) });
            panel.Controls.Add(kutu);
            return kutu;
        }

        private void ModAyarla(bool kayit)
        {
            _kayitModu = kayit;
            _hata.ClearErrors();
            txtSifre.Text = txtTekrar.Text = string.Empty;

            lblBaslik.Text = kayit ? "Kayıt ol" : "Giriş yap";
            lblAciklama.Text = kayit ? "Biletlerini tek yerden takip et." : "Biletlerini görmek ve bilet almak için giriş yap.";
            btnGonder.Text = kayit ? "Kayıt ol" : "Giriş yap";
            btnModDegistir.Text = kayit ? "Zaten hesabım var" : "Hesabım yok, kayıt ol";

            pnlAdSoyad.Visible = pnlTekrar.Visible = kayit;
            pnlKart.Height = 350 + (kayit ? pnlAdSoyad.Height + pnlTekrar.Height : 0);
            KartiOrtala();
        }

        private void KartiOrtala()
        {
            pnlKart.Location = new Point((Width - pnlKart.Width) / 2, Math.Max(0, (Height - pnlKart.Height) / 3));
        }

        private void Gonder()
        {
            _hata.ClearErrors();

            if (_kayitModu && txtSifre.Text != txtTekrar.Text)
            {
                _hata.SetError(txtTekrar, "Şifreler aynı değil.");
                return;
            }

            try
            {
                Kullanici kullanici = _kayitModu
                    ? _kullaniciRepo.KayitOl(txtAd.Text, txtSoyad.Text, txtEposta.Text, txtSifre.Text)
                    : _kullaniciRepo.GirisYap(txtEposta.Text, txtSifre.Text);

                if (kullanici == null)
                {
                    XtraMessageBox.Show("E-posta veya şifre hatalı.");
                    return;
                }

                AlanlariTemizle();
                GirisYapildi?.Invoke(this, new GirisYapildiEventArgs(kullanici));
            }
            catch (ArgumentException ex)
            {
                AlanHatasiGoster(ex.Message);
            }
            catch (EpostaKayitliException ex)
            {
                _hata.SetError(txtEposta, ex.Message);
            }
            catch (Exception ex)
            {
                HataGoster("İşlem yapılamadı", ex);
            }
        }

        private void AlanlariTemizle()
        {
            foreach (var kutu in new[] { txtAd, txtSoyad, txtEposta, txtSifre, txtTekrar })
                kutu.Text = string.Empty;
        }

        private void AlanHatasiGoster(string mesaj)
        {
            if (mesaj.StartsWith("Ad "))
                _hata.SetError(txtAd, mesaj);
            else if (mesaj.StartsWith("Soyad"))
                _hata.SetError(txtSoyad, mesaj);
            else if (mesaj.StartsWith("Şifre"))
                _hata.SetError(txtSifre, mesaj);
            else
                _hata.SetError(txtEposta, mesaj);
        }
    }
}
