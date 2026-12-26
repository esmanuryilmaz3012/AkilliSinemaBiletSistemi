using System.Drawing.Drawing2D;

namespace AkilliSinemaBiletSistemi.Arayuz
{
    // Sohbetteki yuvarlak köşeli mesaj kutusu. Yüksekliği metne göre ayarlanır.
    public class SohbetBalonu : Control
    {
        private const int Bosluk = 10;
        private const int Kose = 18;
        private const TextFormatFlags Bicim =
            TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix;

        private readonly bool _kullanicidan;

        public SohbetBalonu(string metin, bool kullanicidan, int enFazlaGenislik)
        {
            _kullanicidan = kullanicidan;
            DoubleBuffered = true;
            Font = new Font("Segoe UI", 9.5F);
            Text = metin;

            var alan = TextRenderer.MeasureText(metin, Font, new Size(enFazlaGenislik - 2 * Bosluk, 0), Bicim);
            Size = new Size(alan.Width + 2 * Bosluk, alan.Height + 2 * Bosluk);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            using var sekil = new GraphicsPath();
            sekil.AddArc(0, 0, Kose, Kose, 180, 90);
            sekil.AddArc(Width - Kose - 1, 0, Kose, Kose, 270, 90);
            sekil.AddArc(Width - Kose - 1, Height - Kose - 1, Kose, Kose, 0, 90);
            sekil.AddArc(0, Height - Kose - 1, Kose, Kose, 90, 90);
            sekil.CloseFigure();

            using var zemin = new SolidBrush(_kullanicidan ? Tema.Vurgu : Color.White);
            e.Graphics.FillPath(zemin, sekil);

            var metinAlani = Rectangle.Inflate(ClientRectangle, -Bosluk, -Bosluk);
            TextRenderer.DrawText(e.Graphics, Text, Font, metinAlani, _kullanicidan ? Color.White : Tema.Koyu, Bicim);
        }
    }
}
