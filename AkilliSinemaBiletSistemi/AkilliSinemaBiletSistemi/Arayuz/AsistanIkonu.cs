using System.Drawing.Drawing2D;

namespace AkilliSinemaBiletSistemi.Arayuz
{
    // Kodla çizilen, gülümseyen patlamış mısır kutusu.
    public class AsistanIkonu : Control
    {
        private readonly bool _yuzen;

        // yuzen: ekranın üstünde duran ikon, daire dışında kalan köşeler kesilir.
        public AsistanIkonu(int boyut, bool yuzen)
        {
            _yuzen = yuzen;
            DoubleBuffered = true;
            Size = new Size(boyut, boyut);

            if (yuzen)
                Cursor = Cursors.Hand;
        }

        protected override void OnSizeChanged(EventArgs e)
        {
            base.OnSizeChanged(e);
            if (!_yuzen)
                return;

            using var daire = new GraphicsPath();
            daire.AddEllipse(ClientRectangle);
            Region = new Region(daire);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            // Çizim 100x100'lük bir alana göre yapılır, ikon boyutuna ölçeklenir.
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.ScaleTransform(Width / 100F, Height / 100F);

            using var mavi = new SolidBrush(Tema.Vurgu);
            using var misir = new SolidBrush(Color.FromArgb(254, 240, 190));
            using var misirGolge = new SolidBrush(Color.FromArgb(250, 215, 120));
            using var kirmizi = new SolidBrush(Color.FromArgb(239, 68, 68));
            using var koyu = new SolidBrush(Tema.Koyu);
            using var pembe = new SolidBrush(Color.FromArgb(253, 164, 175));
            using var gulus = new Pen(Tema.Koyu, 3F) { StartCap = LineCap.Round, EndCap = LineCap.Round };

            g.FillEllipse(Brushes.White, 0, 0, 100, 100);
            g.FillEllipse(mavi, 5, 5, 90, 90);

            // Mısır taneleri
            foreach (var (x, y) in new[] { (27, 28), (57, 28), (34, 17), (50, 17), (42, 26) })
            {
                g.FillEllipse(misirGolge, x, y + 2, 18, 18);
                g.FillEllipse(misir, x, y, 18, 17);
            }

            // Kutu ve kenar şeritleri
            g.FillPolygon(Brushes.White, new[] { new Point(26, 42), new Point(74, 42), new Point(68, 82), new Point(32, 82) });
            g.FillPolygon(kirmizi, new[] { new Point(26, 42), new Point(34, 42), new Point(38, 82), new Point(32, 82) });
            g.FillPolygon(kirmizi, new[] { new Point(66, 42), new Point(74, 42), new Point(68, 82), new Point(62, 82) });

            // Yüz
            g.FillEllipse(koyu, 41, 54, 5, 7);
            g.FillEllipse(koyu, 54, 54, 5, 7);
            g.FillEllipse(pembe, 37, 62, 6, 4);
            g.FillEllipse(pembe, 57, 62, 6, 4);
            g.DrawArc(gulus, 45, 59, 10, 9, 15, 150);
        }
    }
}
