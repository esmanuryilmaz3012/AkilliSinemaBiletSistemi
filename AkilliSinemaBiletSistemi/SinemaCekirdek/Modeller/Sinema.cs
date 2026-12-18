namespace SinemaCekirdek.Modeller
{
    public class Sinema
    {
        public Sinema(int sinemaId, string ad)
        {
            SinemaId = sinemaId;
            Ad = ad;
        }

        public int SinemaId { get; }
        public string Ad { get; }

        public override string ToString() => Ad;
    }
}