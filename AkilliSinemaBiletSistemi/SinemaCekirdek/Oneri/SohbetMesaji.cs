namespace SinemaCekirdek.Oneri
{
    // Sohbet geçmişindeki tek bir mesaj.
    public class SohbetMesaji
    {
        public SohbetMesaji(bool kullanicidan, string metin)
        {
            Kullanicidan = kullanicidan;
            Metin = metin;
        }

        public bool Kullanicidan { get; }
        public string Metin { get; }
    }
}
