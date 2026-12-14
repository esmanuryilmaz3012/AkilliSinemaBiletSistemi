using Microsoft.Data.SqlClient;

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
                using var baglanti = Veritabani.Baglanti.Olustur();
                baglanti.Open();

                using var komut = new SqlCommand("SELECT COUNT(*) FROM Filmler", baglanti);
                int filmSayisi = (int)komut.ExecuteScalar();

                MessageBox.Show($"Bağlantı başarılı. Film sayısı: {filmSayisi}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Veritabanı hatası: " + ex.Message);
            }
        }
    }
    
   
}
