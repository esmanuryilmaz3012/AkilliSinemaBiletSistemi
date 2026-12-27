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

        public static void TabloStiliUygula(GridView gv)
        {
            gv.Appearance.HeaderPanel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gv.Appearance.HeaderPanel.Options.UseFont = true;
            gv.Appearance.HeaderPanel.ForeColor = Koyu;
            gv.Appearance.HeaderPanel.Options.UseForeColor = true;
            gv.OptionsView.ShowIndicator = false;
            gv.OptionsView.ShowVerticalLines = DevExpress.Utils.DefaultBoolean.False;
            gv.OptionsSelection.EnableAppearanceFocusedCell = false;
            gv.FocusRectStyle = DevExpress.XtraGrid.Views.Grid.DrawFocusRectStyle.None;
            gv.Appearance.Row.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Near;
            gv.RowHeight = 32;
            gv.ColumnPanelRowHeight = 36;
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

        // Üstteki koyu şeritte duran menü butonu.
        public static SimpleButton MenuButonu(string metin, Point konum, Size boyut)
        {
            var btn = IkincilButon(metin, konum, boyut);
            btn.Appearance.BackColor = Color.FromArgb(51, 65, 85);
            btn.Appearance.ForeColor = Color.White;
            btn.Appearance.BorderColor = Color.FromArgb(71, 85, 105);
            btn.Appearance.Options.UseBorderColor = true;
            btn.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            return btn;
        }

        // Kutuyu, pencere boyutu değişse de bulunduğu alanın ortasında tutar.
        public static void OrtadaTut(Control alan, Control kutu)
        {
            void Ortala(object s, EventArgs e) =>
                kutu.Location = new Point(Math.Max(0, (alan.Width - kutu.Width) / 2),
                                          Math.Max(0, (alan.Height - kutu.Height) / 3));

            alan.Resize += Ortala;
            kutu.SizeChanged += Ortala;
            Ortala(null, EventArgs.Empty);
        }

        public static SimpleButton IkincilButon(string metin, Point konum, Size boyut)
        {
            var btn = new SimpleButton { Text = metin, Location = konum, Size = boyut };
            btn.Appearance.BackColor = Color.FromArgb(226, 232, 240);
            btn.Appearance.ForeColor = Koyu;
            btn.Appearance.Options.UseBackColor = true;
            btn.Appearance.Options.UseForeColor = true;
            return btn;
        }
    }
}