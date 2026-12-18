namespace SinemaCekirdek.Odeme
{
    public class OdemeSonucu
    {
        public OdemeSonucu(bool basarili, string islemNo, string mesaj)
        {
            Basarili = basarili;
            IslemNo = islemNo;
            Mesaj = mesaj;
        }

        public bool Basarili { get; }
        public string IslemNo { get; }
        public string Mesaj { get; }
    }
}