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
            SuspendLayout();

            // lblBaslik
            lblBaslik.AutoSize = false;
            lblBaslik.Text = "Personel Bildirimi Hazırlama";
            lblBaslik.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblBaslik.TextAlign = ContentAlignment.MiddleCenter;
            lblBaslik.Location = new Point(20, 15);
            lblBaslik.Size = new Size(480, 35);

            // btnOncekiAy
            btnOncekiAy.Text = "Önceki Ay";
            btnOncekiAy.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnOncekiAy.Location = new Point(30, 70);
            btnOncekiAy.Size = new Size(150, 42);
            btnOncekiAy.Click += btnOncekiAy_Click;

            // lblOncekiAy
            lblOncekiAy.Text = "Dosya seçilmedi";
            lblOncekiAy.ForeColor = Color.DimGray;
            lblOncekiAy.Location = new Point(195, 81);
            lblOncekiAy.Size = new Size(300, 23);
            lblOncekiAy.AutoEllipsis = true;

            // btnSimdikiAy
            btnSimdikiAy.Text = "Şimdiki Ay";
            btnSimdikiAy.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            btnSimdikiAy.Location = new Point(30, 128);
            btnSimdikiAy.Size = new Size(150, 42);
            btnSimdikiAy.Click += btnSimdikiAy_Click;

            // lblSimdikiAy
            lblSimdikiAy.Text = "Dosya seçilmedi";
            lblSimdikiAy.ForeColor = Color.DimGray;
            lblSimdikiAy.Location = new Point(195, 139);
            lblSimdikiAy.Size = new Size(300, 23);
            lblSimdikiAy.AutoEllipsis = true;

            // btnRaporHazirla
            btnRaporHazirla.Text = "Personel Bildirimi Hazırla";
            btnRaporHazirla.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnRaporHazirla.BackColor = Color.FromArgb(0, 120, 215);
            btnRaporHazirla.ForeColor = Color.White;
            btnRaporHazirla.FlatStyle = FlatStyle.Flat;
            btnRaporHazirla.Location = new Point(30, 195);
            btnRaporHazirla.Size = new Size(460, 48);
            btnRaporHazirla.Click += btnRaporHazirla_Click;

            // Form1
            ClientSize = new Size(520, 270);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Personel Bildirimi Hazırlama";
            Controls.Add(lblBaslik);
            Controls.Add(btnOncekiAy);
            Controls.Add(lblOncekiAy);
            Controls.Add(btnSimdikiAy);
            Controls.Add(lblSimdikiAy);
            Controls.Add(btnRaporHazirla);

            ResumeLayout(false);
        }
    }
}
