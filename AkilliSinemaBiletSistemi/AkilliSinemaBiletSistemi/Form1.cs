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
                var repo = new Veritabani.FilmRepository();
                gridControl1.DataSource = repo.Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veriler yüklenemedi: " + ex.Message);
            }
        }
    }
    
   
}
