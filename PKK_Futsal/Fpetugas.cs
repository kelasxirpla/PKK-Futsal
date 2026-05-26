using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PKK_Futsal
{
    public partial class Fpetugas : Form
    {
        // Menyimpan nama petugas yang login
        public string idpetu;

        public Fpetugas()
        {
            InitializeComponent();
        }

        // ─────────────────────────────────────────────
        //  LOAD — dijalankan saat form pertama dibuka
        // ─────────────────────────────────────────────
        private void Fpetugas_Load(object sender, EventArgs e)
        {
            this.Font = UITheme.FontLabel;
            guna2Panel5.Height = 0;
            // Warna sidebar biru gelap
            guna2Panel1.FillColor      = UITheme.BgSidebar;
            guna2Panel2.FillColor      = UITheme.PrimaryDark;
            flowLayoutPanel1.BackColor = UITheme.BgSidebar;
            guna2Panel5.BackColor      = UITheme.BgSidebar;

            // Gambar logo lapangan futsal di pojok kiri atas
            picLogo.Paint += PicLogo_Paint;
            picLogo.Invalidate();

            // Terapkan style ke semua tombol navigasi
            ApplyNavButton(guna2Button1, "🏠  Beranda");
            ApplyNavButton(guna2Button2, "📋  Data");
            ApplyNavButton(guna2Button5, "👥  Pengguna");
            ApplyNavButton(guna2Button4, "🏟  Lapangan");
            ApplyNavButton(guna2Button6, "💳  Transaksi");

            // Tombol Keluar — warna merah agar berbeda dari nav biasa
            guna2Button3.Text         = "🚪  Keluar";
            guna2Button3.FillColor    = System.Drawing.Color.FromArgb(183, 28, 28);
            guna2Button3.ForeColor    = System.Drawing.Color.White;
            guna2Button3.Font         = UITheme.FontSidebar;
            guna2Button3.BorderRadius = UITheme.BorderRadius;
            guna2Button3.HoverState.FillColor = System.Drawing.Color.FromArgb(211, 47, 47);
            guna2Button3.Cursor       = System.Windows.Forms.Cursors.Hand;

            // Header biru
            guna2Panel3.FillColor = UITheme.BgHeader;

            // Posisi foto profil dan nama di header
            AturProfil();
            guna2Panel3.Resize += (s, ev) => AturProfil();

            // Area konten abu-abu terang
            guna2Panel4.FillColor = UITheme.BgPage;

            // Tampilkan dashboard saat pertama buka
            SetActiveNav(guna2Button1);
            var dash = new FDashboardPetugas() { TopLevel = false, TopMost = true };
            KF.untukfrom(dash, guna2Panel4);

            // Mulai timer otomatis update status booking yang sudah selesai
            StatusUpdater.Mulai();
        }

        // ─────────────────────────────────────────────
        //  NAVIGASI
        // ─────────────────────────────────────────────

        // Tombol Beranda — tampilkan dashboard petugas
        private void guna2Button1_Click(object sender, EventArgs e)
        {
            SetActiveNav(guna2Button1);
            var dash = new FDashboardPetugas() { TopLevel = false, TopMost = true };
            KF.untukfrom(dash, guna2Panel4);
        }

        // Tombol Data — tidak ada aksi khusus untuk petugas
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            SetActiveNav(guna2Button2);
        }

        // Tombol Pengguna
        private void guna2Button5_Click(object sender, EventArgs e)
        {
            SetActiveNav(guna2Button5);
            var pengguna = new FPengguna() { TopLevel = false, TopMost = true };
            KF.untukfrom(pengguna, guna2Panel4);
        }

        // Tombol Lapangan
        private void guna2Button4_Click(object sender, EventArgs e)
        {
            SetActiveNav(guna2Button4);
            var lapangan = new FLapang() { TopLevel = false, TopMost = true };
            KF.untukfrom(lapangan, guna2Panel4);
        }

        // Tombol Transaksi — sama seperti di Fadmin
        private void guna2Button6_Click(object sender, EventArgs e)
        {
            SetActiveNav(guna2Button6);
            var transaksi = new FTransaksi() { TopLevel = false, TopMost = true };
            KF.untukfrom(transaksi, guna2Panel4);
        }

        // ─────────────────────────────────────────────
        //  HELPER — style tombol nav
        // ─────────────────────────────────────────────
        private void ApplyNavButton(Guna.UI2.WinForms.Guna2Button btn, string text)
        {
            btn.Text             = text;
            btn.FillColor        = UITheme.BgSidebar;
            btn.ForeColor        = Color.FromArgb(200, 215, 235);
            btn.Font             = UITheme.FontSidebar;
            btn.BorderRadius     = UITheme.BorderRadius;
            btn.HoverState.FillColor = Color.FromArgb(35, 75, 145);
            btn.Cursor           = Cursors.Hand;
        }

        // Highlight tombol aktif, reset yang lain
        private void SetActiveNav(Guna.UI2.WinForms.Guna2Button active)
        {
            var semua = new[] { guna2Button1, guna2Button2, guna2Button4, guna2Button5, guna2Button6 };
            foreach (var btn in semua)
            {
                btn.FillColor = UITheme.BgSidebar;
                btn.ForeColor = Color.FromArgb(200, 215, 235);
                btn.Font      = UITheme.FontSidebar;
            }
            active.FillColor = UITheme.Primary;
            active.ForeColor = Color.White;
            active.Font      = UITheme.FontLabelBold;
        }

        // ─────────────────────────────────────────────
        //  PROFIL DI HEADER
        // ─────────────────────────────────────────────
        private void AturProfil()
        {
            int h          = guna2Panel3.Height;
            int avatarSize = 52;

            // Foto profil di kanan
            guna2CirclePictureBox1.Size     = new Size(avatarSize, avatarSize);
            guna2CirclePictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            guna2CirclePictureBox1.Location = new Point(
                guna2Panel3.Width - avatarSize - 16,
                (h - avatarSize) / 2);

            // Nama di sebelah kiri foto
            label1.Font      = new Font("Segoe UI", 10f, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.AutoSize  = true;
            label1.Location  = new Point(
                guna2CirclePictureBox1.Left - label1.PreferredWidth - 10,
                (h - label1.PreferredHeight) / 2);
        }

        // ─────────────────────────────────────────────
        //  LOGO GDI+ — lapangan futsal mini
        // ─────────────────────────────────────────────
        private void PicLogo_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = picLogo.Width;
            int h = picLogo.Height;

            // Lingkaran dekoratif latar
            GambarLingkaran(g, w / 2, h / 2, 38, Color.FromArgb(18, 255, 255, 255));
            GambarLingkaran(g, w / 2, h / 2, 30, Color.FromArgb(14, 255, 255, 255));

            // Lapangan hijau
            int fx = 14, fy = 18, fw = w - 28, fh = h - 36;
            using (var brush = new LinearGradientBrush(
                new Rectangle(fx, fy, fw, fh),
                Color.FromArgb(46, 125, 50),
                Color.FromArgb(27, 94, 32),
                LinearGradientMode.Vertical))
                g.FillRectangle(brush, fx, fy, fw, fh);

            using (var pen = new Pen(Color.FromArgb(180, 255, 255, 255), 1.5f))
            {
                g.DrawRectangle(pen, fx, fy, fw, fh);
                g.DrawLine(pen, fx + fw / 2, fy, fx + fw / 2, fy + fh);
                int cr = 9;
                g.DrawEllipse(pen, fx + fw / 2 - cr, fy + fh / 2 - cr, cr * 2, cr * 2);
            }

            // Gawang
            int gw = 4, gh = 14;
            using (var pen = new Pen(Color.FromArgb(220, 255, 255, 255), 2f))
            {
                g.DrawRectangle(pen, fx - gw, fy + (fh - gh) / 2, gw, gh);
                g.DrawRectangle(pen, fx + fw, fy + (fh - gh) / 2, gw, gh);
            }

            // Bola
            using (var brush = new SolidBrush(Color.White))
                g.FillEllipse(brush, fx + fw / 2 - 4, fy + fh / 2 - 4, 8, 8);

            // Teks
            using (var font  = new Font("Segoe UI", 7.5f, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.FromArgb(200, 255, 255, 255)))
                g.DrawString("PKK FUTSAL", font, brush,
                    new RectangleF(0, fy + fh + 4, w, 14),
                    new StringFormat { Alignment = StringAlignment.Center });
        }

        private void GambarLingkaran(Graphics g, int cx, int cy, int r, Color c)
        {
            using (var brush = new SolidBrush(c))
                g.FillEllipse(brush, cx - r, cy - r, r * 2, r * 2);
        }

        private void guna2Button1_Click_1(object sender, EventArgs e)
        {
            SetActiveNav(guna2Button4);
            var DashboardP = new FDashboardPetugas() { TopLevel = false, TopMost = true };
            KF.untukfrom(DashboardP, guna2Panel4);
        }

        private void guna2Button2_Click_1(object sender, EventArgs e)
        {
            timer1.Start();
        }

        Boolean buka = true;

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (buka == true)
            {
                guna2Panel5.Height += 10;
                if (guna2Panel5.Height <= 90)
                {
                    guna2Panel5.Height = 90;
                    buka = false;
                    timer1.Stop();
                }
            }
            else
            {
                guna2Panel5.Height -= 10;
                if (guna2Panel5.Height <= 0)
                {
                    guna2Panel5.Height = 0;
                    buka = true;
                    timer1.Stop();
                }
            }
        }

        private void Fpetugas_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            ModalKeluar mk = new ModalKeluar("Apakah Mau Keluar?");
            DialogResult setuju = DB.dr(this, mk);
            if (setuju == DialogResult.Yes)
            {
                SetActiveNav(guna2Button3);
                DB.login.Visible = true;
                this.Hide();
            }
        }
    }
}
