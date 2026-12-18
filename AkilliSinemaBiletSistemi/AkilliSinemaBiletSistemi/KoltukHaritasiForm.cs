using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using DevExpress.XtraEditors;
using SinemaCekirdek.Modeller;
using SinemaCekirdek.Veritabani;

namespace AkilliSinemaBiletSistemi
{
    public partial class KoltukHaritasiForm : Form
    {
        private const int Boyut = 44;
        private const int Bosluk = 6;
        private const int Sol = 20;
        private const int Ust = 50;

        private readonly int _seansId;
        private readonly SeansRepository _repo;
        private readonly HashSet<int> _secili = new HashSet<int>();

        public KoltukHaritasiForm(int seansId)
        {
            InitializeComponent();
            _seansId = seansId;
            _repo = new SeansRepository(
                new SinemaVeritabani(Veritabani.Baglanti.DizeAl()));

            this.Load += KoltukHaritasiForm_Load;
        }

        private void KoltukHaritasiForm_Load(object sender, EventArgs e)
        {
            try
            {
                var koltuklar = _repo.SeansKoltuklariniGetir(_seansId);

                if (koltuklar.Count == 0)
                {
                    MessageBox.Show("Bu seans için koltuk bulunamadı.");
                    return;
                }

                KoltuklariCiz(koltuklar);
                OzetGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Koltuklar yüklenemedi: " + ex.Message);
            }
        }

        private void KoltuklariCiz(List<KoltukDurumu> koltuklar)
        {
            pnlHarita.Controls.Clear();

            var perde = new Label
            {
                Text = "PERDE",
                Left = Sol,
                Top = 10,
                Width = koltuklar.Max(k => k.Numara) * (Boyut + Bosluk),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.LightGray
            };
            pnlHarita.Controls.Add(perde);

            foreach (var k in koltuklar)
            {
                var btn = new SimpleButton
                {
                    Text = k.Satir + k.Numara,
                    Width = Boyut,
                    Height = Boyut,
                    Left = Sol + (k.Numara - 1) * (Boyut + Bosluk),
                    Top = Ust + (k.Satir[0] - 'A') * (Boyut + Bosluk),
                    Tag = k.KoltukId,
                    Enabled = !k.Dolu
                };

                btn.Appearance.Options.UseBackColor = true;
                btn.Appearance.BackColor = k.Dolu ? Color.Gray : Color.LightGreen;

                btn.Click += KoltukTiklandi;
                pnlHarita.Controls.Add(btn);
            }
        }

        private void KoltukTiklandi(object sender, EventArgs e)
        {
            var btn = (SimpleButton)sender;
            int koltukId = (int)btn.Tag;

            if (_secili.Contains(koltukId))
            {
                _secili.Remove(koltukId);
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
            lblSecim.Text = $"Seçili koltuk sayısı: {_secili.Count}";
        }
    }
}