using AkilliSinemaBiletSistemi.Arayuz;
using DevExpress.XtraEditors;

namespace AkilliSinemaBiletSistemi.Ekranlar
{
    public abstract class EkranTabani : UserControl
    {
        protected EkranTabani()
        {
            Dock = DockStyle.Fill;
            Visible = false;
            BackColor = Tema.Zemin;
        }

        // Ekran her gösterildiğinde çalışır, isteyen ekran ezer (override).
        public virtual void EkranAcildi() { }

        protected static void HataGoster(string mesaj, Exception ex)
        {
            XtraMessageBox.Show(mesaj + ": " + ex.Message);
        }
    }
}