using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PKK_Futsal
{
    public partial class FDashboard : Form
    {
        public FDashboard()
        {
            InitializeComponent();
        }

        private void FDashboard_Load(object sender, EventArgs e)
        {
            this.Font      = UITheme.FontLabel;
            this.BackColor = UITheme.BgPage;

            MuatDashboard();

            // Refresh saat resize
            this.Resize += (s, ev) => { panelCards.Invalidate(); DoLayout(); };
        }

        // ─────────────────────────────────────────────
        //  MUAT DATA & BANGUN CARD
        // ─────────────────────────────────────────────

        private void MuatDashboard()
        {
            try
            {
                // Ambil semua statistik sekaligus
                int totalPengguna  = AmbilAngka("SELECT COUNT(*) FROM tpengguna");
                int totalPetugas   = AmbilAngka("SELECT COUNT(*) FROM tpetugas");
                int totalLapangan  = AmbilAngka("SELECT COUNT(*) FROM tlapangan");
                int totalBooking   = AmbilAngka("SELECT COUNT(*) FROM tpemesanan");
                int bookingHariIni = AmbilAngka(
                    $"SELECT COUNT(*) FROM tpemesanan WHERE tgl_pemesanan = '{DateTime.Now:yyyy-MM-dd}'");
                long totalPendapatan = AmbilAngkaLong(
                    "SELECT IFNULL(SUM(total_harga),0) FROM tpemesanan WHERE status='booking'");

                // Bersihkan panel lama
                panelCards.Controls.Clear();

                // Buat 6 card
                panelCards.Controls.Add(BuatCard(
                    "👥", "Total Pengguna", totalPengguna.ToString(),
                    "Pelanggan terdaftar", UITheme.Primary));

                panelCards.Controls.Add(BuatCard(
                    "👤", "Total Petugas", totalPetugas.ToString(),
                    "Staff aktif", Color.FromArgb(0, 131, 143)));

                panelCards.Controls.Add(BuatCard(
                    "🏟", "Total Lapangan", totalLapangan.ToString(),
                    "Lapangan tersedia", Color.FromArgb(46, 125, 50)));

                panelCards.Controls.Add(BuatCard(
                    "📋", "Total Booking", totalBooking.ToString(),
                    "Semua pemesanan", Color.FromArgb(123, 31, 162)));

                panelCards.Controls.Add(BuatCard(
                    "📅", "Booking Hari Ini", bookingHariIni.ToString(),
                    DateTime.Now.ToString("dd MMM yyyy"), Color.FromArgb(230, 81, 0)));

                panelCards.Controls.Add(BuatCard(
                    "💰", "Total Pendapatan",
                    "Rp " + totalPendapatan.ToString("N0"),
                    "Dari booking aktif", Color.FromArgb(183, 28, 28)));

                // Tabel booking terbaru
                MuatTabelTerbaru();

                DoLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat dashboard: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int AmbilAngka(string query)
        {
            DB.CRUD(query);
            if (DB.DS.Tables[0].Rows.Count > 0)
                return Convert.ToInt32(DB.DS.Tables[0].Rows[0][0]);
            return 0;
        }

        private long AmbilAngkaLong(string query)
        {
            DB.CRUD(query);
            if (DB.DS.Tables[0].Rows.Count > 0)
                return Convert.ToInt64(DB.DS.Tables[0].Rows[0][0]);
            return 0;
        }

        // ─────────────────────────────────────────────
        //  BUAT CARD
        // ─────────────────────────────────────────────

        private Panel BuatCard(string emoji, string judul, string nilai,
                                string subjudul, Color warna)
        {
            var card = new Panel
            {
                Size      = new Size(200, 110),
                BackColor = Color.White,
                Cursor    = Cursors.Default,
                Tag       = warna
            };

            // Rounded corner via Paint
            card.Paint += (s, e) =>
            {
                var g    = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);

                // Shadow effect
                using (var shadow = new SolidBrush(Color.FromArgb(15, 0, 0, 0)))
                    g.FillRectangle(shadow, new Rectangle(3, 3, card.Width - 1, card.Height - 1));

                // Card background
                using (var path = RoundedRect(rect, 10))
                using (var brush = new SolidBrush(Color.White))
                    g.FillPath(brush, path);

                // Accent bar kiri
                using (var path = RoundedRect(new Rectangle(0, 0, 6, card.Height - 1), 3))
                using (var brush = new SolidBrush(warna))
                    g.FillPath(brush, path);
            };

            // Emoji icon
            var lblIcon = new Label
            {
                Text      = emoji,
                Font      = new Font("Segoe UI Emoji", 20f),
                AutoSize  = true,
                BackColor = Color.Transparent,
                Location  = new Point(18, 12)
            };

            // Nilai utama (angka besar)
            var lblNilai = new Label
            {
                Text      = nilai,
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = warna,
                AutoSize  = true,
                BackColor = Color.Transparent,
                Location  = new Point(18, 46)
            };

            // Judul
            var lblJudul = new Label
            {
                Text      = judul,
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = UITheme.TextPrimary,
                AutoSize  = true,
                BackColor = Color.Transparent,
                Location  = new Point(18, 70)
            };

            // Sub judul
            var lblSub = new Label
            {
                Text      = subjudul,
                Font      = UITheme.FontSmall,
                ForeColor = UITheme.TextMuted,
                AutoSize  = true,
                BackColor = Color.Transparent,
                Location  = new Point(18, 88)
            };

            card.Controls.AddRange(new Control[] { lblIcon, lblNilai, lblJudul, lblSub });
            return card;
        }

        private GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d    = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ─────────────────────────────────────────────
        //  TABEL BOOKING TERBARU
        // ─────────────────────────────────────────────

        private void MuatTabelTerbaru()
        {
            try
            {
                DB.CRUD(
                    "SELECT tp.id_pemesanan, tg.nama AS pelanggan, tl.nama_lapangan, " +
                    "tp.tgl_pemesanan, tp.waktu_mulai, tp.waktu_selesai, " +
                    "tp.total_harga, tp.status " +
                    "FROM tpemesanan tp " +
                    "JOIN tpengguna tg ON tp.id_pengguna = tg.id_pengguna " +
                    "JOIN tlapangan tl ON tp.id_lapangan = tl.id_lapangan " +
                    "ORDER BY tp.id_pemesanan DESC LIMIT 8");

                dgvTerbaru.Rows.Clear();
                foreach (DataRow r in DB.DS.Tables[0].Rows)
                {
                    dgvTerbaru.Rows.Add(
                        r["id_pemesanan"],
                        r["pelanggan"],
                        r["nama_lapangan"],
                        Convert.ToDateTime(r["tgl_pemesanan"]).ToString("dd MMM yyyy"),
                        r["waktu_mulai"].ToString().Substring(0, 5) + " – " +
                        r["waktu_selesai"].ToString().Substring(0, 5),
                        "Rp " + Convert.ToInt64(r["total_harga"]).ToString("N0"),
                        r["status"]);
                }
            }
            catch { /* tabel kosong — abaikan */ }
        }

        // ─────────────────────────────────────────────
        //  LAYOUT
        // ─────────────────────────────────────────────

        private void DoLayout()
        {
            int w    = this.ClientSize.Width;
            int h    = this.ClientSize.Height;
            int padX = 24;
            int padY = 16;
            int gap  = 14;

            lblJudul.Location   = new Point(padX, padY);
            lblSub.Location     = new Point(padX, lblJudul.Bottom + 2);
            btnRefresh.Location = new Point(w - btnRefresh.Width - padX, padY);

            int cardsTop = lblSub.Bottom + 16;
            panelCards.Location = new Point(padX, cardsTop);
            panelCards.Size     = new Size(w - padX * 2, 130);

            int cardCount = panelCards.Controls.Count;
            if (cardCount > 0)
            {
                int totalGap = gap * (cardCount - 1);
                int cardW    = (panelCards.Width - totalGap) / cardCount;
                int cardH    = 110;
                int cardTop  = (panelCards.Height - cardH) / 2;
                for (int i = 0; i < cardCount; i++)
                {
                    var card  = panelCards.Controls[i];
                    card.Size     = new Size(cardW, cardH);
                    card.Location = new Point(i * (cardW + gap), cardTop);
                }
            }

            lblTerbaru.Location = new Point(padX, panelCards.Bottom + 20);
            int gridTop = lblTerbaru.Bottom + 8;
            dgvTerbaru.Location = new Point(padX, gridTop);
            dgvTerbaru.Size     = new Size(w - padX * 2, h - gridTop - padX);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            MuatDashboard();
        }

        private void dgvTerbaru_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
