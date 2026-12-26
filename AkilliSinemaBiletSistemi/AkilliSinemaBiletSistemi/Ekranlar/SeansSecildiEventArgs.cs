using SinemaCekirdek.Modeller;

namespace AkilliSinemaBiletSistemi.Ekranlar
{
    public class SeansSecildiEventArgs : EventArgs
    {
        public SeansSecildiEventArgs(SeansKaydi seans)
        {
            Seans = seans;
        }

        public SeansKaydi Seans { get; }
    }
}
