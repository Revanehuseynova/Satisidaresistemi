namespace SatisIdareetme
{
    public partial class Form1 : Form
    {
        Baza baza = Baza.Yukle();
        List<Satis> sebet = new List<Satis>();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Dizayn();
            ControlBox = false;
            numericSay.Minimum = 1;
            numericSay.Maximum = 1000;
            Sutunlar(gridSebet, "Məhsul", "Müştəri", "Say", "Məbləğ");
            Sutunlar(gridSon, "Tarix", "Müştəri", "Məhsul", "Say", "Məbləğ");
            Sutunlar(gridMehsul, "Məhsul", "Qiymət", "Stok");
            Yenile();
            SehifeAc(panelAna, btnAna);
        }

        // Cədvəlin sütun adlarını yazır
        void Sutunlar(DataGridView grid, params string[] adlar)
        {
            grid.Columns.Clear();
            foreach (string ad in adlar)
            {
                grid.Columns.Add(ad, ad);
                grid.Columns[ad].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        // Yalnız seçilən səhifəni göstərir
        void SehifeAc(Panel sehife, Button duyme)
        {
            // seçilmiş menyu düyməsi açıq rəngdə olur
            btnAna.BackColor = panelMenu.BackColor;
            btnSatis.BackColor = panelMenu.BackColor;
            btnMehsul.BackColor = panelMenu.BackColor;
            btnMusteri.BackColor = panelMenu.BackColor;
            btnHesabat.BackColor = panelMenu.BackColor;
            duyme.BackColor = Color.FromArgb(123, 79, 214);

            panelAna.Visible = false;
            panelMehsul.Visible = false;
            panelCedvel.Visible = false;
            sehife.Visible = true;
        }

        // Ekrandakı bütün məlumatları təzələyir
        void Yenile()
        {
            decimal gelir = 0;
            List<string> musteriler = new List<string>();
            gridSon.Rows.Clear();
            foreach (Satis s in baza.Satislar)
            {
                gelir += s.Mebleg;
                if (!musteriler.Contains(s.Musteri))
                {
                    musteriler.Add(s.Musteri);
                }
                // Insert(0, ...) - yeni satış yuxarıda görünür
                gridSon.Rows.Insert(0, s.Tarix.ToString("dd.MM.yyyy HH:mm"), s.Musteri, s.Mehsul, s.Say, s.Mebleg);
            }

            labelSatis.Text = "Ümumi satışlar\n" + baza.Satislar.Count;
            labelGelir.Text = "Ümumi gəlir\n" + gelir + " AZN";
            labelSay.Text = "Məhsul sayı\n" + baza.Mehsullar.Count;
            labelMusteri.Text = "Müştəri sayı\n" + musteriler.Count;

            gridMehsul.Rows.Clear();
            comboMehsul.Items.Clear();
            textQiymet.Clear();
            foreach (Mehsul m in baza.Mehsullar)
            {
                gridMehsul.Rows.Add(m.Ad, m.Qiymet, m.Say);
                comboMehsul.Items.Add(m.Ad);
            }
            SebetiGoster();
            panelQrafik.Invalidate(); // qrafiki yenidən çəkir
        }

        void SebetiGoster()
        {
            decimal cemi = 0;
            gridSebet.Rows.Clear();
            foreach (Satis s in sebet)
            {
                gridSebet.Rows.Add(s.Mehsul, s.Musteri, s.Say, s.Mebleg);
                cemi += s.Mebleg;
            }
            labelCemi.Text = "Cəmi: " + cemi + " AZN";
        }

        private void comboMehsul_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboMehsul.SelectedIndex >= 0)
            {
                textQiymet.Text = baza.Mehsullar[comboMehsul.SelectedIndex].Qiymet.ToString();
            }
        }

        private void btnElave_Click(object sender, EventArgs e)
        {
            if (textMusteri.Text == "" || comboMehsul.SelectedIndex < 0)
            {
                MessageBox.Show("Müştəri adını yazın və məhsul seçin.");
                return;
            }

            Mehsul m = baza.Mehsullar[comboMehsul.SelectedIndex];
            int say = (int)numericSay.Value;
            int qalan = m.Say;
            foreach (Satis s in sebet)
            {
                if (s.Mehsul == m.Ad)
                {
                    qalan -= s.Say;
                }
            }
            if (say > qalan)
            {
                MessageBox.Show("Stokda yalnız " + qalan + " ədəd var.");
                return;
            }

            Satis yeni = new Satis();
            yeni.Musteri = textMusteri.Text;
            yeni.Mehsul = m.Ad;
            yeni.Say = say;
            yeni.Mebleg = say * m.Qiymet;
            sebet.Add(yeni);
            SebetiGoster();
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (gridSebet.CurrentRow != null)
            {
                sebet.RemoveAt(gridSebet.CurrentRow.Index);
                SebetiGoster();
            }
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            sebet.Clear();
            textMusteri.Clear();
            SebetiGoster();
        }

        private void btnTamamla_Click(object sender, EventArgs e)
        {
            if (sebet.Count == 0)
            {
                MessageBox.Show("Əvvəlcə məhsul əlavə edin.");
                return;
            }
            foreach (Satis s in sebet)
            {
                s.Tarix = DateTime.Now;
                foreach (Mehsul m in baza.Mehsullar)
                {
                    if (m.Ad == s.Mehsul)
                    {
                        m.Say -= s.Say;
                    }
                }
                baza.Satislar.Add(s);
            }
            sebet.Clear();
            textMusteri.Clear();
            baza.Saxla();
            Yenile();
            MessageBox.Show("Satış tamamlandı!");
        }

        private void btnYeniMehsul_Click(object sender, EventArgs e)
        {
            if (textAd.Text == "" || numericQiymet.Value <= 0)
            {
                MessageBox.Show("Ad və qiyməti daxil edin.");
                return;
            }
            Mehsul m = new Mehsul();
            m.Ad = textAd.Text;
            m.Qiymet = numericQiymet.Value;
            m.Say = (int)numericStok.Value;
            baza.Mehsullar.Add(m);
            textAd.Clear();
            baza.Saxla();
            Yenile();
        }

        private void btnMehsulSil_Click(object sender, EventArgs e)
        {
            if (gridMehsul.CurrentRow != null)
            {
                baza.Mehsullar.RemoveAt(gridMehsul.CurrentRow.Index);
                baza.Saxla();
                Yenile();
            }
        }

        private void btnAna_Click(object sender, EventArgs e)
        {
            SehifeAc(panelAna, btnAna);
        }

        private void btnMehsul_Click(object sender, EventArgs e)
        {
            SehifeAc(panelMehsul, btnMehsul);
        }

        private void btnSatis_Click(object sender, EventArgs e)
        {
            Sutunlar(gridCedvel, "Tarix", "Müştəri", "Məhsul", "Say", "Məbləğ");
            foreach (Satis s in baza.Satislar)
            {
                gridCedvel.Rows.Add(s.Tarix, s.Musteri, s.Mehsul, s.Say, s.Mebleg);
            }
            SehifeAc(panelCedvel, btnSatis);
        }

        private void btnMusteri_Click(object sender, EventArgs e)
        {
            Sutunlar(gridCedvel, "Müştəri", "Məbləğ");
            foreach (Satis s in baza.Satislar)
            {
                Topla(s.Musteri, s.Mebleg);
            }
            SehifeAc(panelCedvel, btnMusteri);
        }

        private void btnHesabat_Click(object sender, EventArgs e)
        {
            Sutunlar(gridCedvel, "Məhsul", "Gəlir");
            foreach (Satis s in baza.Satislar)
            {
                Topla(s.Mehsul, s.Mebleg);
            }
            SehifeAc(panelCedvel, btnHesabat);
        }

        // Ad cədvəldə varsa məbləği üstünə gəlir, yoxdursa yeni sətir açır
        void Topla(string ad, decimal mebleg)
        {
            foreach (DataGridViewRow setir in gridCedvel.Rows)
            {
                if ((string)setir.Cells[0].Value == ad)
                {
                    setir.Cells[1].Value = (decimal)setir.Cells[1].Value + mebleg;
                    return;
                }
            }
            gridCedvel.Rows.Add(ad, mebleg);
        }

        private void btnCixis_Click(object sender, EventArgs e)
        {
            Close();
        }

        // Kartın sol tərəfinə rəngli dairə çəkir
        private void kart_Paint(object sender, PaintEventArgs e)
        {
            Label kart = (Label)sender;
            Brush firca = new SolidBrush(Color.FromArgb(45, 255, 255, 255));
            e.Graphics.FillEllipse(firca, kart.Width - 60, -20, 90, 90);
            firca.Dispose();
        }

        // Menyunun aşağısındakı bəzək dairəsi
        private void panelMenu_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.FillEllipse(Brushes.MediumPurple, -100, 520, 180, 180);
        }

        // Son 7 günün satış qrafiki
        private void panelQrafik_Paint(object sender, PaintEventArgs e)
        {
            decimal[] gelir = new decimal[7];
            decimal max = 1;
            for (int i = 0; i < 7; i++)
            {
                DateTime gun = DateTime.Today.AddDays(i - 6);
                foreach (Satis s in baza.Satislar)
                {
                    if (s.Tarix.Date == gun)
                    {
                        gelir[i] += s.Mebleg;
                    }
                }
                if (gelir[i] > max)
                {
                    max = gelir[i];
                }
            }

            e.Graphics.DrawString("Həftəlik satışlar", labelCemi.Font, Brushes.White, 10, 10);
            for (int i = 0; i < 7; i++)
            {
                int hundurluk = (int)(gelir[i] / max * 200);
                e.Graphics.FillRectangle(Brushes.MediumPurple, 10 + i * 37, 260 - hundurluk, 26, hundurluk + 2);
                e.Graphics.DrawString(DateTime.Today.AddDays(i - 6).ToString("dd"), Font, Brushes.Silver, 12 + i * 37, 265);
            }
        }
    }
}
