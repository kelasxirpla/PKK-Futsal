using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace PKK_Futsal
{
    /// <summary>
    /// Form detail satu transaksi booking — ditampilkan sebagai kartu detail.
    /// Menerima semua data langsung dari parameter constructor.
    /// </summary>
    public partial class FDetailTransaksi : Form
    {
        // Semua data booking disimpan di sini
        private string _idPemesanan, _pelanggan, _lapangan;
        private string _tanggal, _jamMulai, _jamSelesai;
        private string _durasi, _total, _status;

        public FDetailTransaksi(
            string idPemesanan, string pelanggan, string lapangan,
            string tanggal,     string jamMulai,  string jamSelesai,
            string durasi,      string total,     string status)
        {
            InitializeComponent();
            _idPemesanan = idPemesanan;
            _pelanggan   = pelanggan;
            _lapangan    = lapangan;
            _tanggal     = tanggal;
            _jamMulai    = jamMulai;
            _jamSelesai  = jamSelesai;
            _durasi      = durasi;
            _total       = total;
            _status      = status;
        }

        private void panelKartu_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void FDetailTransaksi_Load(object sender, EventArgs e)
        {
            this.Font = UITheme.FontLabel;

            // Format tanggal lebih rapi jika bisa diparse
            try
            {
                _tanggal = DateTime.Parse(_tanggal).ToString("dd MMMM yyyy");
            }
            catch { }

            // Format jam — ambil hanya HH:mm
            if (_jamMulai.Length >= 5)   _jamMulai   = _jamMulai.Substring(0, 5);
            if (_jamSelesai.Length >= 5) _jamSelesai = _jamSelesai.Substring(0, 5);

            // Format total harga
            try
            {
                long angka = Convert.ToInt64(_total);
                _total = "Rp " + angka.ToString("N0");
            }
            catch { _total = "Rp " + _total; }

            // Warna status badge
            Color warnaStatus = _status.ToLower() == "selesai"
                ? Color.FromArgb(46, 125, 50)   // hijau
                : Color.FromArgb(25, 65, 130);   // biru

            // Isi semua label
            lblNoBooking.Text   = $"#{_idPemesanan}";
            lblPelanggan.Text   = _pelanggan;
            lblLapangan.Text    = _lapangan;
            lblTanggal.Text     = _tanggal;
            lblWaktu.Text       = $"{_jamMulai}  –  {_jamSelesai}";
            lblDurasi.Text      = $"{_durasi} jam";
            lblTotal.Text       = _total;
            lblStatus.Text      = _status.ToUpper();
            lblStatus.ForeColor = warnaStatus;

            // Center kartu di panel background
            CenterKartu();
            this.Resize += (s, ev) => { CenterKartu(); RepositionFooter(); };
            RepositionFooter();

            // Gambar kartu saat panel di-paint
            panelKartu.Paint += PanelKartu_Paint;
            panelKartu.Invalidate();
        }

        private void CenterKartu()
        {
            // Posisikan kartu di tengah panel background
            int x = (panelBg.Width  - panelKartu.Width)  / 2;
            int y = (panelBg.Height - panelKartu.Height) / 2;
            panelKartu.Location = new Point(x < 10 ? 10 : x, y < 10 ? 10 : y);
        }

        // ─────────────────────────────────────────────
        //  GAMBAR KARTU DENGAN GDI+
        // ─────────────────────────────────────────────
        private void PanelKartu_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int w = panelKartu.Width;
            int h = panelKartu.Height;

            // Shadow
            using (var b = new SolidBrush(Color.FromArgb(20, 0, 0, 0)))
                g.FillRectangle(b, new Rectangle(4, 4, w - 2, h - 2));

            // Background kartu putih dengan rounded corner
            var rect = new Rectangle(0, 0, w - 5, h - 5);
            using (var path = RoundedRect(rect, 12))
            using (var b = new SolidBrush(Color.White))
                g.FillPath(b, path);

            // Garis atas biru tebal (aksen)
            using (var path = RoundedRect(new Rectangle(0, 0, w - 5, 6), 3))
            using (var b = new SolidBrush(UITheme.Primary))
                g.FillPath(b, path);

            // Garis pemisah horizontal di tengah (antara info dan total)
            int sepY = h - 90;
            using (var pen = new Pen(Color.FromArgb(220, 225, 235), 1f))
            {
                // Garis putus-putus seperti tiket
                pen.DashStyle = DashStyle.Dash;
                g.DrawLine(pen, 20, sepY, w - 25, sepY);
            }

            // Lingkaran kecil di kiri dan kanan garis pemisah (efek tiket)
            int r = 10;
            using (var b = new SolidBrush(Color.FromArgb(245, 247, 250)))
            {
                g.FillEllipse(b, -r, sepY - r, r * 2, r * 2);
                g.FillEllipse(b, w - 5 - r, sepY - r, r * 2, r * 2);
            }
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

        private void RepositionFooter()
        {
            int w = panelFooter.Width;
            btnTutup.Location = new Point(w - btnTutup.Width - 20, 13);
        }

        private void btnTutup_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
