using Microsoft.Data.SqlClient;
using System;

namespace AkilliSinemaBiletSistemi
{
    public partial class AkilliSinemaBiletSistemi : Form
    {
        public AkilliSinemaBiletSistemi()
        {
            InitializeComponent();
        }

        private void AkilliSinemaBiletSistemi_Load(object sender, EventArgs e)
        {
            try
            {
                var veritabani = new SinemaCekirdek.Veritabani.SinemaVeritabani(
                    Veritabani.Baglanti.DizeAl());
                var repo = new SinemaCekirdek.Veritabani.FilmRepository(veritabani);

                gridControl1.DataSource = repo.Listele();
                new KoltukHaritasiForm(1).Show();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenemedi: " + ex.Message);
            }
        }
    }
    
   
}
