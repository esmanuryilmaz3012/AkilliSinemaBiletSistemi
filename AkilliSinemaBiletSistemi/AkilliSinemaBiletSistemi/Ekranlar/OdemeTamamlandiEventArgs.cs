namespace AkilliSinemaBiletSistemi.Ekranlar
{
    public class OdemeTamamlandiEventArgs : EventArgs
    {
        public OdemeTamamlandiEventArgs(string islemNo, string maskeliKart)
        {
            IslemNo = islemNo;
            MaskeliKart = maskeliKart;
        }

        public string IslemNo { get; }
        public string MaskeliKart { get; }
    }
}
