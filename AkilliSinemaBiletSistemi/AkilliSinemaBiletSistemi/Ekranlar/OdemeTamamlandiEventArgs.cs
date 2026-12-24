namespace AkilliSinemaBiletSistemi.Ekranlar
{
    public class OdemeTamamlandiEventArgs : EventArgs
    {
        public OdemeTamamlandiEventArgs(string islemNo, string maskeliKart, string eposta)
        {
            IslemNo = islemNo;
            MaskeliKart = maskeliKart;
            Eposta = eposta;
        }

        public string IslemNo { get; }
        public string MaskeliKart { get; }
        public string Eposta { get; }
    }
}
