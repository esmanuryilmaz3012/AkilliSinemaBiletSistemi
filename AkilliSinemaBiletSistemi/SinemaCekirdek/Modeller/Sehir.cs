namespace SinemaCekirdek.Modeller
{
    public class Sehir
    {
        public Sehir(int sehirId, string ad)
        {
            SehirId = sehirId;
            Ad = ad;
        }

        public int SehirId { get; }
        public string Ad { get; }

        public override string ToString() => Ad;
    }
}