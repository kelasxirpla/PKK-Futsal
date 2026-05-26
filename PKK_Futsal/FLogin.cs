using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PKK_Futsal
{
    public partial class FLogin : Form
    {
        public FLogin()
        {
            InitializeComponent();
        }

        private void FLogin_Load(object sender, EventArgs e)
        {
            this.Font = UITheme.FontLabel;

            panelBranding.FillColor = UITheme.PrimaryDark;
            panelForm.FillColor     = UITheme.BgPage;

            // Gambar ilustrasi lapangan futsal di canvas
            picCanvas.Paint += PicCanvas_Paint;
            picCanvas.Invalidate();

            // Input style
            UIHelper.ApplyGunaInputStyle(txtuser);
            UIHelper.ApplyGunaInputStyle(txtpass);

            // Tombol login
            UIHelper.ApplyGunaButtonPrimary(buttonlogin);
            buttonlogin.Text         = "  MASUK  →";
            buttonlogin.Tag          = "  MASUK  →";
            buttonlogin.BorderRadius = 8;

            // Layout responsif
            this.Resize += (s, ev) => DoLayout();
            DoLayout();
        }

        // ─────────────────────────────────────────────
        //  ILUSTRASI LAPANGAN FUTSAL (GDI+)
        // ─────────────────────────────────────────────

        private void PicCanvas_Paint(object sender, PaintEventArgs e)
        {
            var g  = e.Graphics;
            g.SmoothingMode      = SmoothingMode.AntiAlias;
            g.InterpolationMode  = InterpolationMode.HighQualityBicubic;

            int w = picCanvas.Width;
            int h = picCanvas.Height;

            // ── Lingkaran dekoratif latar ─────────────────────
            DrawCircle(g, w / 2, h / 2 - 10, 130,
                Color.FromArgb(20, 255, 255, 255));
            DrawCircle(g, w / 2, h / 2 - 10, 105,
                Color.FromArgb(15, 255, 255, 255));

            // ── Lapangan futsal (persegi panjang hijau) ───────
            int fx = 30, fy = 60, fw = w - 60, fh = (int)(h * 0.55);
            var fieldRect = new Rectangle(fx, fy, fw, fh);

            // Rumput — gradient hijau
            using (var brush = new LinearGradientBrush(
                fieldRect,
                Color.FromArgb(46, 125, 50),
                Color.FromArgb(27, 94, 32),
                LinearGradientMode.Vertical))
                g.FillRectangle(brush, fieldRect);

            // Border lapangan
            using (var pen = new Pen(Color.FromArgb(200, 255, 255, 255), 2.5f))
                g.DrawRectangle(pen, fieldRect);

            // Garis tengah
            using (var pen = new Pen(Color.FromArgb(180, 255, 255, 255), 2f))
                g.DrawLine(pen, fx + fw / 2, fy, fx + fw / 2, fy + fh);

            // Lingkaran tengah
            int cr = 28;
            using (var pen = new Pen(Color.FromArgb(180, 255, 255, 255), 2f))
                g.DrawEllipse(pen, fx + fw / 2 - cr, fy + fh / 2 - cr, cr * 2, cr * 2);

            // Titik tengah
            using (var brush = new SolidBrush(Color.White))
                g.FillEllipse(brush, fx + fw / 2 - 3, fy + fh / 2 - 3, 6, 6);

            // Area penalti kiri
            int pa = 40, pb = 70;
            using (var pen = new Pen(Color.FromArgb(180, 255, 255, 255), 2f))
            {
                g.DrawRectangle(pen, fx, fy + (fh - pb) / 2, pa, pb);
                g.DrawRectangle(pen, fx + fw - pa, fy + (fh - pb) / 2, pa, pb);
            }

            // Gawang kiri & kanan
            int gw = 8, gh = 40;
            using (var pen = new Pen(Color.FromArgb(220, 255, 255, 255), 3f))
            {
                g.DrawRectangle(pen, fx - gw, fy + (fh - gh) / 2, gw, gh);
                g.DrawRectangle(pen, fx + fw, fy + (fh - gh) / 2, gw, gh);
            }

            // ── Bola futsal ───────────────────────────────────
            int bx = fx + fw / 2 - 14, by = fy + fh / 2 - 14;
            using (var brush = new SolidBrush(Color.White))
                g.FillEllipse(brush, bx, by, 28, 28);
            // Pentagon hitam di bola
            using (var pen = new Pen(Color.FromArgb(40, 40, 40), 1.5f))
            {
                g.DrawEllipse(pen, bx, by, 28, 28);
                // Pola bola sederhana
                g.DrawLine(pen, bx + 14, by + 2, bx + 14, by + 26);
                g.DrawLine(pen, bx + 2, by + 14, bx + 26, by + 14);
                g.DrawLine(pen, bx + 5, by + 5, bx + 23, by + 23);
                g.DrawLine(pen, bx + 23, by + 5, bx + 5, by + 23);
            }

            // ── Teks "FUTSAL" di bawah lapangan ──────────────
            using (var font  = new Font("Segoe UI", 11f, FontStyle.Bold))
            using (var brush = new SolidBrush(Color.FromArgb(200, 255, 255, 255)))
            {
                var sf = new StringFormat { Alignment = StringAlignment.Center };
                g.DrawString("⚽  FUTSAL ARENA", font, brush,
                    new RectangleF(0, fy + fh + 14, w, 28), sf);
            }

            // ── Bintang dekoratif pojok ───────────────────────
            DrawStar(g, 22, 22, 10, Color.FromArgb(80, 255, 220, 50));
            DrawStar(g, w - 22, 22, 8, Color.FromArgb(60, 255, 220, 50));
            DrawStar(g, 18, h - 30, 7, Color.FromArgb(50, 255, 220, 50));
            DrawStar(g, w - 18, h - 30, 9, Color.FromArgb(70, 255, 220, 50));

            // ── Lingkaran kecil dekoratif ─────────────────────
            DrawCircle(g, 10, h / 2, 18, Color.FromArgb(25, 255, 255, 255));
            DrawCircle(g, w - 10, h / 3, 14, Color.FromArgb(20, 255, 255, 255));
        }

        private void DrawCircle(Graphics g, int cx, int cy, int r, Color c)
        {
            using (var brush = new SolidBrush(c))
                g.FillEllipse(brush, cx - r, cy - r, r * 2, r * 2);
        }

        private void DrawStar(Graphics g, int cx, int cy, int r, Color c)
        {
            // Bintang 5 titik sederhana
            var pts = new PointF[10];
            for (int i = 0; i < 10; i++)
            {
                double angle = Math.PI / 5 * i - Math.PI / 2;
                float  rad   = (i % 2 == 0) ? r : r * 0.4f;
                pts[i] = new PointF(
                    cx + (float)(rad * Math.Cos(angle)),
                    cy + (float)(rad * Math.Sin(angle)));
            }
            using (var brush = new SolidBrush(c))
                g.FillPolygon(brush, pts);
        }

        // ─────────────────────────────────────────────
        //  LAYOUT
        // ─────────────────────────────────────────────

        private void DoLayout()
        {
            int pw = panelForm.Width;
            int ph = panelForm.Height;

            int formW  = Math.Min((int)(pw * 0.60), 360);
            int startX = (pw - formW) / 2;
            int startY = (int)(ph * 0.28);
            int gap    = 14;

            lblWelcome.AutoSize  = true;
            lblWelcome.Location  = new Point(startX, startY);

            lblSubWelcome.AutoSize = true;
            lblSubWelcome.Location = new Point(startX, lblWelcome.Bottom + 6);

            lblDivider.Size     = new Size(50, 4);
            lblDivider.Location = new Point(startX, lblSubWelcome.Bottom + 10);

            label1.AutoSize  = true;
            label1.Location  = new Point(startX, lblDivider.Bottom + 20);

            txtuser.Location = new Point(startX, label1.Bottom + 4);
            txtuser.Size     = new Size(formW, 42);

            label2.AutoSize  = true;
            label2.Location  = new Point(startX, txtuser.Bottom + gap);

            txtpass.Location = new Point(startX, label2.Bottom + 4);
            txtpass.Size     = new Size(formW, 42);

            buttonlogin.Location = new Point(startX, txtpass.Bottom + 20);
            buttonlogin.Size     = new Size(formW, 46);

            lblCopyright.AutoSize = true;
            lblCopyright.Location = new Point(startX, buttonlogin.Bottom + 24);

            // Panel kiri — canvas dan teks center
            int bw = panelBranding.Width;
            int bh = panelBranding.Height;

            int canvasW = Math.Min(bw - 60, 340);
            int canvasH = (int)(canvasW * 0.85);
            picCanvas.Size     = new Size(canvasW, canvasH);
            picCanvas.Location = new Point((bw - canvasW) / 2, (int)(bh * 0.10));
            picCanvas.Invalidate(); // redraw saat resize

            lblAppName.Size      = new Size(bw, 50);
            lblAppName.Location  = new Point(0, picCanvas.Bottom + 16);

            lblTagline.Size      = new Size(bw, 30);
            lblTagline.Location  = new Point(0, lblAppName.Bottom + 4);

            lblVersion.Size      = new Size(bw, 24);
            lblVersion.Location  = new Point(0, lblTagline.Bottom + 6);
        }

        // ─────────────────────────────────────────────
        //  LOGIN LOGIC
        // ─────────────────────────────────────────────

        private void buttonlogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtuser.Text))
            {
                MessageBox.Show("Username tidak boleh kosong.", "Perhatian",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtuser.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtpass.Text))
            {
                MessageBox.Show("Password tidak boleh kosong.", "Perhatian",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtpass.Focus();
                return;
            }

            buttonlogin.Enabled = false;
            buttonlogin.Text    = "Memverifikasi...";
            this.Cursor         = Cursors.WaitCursor;

            try
            {
                DB.CRUD($"SELECT * FROM tpetugas WHERE username = '{txtuser.Text.Trim()}' AND password = '{txtpass.Text}'");
                int cekbaris = DB.DS.Tables[0].Rows.Count;

                if (cekbaris == 1)
                {
                    DataRow data     = DB.DS.Tables[0].Rows[0];
                    string hak_akses = data["hak"].ToString().Trim();

                    if (hak_akses == "admin")
                    {
                        KF.hakAkses  = "admin";   // simpan hak akses
                        Fadmin menu  = new Fadmin();
                        KF.fadmin    = menu;
                        menu.idpetu  = "" + data["id_petugas"];
                        menu.Visible = true;
                        this.Hide();
                        txtuser.Clear();
                        txtpass.Clear();
                    }
                    else if (hak_akses == "petugas")
                    {
                        KF.hakAkses   = "petugas"; // simpan hak akses
                        Fpetugas menu = new Fpetugas();
                        menu.idpetu   = data["id_petugas"].ToString();
                        menu.Visible  = true;
                        this.Hide();
                        txtuser.Clear();
                        txtpass.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Hak akses tidak dikenali.", "Login Gagal",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                else
                {
                    MessageBox.Show("Username atau password salah. Silakan coba lagi.",
                        "Login Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtpass.Clear();
                    txtpass.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal terhubung ke database:\n" + ex.Message,
                    "Error Koneksi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                buttonlogin.Enabled = true;
                buttonlogin.Text    = "  MASUK  →";
                this.Cursor         = Cursors.Default;
            }
        }

        private void label1_Click(object sender, EventArgs e) { }
        private void txtpass_TextChanged(object sender, EventArgs e) { }
        private void guna2Shapes1_Click(object sender, EventArgs e) { }

        private void FLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
