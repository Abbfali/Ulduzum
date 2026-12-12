using System;
using System.Drawing;
using System.Windows.Forms;

namespace UlduzToplama
{
    public partial class Form1 : Form
    {
        // Oyun dəyişənləri
        int xal = 0;
        int qalanVaxt = 30;

        // Təsadüfi ədəd üçün obyekt
        Random rastgele = new Random();

        public Form1()
        {
            InitializeComponent();
        }

        // Ulduzu təsadüfi yerə qoyur
        private void UlduzuYeriniDeyis()
        {
            int maxX = pnlOyunSahəsi.ClientSize.Width - btnUlduz.Width;
            int maxY = pnlOyunSahəsi.ClientSize.Height - btnUlduz.Height;

            // Panel çox kiçik olsa, mənfi olmasın
            if (maxX < 1)
            {
                maxX = 1;
            }
            if (maxY < 1)
            {
                maxY = 1;
            }

            int x = rastgele.Next(0, maxX);
            int y = rastgele.Next(0, maxY);
            btnUlduz.Location = new Point(x, y);
        }

        // "Başla" düyməsi - oyunu başladır
        private void btnBasla_Click(object sender, EventArgs e)
        {
            xal = 0;
            qalanVaxt = 30;
            lblXal.Text = "Xal: 0";
            lblVaxt.Text = "Vaxt: 30";

            btnBasla.Enabled = false;
            btnUlduz.Visible = true;
            UlduzuYeriniDeyis();

            timerVaxt.Start();
            timerUlduz.Start();
        }

        // Ulduz hər 0.8 saniyədə yerini dəyişir
        private void timerUlduz_Tick(object sender, EventArgs e)
        {
            UlduzuYeriniDeyis();
        }

        // Ulduza klik - xal artır və ulduz yeni yerə keçir
        private void btnUlduz_Click(object sender, EventArgs e)
        {
            xal++;
            lblXal.Text = "Xal: " + xal;

            UlduzuYeriniDeyis();
            timerUlduz.Stop();
            timerUlduz.Start();
        }

        // Hər saniyə vaxtı azaldır
        private void timerVaxt_Tick(object sender, EventArgs e)
        {
            qalanVaxt--;
            lblVaxt.Text = "Vaxt: " + qalanVaxt;

            // Vaxt bitdikdə oyun dayanır
            if (qalanVaxt <= 0)
            {
                timerVaxt.Stop();
                timerUlduz.Stop();
                btnUlduz.Visible = false;

                MessageBox.Show("Oyun bitdi! Topladığınız xal: " + xal,
                    "Oyun bitdi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnBasla.Enabled = true;
            }
        }
    }
}
