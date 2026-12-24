using DevExpress.XtraEditors;
using DevExpress.XtraGrid.Views.Grid;

namespace AkilliSinemaBiletSistemi.Arayuz
{
    public static class Tema
    {
        // Renk paleti
        public static readonly Color Koyu = Color.FromArgb(30, 41, 59);
        public static readonly Color Zemin = Color.FromArgb(241, 245, 249);
        public static readonly Color BosKoltuk = Color.FromArgb(134, 239, 172);
        public static readonly Color SeciliKoltuk = Color.FromArgb(59, 130, 246);
        public static readonly Color DoluKoltuk = Color.FromArgb(156, 163, 175);
        public static readonly Color Vurgu = Color.FromArgb(37, 99, 235);

        public static void BaslikStiliUygula(GridView gv)
        {
            gv.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gv.Appearance.HeaderPanel.Options.UseFont = true;
            gv.Appearance.HeaderPanel.ForeColor = Koyu;
            gv.Appearance.HeaderPanel.Options.UseForeColor = true;
        }
        public static TextEdit GirisOlustur(Point konum, int genislik)
        {
            return new TextEdit { Location = konum, Size = new Size(genislik, 26) };
        }
        public static SimpleButton BirincilButon(string metin, Point konum, Size boyut)
        {
            var btn = new SimpleButton { Text = metin, Location = konum, Size = boyut };
            btn.Appearance.BackColor = Vurgu;
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            btn.Appearance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn.Appearance.Options.UseFont = true;
            return btn;
        }

        public static SimpleButton IkincilButon(string metin, Point konum, Size boyut)
        {
            var btn = new SimpleButton { Text = metin, Location = konum, Size = boyut };
            btn.Appearance.BackColor = Color.White;
            btn.Appearance.ForeColor = Koyu;
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            return btn;
        }
    }
}