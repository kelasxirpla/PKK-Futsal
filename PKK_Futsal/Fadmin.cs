using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PKK_Futsal
{
    public partial class Fadmin : Form
    {
        public string idpetu;

        public Fadmin()
        {
            InitializeComponent();
        }

        private void Fadmin_Load(object sender, EventArgs e)
        {
            this.Font = UITheme.FontLabel;
            guna2Panel5.Height = 0;
            // ── Sidebar (guna2Panel1) ─────────────────────────
            guna2Panel1.FillColor = UITheme.BgSidebar;

            // Logo area — gambar ilustrasi lapangan futsal (sama dengan FLogin)
            guna2Panel2.FillColor = UITheme.PrimaryDark;
            picLogo.Paint        += PicLogo_Paint;
            picLogo.Invalidate();

            // Nav buttons — terapkan style konsisten
            ApplyNavButton(guna2Button1, "🏠  Beranda");
            ApplyNavButton(guna2Button2, "📋  Data");
            ApplyNavButton(guna2Button3, "👤  Petugas");
            ApplyNavButton(guna2Button4, "🏟  Lapangan");
            ApplyNavButton(guna2Button5, "👥  Pengguna");

            // Tombol Keluar — warna merah agar berbeda dari nav biasa
            guna2Button7.Text         = "🚪  Keluar";
            guna2Button7.FillColor    = System.Drawing.Color.FromArgb(183, 28, 28);
            guna2Button7.ForeColor    = System.Drawing.Color.White;
            guna2Button7.Font         = UITheme.FontSidebar;
            guna2Button7.BorderRadius = UITheme.BorderRadius;
            guna2Button7.HoverState.FillColor = System.Drawing.Color.FromArgb(211, 47, 47);
            guna2Button7.Cursor       = System.Windows.Forms.Cursors.Hand;

            // FlowLayout sidebar
            flowLayoutPanel1.BackColor = UITheme.BgSidebar;
            guna2Panel5.FillColor      = UITheme.BgSidebar;

            // ── Header (guna2Panel3) ──────────────────────────
            guna2Panel3.FillColor = UITheme.BgHeader;

            // ── Profil pojok kanan header ─────────────────────
            // Foto profil — bulat, ukuran proporsional, rata tengah vertikal
            int headerH = guna2Panel3.Height;           // 90px
            int avatarSize = 52;
            int avatarTop  = (headerH - avatarSize) / 2; // vertikal center

            guna2CirclePictureBox1.Size     = new Size(avatarSize, avatarSize);
            guna2CirclePictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            guna2CirclePictureBox1.Anchor   = AnchorStyles.Right | AnchorStyles.Top;
            // Posisi dari kanan: 16px margin kanan
            guna2CirclePictureBox1.Location = new Point(
                guna2Panel3.Width - avatarSize - 16,
                avatarTop);

            // Label nama — di sebelah kiri foto, vertikal center
            label1.Font      = new Font("Segoe UI", 10f, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.AutoSize  = true;
            label1.Anchor    = AnchorStyles.Right | AnchorStyles.Top;
            label1.Location  = new Point(
                guna2CirclePictureBox1.Left - label1.PreferredWidth - 10,
                (headerH - label1.PreferredHeight) / 2);

            // Pastikan posisi label diupdate setelah AutoSize
            label1.TextChanged += (s, ev) => RepositionProfile();
            guna2Panel3.Resize  += (s, ev) => RepositionProfile();

            // ── Area konten — tampilkan dashboard saat pertama buka ──
            guna2Panel4.FillColor = UITheme.BgPage;
            SetActiveNav(guna2Button1);
            FDashboard dashboard = new FDashboard() { TopLevel = false, TopMost = true };
            KF.untukfrom(dashboard, guna2Panel4);

            // Mulai timer otomatis update status booking yang sudah selesai
            StatusUpdater.Mulai();
        }

        /// <summary>Reposisi foto dan nama profil saat panel di-resize.</summary>
        private void RepositionProfile()
        {
            int headerH    = guna2Panel3.Height;
            int avatarSize = guna2CirclePictureBox1.Width;

            guna2CirclePictureBox1.Location = new Point(
                guna2Panel3.Width - avatarSize - 16,
                (headerH - avatarSize) / 2);

            label1.Location = new Point(
                guna2CirclePictureBox1.Left - label1.PreferredWidth - 10,
                (headerH - label1.PreferredHeight) / 2);
        }

        /// <summary>Terapkan style tombol navigasi sidebar secara konsisten.</summary>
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

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            SetActiveNav(guna2Button3);
            FDatapetugas petugas = new FDatapetugas() { TopLevel = false, TopMost = true };
            KF.untukfrom(petugas, guna2Panel4);
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
            SetActiveNav(guna2Button5);
            FPengguna pengguna = new FPengguna() { TopLevel = false, TopMost = true };
            KF.untukfrom(pengguna, guna2Panel4);
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            SetActiveNav(guna2Button4);
            FLapang Lapangan = new FLapang() { TopLevel = false, TopMost = true };
            KF.untukfrom(Lapangan, guna2Panel4);
        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
           
            // Admin hanya bisa MELIHAT transaksi + klik baris untuk detail struk
            FTransaksiAdmin transaksi = new FTransaksiAdmin() { TopLevel = false, TopMost = true };
            KF.untukfrom(transaksi, guna2Panel4);
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            SetActiveNav(guna2Button1);
            FDashboard dashboard = new FDashboard() { TopLevel = false, TopMost = true };
            KF.untukfrom(dashboard, guna2Panel4);
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            timer1.Start();
            SetActiveNav(guna2Button2);
        }

        /// <summary>Highlight tombol nav aktif, reset yang lain.</summary>
        private void SetActiveNav(Guna.UI2.WinForms.Guna2Button active)
        {
            var navButtons = new[] { guna2Button1, guna2Button2, guna2Button3,
                                     guna2Button4, guna2Button5, guna2Button7};
            foreach (var btn in navButtons)
            {
                btn.FillColor = UITheme.BgSidebar;
                btn.ForeColor = Color.FromArgb(200, 215, 235);
                btn.Font      = UITheme.FontSidebar;
            }
            active.FillColor = UITheme.Primary;
            active.ForeColor = Color.White;
            active.Font      = UITheme.FontLabelBold;
        }

        private void guna2Panel1_Paint(object sender, System.Windows.Forms.PaintEventArgs e) { }
        private void flowLayoutPanel1_Paint(object sender, System.Windows.Forms.PaintEventArgs e) { }
        private void guna2Panel5_Paint(object sender, System.Windows.Forms.PaintEventArgs e) { }
        private void guna2Panel4_Paint(object sender, System.Windows.Forms.PaintEventArgs e) { }
        private void guna2Panel2_Paint(object sender, System.Windows.Forms.PaintEventArgs e) { }
        private void guna2Panel3_Paint(object sender, System.Windows.Forms.PaintEventArgs e) { }

        // ─────────────────────────────────────────────
        //  ILUSTRASI LOGO SIDEBAR (sama dengan FLogin)
        // ─────────────────────────────────────────────

        private void PicLogo_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int w = picLogo.Width;   // 133
            int h = picLogo.Height;  // 90

            // ── Background lingkaran dekoratif ────────────────
            DrawLogoCircle(g, w / 2, h / 2, 38, Color.FromArgb(18, 255, 255, 255));
            DrawLogoCircle(g, w / 2, h / 2, 30, Color.FromArgb(14, 255, 255, 255));

            // ── Lapangan futsal mini ──────────────────────────
            int fx = 14, fy = 18, fw = w - 28, fh = h - 36;
            var fieldRect = new Rectangle(fx, fy, fw, fh);

            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                fieldRect,
                Color.FromArgb(46, 125, 50),
                Color.FromArgb(27, 94, 32),
                System.Drawing.Drawing2D.LinearGradientMode.Vertical))
                g.FillRectangle(brush, fieldRect);

            using (var pen = new Pen(Color.FromArgb(180, 255, 255, 255), 1.5f))
            {
                g.DrawRectangle(pen, fieldRect);
                // Garis tengah
                g.DrawLine(pen, fx + fw / 2, fy, fx + fw / 2, fy + fh);
                // Lingkaran tengah
                int cr = 9;
                g.DrawEllipse(pen, fx + fw / 2 - cr, fy + fh / 2 - cr, cr * 2, cr * 2);
            }

            // Gawang kiri & kanan
            int gw = 4, gh = 14;
            using (var pen = new Pen(Color.FromArgb(220, 255, 255, 255), 2f))
            {
                g.DrawRectangle(pen, fx - gw, fy + (fh - gh) / 2, gw, gh);
                g.DrawRectangle(pen, fx + fw, fy + (fh - gh) / 2, gw, gh);
            }

            // Bola kecil di tengah
            using (var brush = new SolidBrush(Color.White))
                g.FillEllipse(brush, fx + fw / 2 - 4, fy + fh / 2 - 4, 8, 8);

            // ── Teks "PKK" di bawah lapangan ─────────────────
            using (var font  = new Font("Segoe UI", 7.5f, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.FromArgb(200, 255, 255, 255)))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString("PKK FUTSAL", font, brush,
                    new RectangleF(0, fy + fh + 4, w, 14), sf);
            }
        }

        private void DrawLogoCircle(System.Drawing.Graphics g, int cx, int cy, int r, Color c)
        {
            using (var brush = new SolidBrush(c))
                g.FillEllipse(brush, cx - r, cy - r, r * 2, r * 2);
        }


        Boolean buka = true;

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (buka == true)
            {
                guna2Panel5.Height += 10;
                if (guna2Panel5.Height <= 150)
                {
                    guna2Panel5.Height = 150;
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


        private void Fadmin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            ModalKeluar mk = new ModalKeluar("Apakah Mau Keluar?");
            DialogResult setuju = DB.dr(this, mk);
            if (setuju == DialogResult.Yes)
            {
                SetActiveNav(guna2Button2);
                DB.login.Visible = true;
                this.Hide();
            }
        }
    }
}
