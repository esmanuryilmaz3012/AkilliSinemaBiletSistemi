using SinemaCekirdek.Modeller;

namespace AkilliSinemaBiletSistemi.Ekranlar
{
    public class GirisYapildiEventArgs : EventArgs
    {
        public GirisYapildiEventArgs(Kullanici kullanici)
        {
            Kullanici = kullanici;
        }

        public Kullanici Kullanici { get; }
    }
}
