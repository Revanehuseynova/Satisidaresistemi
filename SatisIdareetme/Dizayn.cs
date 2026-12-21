using System.Drawing.Drawing2D;

namespace SatisIdareetme
{
    public partial class Form1
    {
        Color fon = Color.FromArgb(21, 18, 30);
        Color panelReng = Color.FromArgb(35, 30, 50);
        Color sahe = Color.FromArgb(52, 45, 74);
        Color benovseyi = Color.FromArgb(139, 92, 246);

        // Proqramın bütün görünüşü burada qurulur
        void Dizayn()
        {
            BackColor = fon;
            ClientSize = new Size(1060, 750);
            labelBaslig.Visible = false;
            panelXett.Visible = false;

            Boya(this);

            // Menyu yuxarıya keçir
            panelMenu.Dock = DockStyle.Top;
            panelMenu.Height = 66;
            panelMenu.BackColor = panelReng;
            panelAna.Location = new Point(0, 70);
            panelMehsul.Location = new Point(0, 70);
            panelCedvel.Location = new Point(0, 70);

            Label logo = new Label();
            logo.Text = "◆ SATIŞ";
            logo.Font = new Font("Segoe UI", 16, FontStyle.Bold);
            logo.ForeColor = benovseyi;
            logo.AutoSize = true;
            logo.Location = new Point(20, 16);
            panelMenu.Controls.Add(logo);

            Button[] menyu = { btnAna, btnSatis, btnMehsul, btnMusteri, btnHesabat, btnCixis };
            for (int i = 0; i < menyu.Length; i++)
            {
                menyu[i].Location = new Point(155 + i * 132, 14);
                menyu[i].Size = new Size(124, 38);
                menyu[i].BackColor = panelReng;
                menyu[i].TextAlign = ContentAlignment.MiddleCenter;
                Yumrula(menyu[i], 18);
            }
            btnCixis.Location = new Point(930, 14);
            btnCixis.Width = 105;
            btnCixis.BackColor = sahe;
            Yumrula(btnCixis, 18);

            // Rəngli kartlar
            labelSatis.BackColor = benovseyi;
            labelGelir.BackColor = Color.FromArgb(16, 150, 120);
            labelSay.BackColor = Color.FromArgb(37, 120, 220);
            labelMusteri.BackColor = Color.FromArgb(214, 60, 140);
            Label[] kartlar = { labelSatis, labelGelir, labelSay, labelMusteri };
            foreach (Label kart in kartlar)
            {
                Yumrula(kart, 22);
            }

            btnSil.BackColor = sahe;
            btnTemizle.BackColor = sahe;
            panelQrafik.BackColor = panelReng;
            Yumrula(panelQrafik, 22);
        }

        // Hər elementi növünə görə rəngləyir
        void Boya(Control ana)
        {
            foreach (Control c in ana.Controls)
            {
                if (c is Panel)
                {
                    c.BackColor = fon;
                    Boya(c);
                }
                else if (c is Label)
                {
                    c.ForeColor = Color.White;
                }
                else if (c is Button)
                {
                    c.BackColor = benovseyi;
                    Yumrula(c, 14);
                }
                else if (c is TextBox || c is ComboBox || c is NumericUpDown)
                {
                    c.BackColor = sahe;
                    c.ForeColor = Color.White;
                }
                else if (c is DataGridView)
                {
                    DataGridView grid = (DataGridView)c;
                    grid.BackgroundColor = panelReng;
                    grid.GridColor = sahe;
                    grid.DefaultCellStyle.BackColor = panelReng;
                    grid.DefaultCellStyle.ForeColor = Color.White;
                    grid.DefaultCellStyle.SelectionBackColor = benovseyi;
                    grid.ColumnHeadersDefaultCellStyle.BackColor = sahe;
                    grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    grid.RowTemplate.Height = 30;
                }
            }
        }

        // Elementin künclərini yumru edir
        void Yumrula(Control c, int r)
        {
            GraphicsPath yol = new GraphicsPath();
            yol.AddArc(0, 0, r, r, 180, 90);
            yol.AddArc(c.Width - r, 0, r, r, 270, 90);
            yol.AddArc(c.Width - r, c.Height - r, r, r, 0, 90);
            yol.AddArc(0, c.Height - r, r, r, 90, 90);
            yol.CloseFigure();
            c.Region = new Region(yol);
        }
    }
}
