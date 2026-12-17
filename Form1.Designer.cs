namespace PersonelBildirimiHazirlama
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Button btnOncekiAy;
        private Button btnSimdikiAy;
        private Button btnRaporHazirla;
        private Label lblOncekiAy;
        private Label lblSimdikiAy;
        private Label lblBaslik;

        private Label lblDuzenleyen;
        private TextBox txtDuzenleyen;
        private Label lblGerceklestirme;
        private TextBox txtGerceklestirme;
        private Label lblHarcamaYetkilisi;
        private TextBox txtHarcamaYetkilisi;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblBaslik = new Label();
            btnOncekiAy = new Button();
            btnSimdikiAy = new Button();
            btnRaporHazirla = new Button();
            lblOncekiAy = new Label();
            lblSimdikiAy = new Label();

            lblDuzenleyen = new Label();
            txtDuzenleyen = new TextBox();
            lblGerceklestirme = new Label();
            txtGerceklestirme = new TextBox();
            lblHarcamaYetkilisi = new Label();
            txtHarcamaYetkilisi = new TextBox();

            SuspendLayout();

            // lblBaslik
            lblBaslik.AutoSize = false;
            lblBaslik.Text = "Personel Bildirimi Hazırlama";
            lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
            lblBaslik.Location = new Point(20, 12);
            lblBaslik.Size = new Size(500, 35);

            // btnOncekiAy
            btnOncekiAy.Text = "Önceki Ay";
            btnOncekiAy.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnOncekiAy.Location = new Point(30, 60);
            btnOncekiAy.Size = new Size(150, 38);
            btnOncekiAy.Click += btnOncekiAy_Click;

            // lblOncekiAy
            lblOncekiAy.Text = "Dosya seçilmedi";
            lblOncekiAy.ForeColor = Color.DimGray;
            lblOncekiAy.Location = new Point(195, 69);
            lblOncekiAy.Size = new Size(320, 23);
            lblOncekiAy.AutoEllipsis = true;

            // btnSimdikiAy
            btnSimdikiAy.Text = "Şimdiki Ay";
            btnSimdikiAy.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnSimdikiAy.Location = new Point(30, 108);
            btnSimdikiAy.Size = new Size(150, 38);
            btnSimdikiAy.Click += btnSimdikiAy_Click;

            // lblSimdikiAy
            lblSimdikiAy.Text = "Dosya seçilmedi";
            lblSimdikiAy.ForeColor = Color.DimGray;
            lblSimdikiAy.Location = new Point(195, 117);
            lblSimdikiAy.Size = new Size(320, 23);
            lblSimdikiAy.AutoEllipsis = true;

            // --- İmza / Görevli Alanları (Formun Alt Kısmı) ---
            int imzaLabelY = 162;
            int imzaTextY = 184;
            int sutunGenislik = 148;
            int bosluk = 8;

            // Düzenleyen
            lblDuzenleyen.Text = "Düzenleyen";
            lblDuzenleyen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDuzenleyen.Location = new Point(30, imzaLabelY);
            lblDuzenleyen.Size = new Size(sutunGenislik, 20);

            txtDuzenleyen.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtDuzenleyen.PlaceholderText = "Adı Soyadı";
            txtDuzenleyen.Location = new Point(30, imzaTextY);
            txtDuzenleyen.Size = new Size(sutunGenislik, 25);

            // Gerçekleştirme Görevlisi
            int x2 = 30 + sutunGenislik + bosluk;
            lblGerceklestirme.Text = "Gerçekleştirme Görevlisi";
            lblGerceklestirme.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblGerceklestirme.Location = new Point(x2, imzaLabelY);
            lblGerceklestirme.Size = new Size(sutunGenislik, 20);

            txtGerceklestirme.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtGerceklestirme.PlaceholderText = "Adı Soyadı";
            txtGerceklestirme.Location = new Point(x2, imzaTextY);
            txtGerceklestirme.Size = new Size(sutunGenislik, 25);

            // Harcama Yetkilisi
            int x3 = x2 + sutunGenislik + bosluk;
            lblHarcamaYetkilisi.Text = "Harcama Yetkilisi";
            lblHarcamaYetkilisi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHarcamaYetkilisi.Location = new Point(x3, imzaLabelY);
            lblHarcamaYetkilisi.Size = new Size(sutunGenislik, 20);

            txtHarcamaYetkilisi.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            txtHarcamaYetkilisi.PlaceholderText = "Adı Soyadı";
            txtHarcamaYetkilisi.Location = new Point(x3, imzaTextY);
            txtHarcamaYetkilisi.Size = new Size(sutunGenislik, 25);

            // btnRaporHazirla
            btnRaporHazirla.Text = "Personel Bildirimi Hazırla";
            btnRaporHazirla.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRaporHazirla.BackColor = Color.FromArgb(0, 120, 215);
            btnRaporHazirla.ForeColor = Color.White;
            btnRaporHazirla.FlatStyle = FlatStyle.Flat;
            btnRaporHazirla.Location = new Point(30, 228);
            btnRaporHazirla.Size = new Size(460, 46);
            btnRaporHazirla.Click += btnRaporHazirla_Click;

            // Form1
            ClientSize = new Size(520, 292);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personel Bildirimi Hazırlama";

            Controls.Add(lblBaslik);
            Controls.Add(btnOncekiAy);
            Controls.Add(lblOncekiAy);
            Controls.Add(btnSimdikiAy);
            Controls.Add(lblSimdikiAy);
            Controls.Add(lblDuzenleyen);
            Controls.Add(txtDuzenleyen);
            Controls.Add(lblGerceklestirme);
            Controls.Add(txtGerceklestirme);
            Controls.Add(lblHarcamaYetkilisi);
            Controls.Add(txtHarcamaYetkilisi);
            Controls.Add(btnRaporHazirla);

            ResumeLayout(false);
        }
    }
}
