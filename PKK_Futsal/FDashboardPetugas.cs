using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PKK_Futsal
{
    /// <summary>
    /// Dashboard beranda untuk Fpetugas.
    /// Menampilkan 3 card: Lapangan Tersedia, Booking Hari Ini, Total Pengguna
    /// + tabel booking hari ini.
    /// Pola sama persis dengan FDashboard (Fadmin).
    /// </summary>
    public partial class FDashboardPetugas : Form
    {
        public FDashboardPetugas()
        {
            InitializeComponent();
        }

        private void FDashboardPetugas_Load(object sender, EventArgs e)
        {
            this.Font      = UITheme.FontLabel;
            this.BackColor = UITheme.BgPage;

            MuatDashboard();

            // Refresh layout saat ukuran berubah
            this.Resize += (s, ev) => DoLayout();
        }

        // ─────────────────────────────────────────────
        //  MUAT DATA & BANGUN CARD
        // ─────────────────────────────────────────────

        private void MuatDashboard()
        {
            try
            {
                // Ambil 3 data yang dibutuhkan petugas
                int lapanganTersedia = AmbilAngka("SELECT COUNT(*) FROM tlapangan");
                int bookingHariIni   = AmbilAngka(
                    $"SELECT COUNT(*) FROM tpemesanan WHERE tgl_pemesanan = '{DateTime.Now:yyyy-MM-dd}'");
                int totalPengguna    = AmbilAngka("SELECT COUNT(*) FROM tpengguna");

                // Bersihkan card lama lalu buat ulang
                panelCards.Controls.Clear();

                panelCards.Controls.Add(BuatCard(
                    "🏟", "Lapangan Tersedia", lapanganTersedia.ToString(),
                    "Lapangan aktif", Color.FromArgb(46, 125, 50)));

                panelCards.Controls.Add(BuatCard(
                    "📅", "Booking Hari Ini", bookingHariIni.ToString(),
                    DateTime.Now.ToString("dd MMM yyyy"), Color.FromArgb(230, 81, 0)));

                panelCards.Controls.Add(BuatCard(
                    "👥", "Total Pengguna", totalPengguna.ToString(),
                    "Pelanggan terdaftar", UITheme.Primary));

                // Muat tabel booking hari ini
                MuatTabelHariIni();

                DoLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat dashboard: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ─────────────────────────────────────────────
        //  TABEL TRANSAKSI TERBARU
        //  Menampilkan 10 transaksi terbaru dari semua tanggal
        //  agar data yang baru diinput di FTransaksi langsung terlihat
        // ─────────────────────────────────────────────

        private void MuatTabelHariIni()
        {
            try
            {
                // Ambil 10 transaksi terbaru dari semua tanggal
                // ORDER BY id_pemesanan DESC = yang paling baru di atas
                DB.CRUD(
                    "SELECT tg.nama AS pelanggan, tl.nama_lapangan, " +
                    "tp.tgl_pemesanan, tp.waktu_mulai, tp.waktu_selesai, " +
                    "tp.total_harga, tp.status " +
                    "FROM tpemesanan tp " +
                    "JOIN tpengguna tg ON tp.id_pengguna = tg.id_pengguna " +
                    "JOIN tlapangan tl ON tp.id_lapangan = tl.id_lapangan " +
                    "ORDER BY tp.id_pemesanan DESC " +  // terbaru di atas
                    "LIMIT 10");                         // tampilkan 10 data

                // Kosongkan tabel dulu sebelum diisi ulang
                dgvBooking.Rows.Clear();

                // Isi tabel dengan data dari database
                foreach (DataRow r in DB.DS.Tables[0].Rows)
                {
                    dgvBooking.Rows.Add(
                        r["pelanggan"],
                        r["nama_lapangan"],
                        Convert.ToDateTime(r["tgl_pemesanan"]).ToString("dd MMM yyyy"),
                        r["waktu_mulai"].ToString().Substring(0, 5) + " – " +
                        r["waktu_selesai"].ToString().Substring(0, 5),
                        "Rp " + Convert.ToInt64(r["total_harga"]).ToString("N0"),
                        r["status"]);
                }
            }
            catch { /* belum ada data — abaikan */ }
        }

        // ─────────────────────────────────────────────
        //  BUAT CARD — pola sama dengan FDashboard
        // ─────────────────────────────────────────────

        private Panel BuatCard(string emoji, string judul, string nilai,
                                string subjudul, Color warna)
        {
            var card = new Panel
            {
                Size      = new Size(200, 110),
                BackColor = Color.White,
                Tag       = warna
            };

            // Rounded corner + shadow + accent bar kiri
            card.Paint += (s, e) =>
            {
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                var rect = new Rectangle(0, 0, card.Width - 1, card.Height - 1);

                using (var shadow = new SolidBrush(Color.FromArgb(15, 0, 0, 0)))
                    g.FillRectangle(shadow, new Rectangle(3, 3, card.Width - 1, card.Height - 1));

                using (var path = RoundedRect(rect, 10))
                using (var brush = new SolidBrush(Color.White))
                    g.FillPath(brush, path);

                using (var path = RoundedRect(new Rectangle(0, 0, 6, card.Height - 1), 3))
                using (var brush = new SolidBrush(warna))
                    g.FillPath(brush, path);
            };

            card.Controls.Add(new Label
            {
                Text      = emoji,
                Font      = new Font("Segoe UI Emoji", 20f),
                AutoSize  = true,
                BackColor = Color.Transparent,
                Location  = new Point(18, 10)
            });
            card.Controls.Add(new Label
            {
                Text      = nilai,
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = warna,
                AutoSize  = true,
                BackColor = Color.Transparent,
                Location  = new Point(18, 44)
            });
            card.Controls.Add(new Label
            {
                Text      = judul,
                Font      = new Font("Segoe UI", 8.5f, FontStyle.Bold),
                ForeColor = UITheme.TextPrimary,
                AutoSize  = true,
                BackColor = Color.Transparent,
                Location  = new Point(18, 68)
            });
            card.Controls.Add(new Label
            {
                Text      = subjudul,
                Font      = UITheme.FontSmall,
                ForeColor = UITheme.TextMuted,
                AutoSize  = true,
                BackColor = Color.Transparent,
                Location  = new Point(18, 86)
            });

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
        //  LAYOUT — responsif saat resize
        // ─────────────────────────────────────────────

        private void DoLayout()
        {
            int w    = this.ClientSize.Width;
            int h    = this.ClientSize.Height;
            int padX = 24;
            int padY = 16;
            int gap  = 14;

            // Judul & tombol refresh
            lblJudul.Location   = new Point(padX, padY);
            lblSub.Location     = new Point(padX, lblJudul.Bottom + 2);
            btnRefresh.Location = new Point(w - btnRefresh.Width - padX, padY);

            // Panel card — 3 card merata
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

            // Label tabel
            lblTabel.Location = new Point(padX, panelCards.Bottom + 20);

            // DataGridView — isi sisa area
            int gridTop = lblTabel.Bottom + 8;
            dgvBooking.Location = new Point(padX, gridTop);
            dgvBooking.Size     = new Size(w - padX * 2, h - gridTop - padX);
        }

        // ─────────────────────────────────────────────
        //  HELPER
        // ─────────────────────────────────────────────

        private int AmbilAngka(string query)
        {
            DB.CRUD(query);
            if (DB.DS.Tables[0].Rows.Count > 0)
                return Convert.ToInt32(DB.DS.Tables[0].Rows[0][0]);
            return 0;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            MuatDashboard();
        }
    }
}
