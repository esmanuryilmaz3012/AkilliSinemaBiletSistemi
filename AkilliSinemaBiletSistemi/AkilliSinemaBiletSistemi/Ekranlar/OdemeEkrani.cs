using System.Globalization;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.DXErrorProvider;
using SinemaCekirdek.Istisnalar;
using SinemaCekirdek.Modeller;
using SinemaCekirdek.Odeme;
using SinemaCekirdek.Veritabani;
using static AkilliSinemaBiletSistemi.Arayuz.Tema;

namespace AkilliSinemaBiletSistemi.Ekranlar
{
    public class OdemeEkrani : EkranTabani
    {
        private readonly IOdemeServisi _odemeServisi;
        private readonly BiletRepository _biletRepo;
        private readonly DXErrorProvider _hata = new DXErrorProvider();
        private Siparis _siparis;
        private bool _kartFormatliyor;

        private LabelControl lblOdemeOzet;
        private TextEdit txtKartSahibi, txtKartNo, txtSkt, txtCvv;

        public OdemeEkrani(IOdemeServisi odemeServisi, BiletRepository biletRepo)
        {
            _odemeServisi = odemeServisi;
            _biletRepo = biletRepo;
            ArayuzuKur();
        }

        public event EventHandler GeriIstendi;
        public event EventHandler KoltukDolu;
        public event EventHandler<OdemeTamamlandiEventArgs> OdemeTamamlandi;

        public void SiparisAyarla(Siparis siparis)
        {
            _siparis = siparis;
            lblOdemeOzet.Text =
                $"Film: {siparis.Seans.FilmAd}\n" +
                $"Seans: {siparis.Seans.BaslangicZamani:dd.MM.yyyy HH:mm}\n" +
                $"Koltuk adedi: {siparis.KoltukIds.Count}\n\n" +
                $"Ödenecek tutar:\n{siparis.Toplam:N2} TL";
        }

        public override void EkranAcildi()
        {
            KartiTemizle();
        }

        private void KartiTemizle()
        {
            _hata.ClearErrors();
            txtKartSahibi.Text = txtKartNo.Text = txtSkt.Text = txtCvv.Text = string.Empty;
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

            OdemeSonucu sonuc = _odemeServisi.Ode(bilgi, _siparis.Toplam);
            if (!sonuc.Basarili)
            {
                XtraMessageBox.Show("Ödeme alınamadı: " + sonuc.Mesaj);
                return;
            }

            try
            {
                _biletRepo.SatinAl(_siparis.Seans.SeansId, _siparis.KoltukIds, _siparis.Alici.MusteriId);
            }
            catch (KoltukDoluException ex)
            {
                _odemeServisi.Iade(sonuc.IslemNo);
                XtraMessageBox.Show(ex.Message + " Ödemeniz iade edildi.");
                KoltukDolu?.Invoke(this, EventArgs.Empty);
                return;
            }
            catch (Exception ex)
            {
                _odemeServisi.Iade(sonuc.IslemNo);
                HataGoster("Bilet kaydedilemedi, ödemeniz iade edildi", ex);
                return;
            }

            KartiTemizle();
            OdemeTamamlandi?.Invoke(this, new OdemeTamamlandiEventArgs(sonuc.IslemNo, bilgi.MaskeliNo));
        }

        private void ArayuzuKur()
        {
            var lblOdemeBaslik = new LabelControl { Text = "Ödeme", Location = new Point(0, 0) };
            lblOdemeBaslik.Appearance.Font = new Font("Segoe UI", 14F, FontStyle.Bold);

            var pnlKart = new Panel
            {
                Location = new Point(0, 50),
                Size = new Size(460, 380),
                BackColor = Color.White,
                BorderStyle = BorderStyle.None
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
            btnOdemeGeri.Click += (s, e) => GeriIstendi?.Invoke(this, EventArgs.Empty);

            var btnOde = BirincilButon("Öde", new Point(490, 460), new Size(200, 44));
            btnOde.Click += (s, e) => OdemeYapTiklandi();

            var pnlOrta = new Panel { Size = new Size(690, 510) };
            pnlOrta.Controls.AddRange(new Control[]
            {
                lblOdemeBaslik, pnlKart, lblOdemeOzet, btnOdemeGeri, btnOde
            });

            Controls.Add(pnlOrta);
            OrtadaTut(this, pnlOrta);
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
    }
}
