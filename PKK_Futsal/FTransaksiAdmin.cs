using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PKK_Futsal
{
    /// <summary>
    /// Halaman Transaksi untuk Admin.
    /// Admin hanya bisa MELIHAT data transaksi dan melihat detail struk.
    /// Admin TIDAK bisa menambah booking baru.
    /// </summary>
    public partial class FTransaksiAdmin : Form
    {
        public FTransaksiAdmin()
        {
            InitializeComponent();
        }

        private void FTransaksiAdmin_Load(object sender, EventArgs e)
        {
            this.Font      = UITheme.FontLabel;
            this.BackColor = UITheme.BgPage;

            // Toolbar
            panelToolbar.FillColor = UITheme.BgCard;
            label1.Font      = UITheme.FontTitle;
            label1.ForeColor = UITheme.TextPrimary;

            // Search box
            UIHelper.ApplyGunaInputStyle(txtCari);
            txtCari.PlaceholderText = "🔍  Cari pelanggan / lapangan...";

            // Tombol Cari
            UIHelper.ApplyGunaButtonPrimary(btnCari);
            btnCari.Text         = "🔍  Cari";
            btnCari.BorderRadius = UITheme.BorderRadius;

            // Keterangan untuk admin
            lblInfo.Text      = "ℹ️  Klik baris untuk melihat detail struk";
            lblInfo.Font      = UITheme.FontSmall;
            lblInfo.ForeColor = UITheme.TextMuted;

            // Grid style
            ApplyGridStyle();

            // Posisi tombol responsif
            this.Resize += (s, ev) => RepositionToolbar();
            RepositionToolbar();

            tampildata("");
        }

        private void RepositionToolbar()
        {
            int w      = panelToolbar.Width;
            int btnH   = 32;
            int btnW   = 100;
            int gap    = 8;
            int btnTop = (panelToolbar.Height - btnH) / 2;

            // Tombol Cari — pojok kanan
            btnCari.Size     = new Size(btnW, btnH);
            btnCari.Location = new Point(w - btnW - gap, btnTop);

            // Search box — dari kanan label sampai sebelum tombol Cari
            int searchLeft  = label1.Right + 16;
            int searchRight = btnCari.Left - gap;
            if (searchRight > searchLeft)
            {
                txtCari.Location = new Point(searchLeft, btnTop);
                txtCari.Size     = new Size(searchRight - searchLeft, btnH);
            }

            // Label info — di bawah toolbar
            lblInfo.Location = new Point(8, panelToolbar.Height + 4);
        }

        private void ApplyGridStyle()
        {
            guna2DataGridView1.EnableHeadersVisualStyles = false;
            guna2DataGridView1.BorderStyle               = BorderStyle.None;
            guna2DataGridView1.BackgroundColor           = UITheme.BgCard;
            guna2DataGridView1.GridColor                 = UITheme.GridBorder;
            guna2DataGridView1.CellBorderStyle           = DataGridViewCellBorderStyle.SingleHorizontal;

            guna2DataGridView1.ColumnHeadersDefaultCellStyle.BackColor          = UITheme.GridHeader;
            guna2DataGridView1.ColumnHeadersDefaultCellStyle.ForeColor          = Color.White;
            guna2DataGridView1.ColumnHeadersDefaultCellStyle.Font               = UITheme.FontGridHeader;
            guna2DataGridView1.ColumnHeadersDefaultCellStyle.SelectionBackColor = UITheme.GridHeader;
            guna2DataGridView1.ColumnHeadersDefaultCellStyle.Padding            = new Padding(8, 0, 0, 0);
            guna2DataGridView1.ColumnHeadersHeight                              = UITheme.GridHeaderHeight;
            guna2DataGridView1.ColumnHeadersBorderStyle                         = DataGridViewHeaderBorderStyle.None;

            guna2DataGridView1.DefaultCellStyle.Font               = UITheme.FontGrid;
            guna2DataGridView1.DefaultCellStyle.ForeColor          = UITheme.TextPrimary;
            guna2DataGridView1.DefaultCellStyle.BackColor          = UITheme.GridRowNormal;
            guna2DataGridView1.DefaultCellStyle.SelectionBackColor = UITheme.GridRowSelect;
            guna2DataGridView1.DefaultCellStyle.SelectionForeColor = UITheme.TextPrimary;
            guna2DataGridView1.DefaultCellStyle.Padding            = new Padding(8, 0, 4, 0);

            guna2DataGridView1.AlternatingRowsDefaultCellStyle.BackColor           = UITheme.GridRowAlt;
            guna2DataGridView1.AlternatingRowsDefaultCellStyle.SelectionBackColor  = UITheme.GridRowSelect;
            guna2DataGridView1.AlternatingRowsDefaultCellStyle.SelectionForeColor  = UITheme.TextPrimary;

            guna2DataGridView1.RowTemplate.Height    = UITheme.GridRowHeight;
            guna2DataGridView1.RowHeadersVisible     = false;
            guna2DataGridView1.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
            guna2DataGridView1.MultiSelect           = false;
            guna2DataGridView1.AllowUserToAddRows    = false;
            guna2DataGridView1.AllowUserToDeleteRows = false;
            guna2DataGridView1.AllowUserToResizeRows = false;
            guna2DataGridView1.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public void tampildata(string cariapa)
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                guna2DataGridView1.Rows.Clear();

                DB.CRUD(
                    "SELECT tp.id_pemesanan, " +
                    "tp.tgl_pemesanan, tp.waktu_mulai, tp.waktu_selesai, " +
                    "tp.durasi, tp.total_harga, tp.status, " +
                    "tg.nama AS nama_pelanggan, " +
                    "tl.nama_lapangan " +
                    "FROM tpemesanan tp " +
                    "JOIN tpengguna tg ON tp.id_pengguna = tg.id_pengguna " +
                    "JOIN tlapangan tl ON tp.id_lapangan = tl.id_lapangan " +
                    $"WHERE tg.nama LIKE '%{cariapa}%' OR tl.nama_lapangan LIKE '%{cariapa}%' " +
                    "ORDER BY tp.id_pemesanan DESC"
                );

                foreach (DataRow baris in DB.DS.Tables[0].Rows)
                {
                    guna2DataGridView1.Rows.Add(
                        "" + baris["id_pemesanan"],
                        "" + baris["nama_pelanggan"],
                        "" + baris["nama_lapangan"],
                        "" + baris["tgl_pemesanan"],
                        "" + baris["waktu_mulai"],
                        "" + baris["waktu_selesai"],
                        "" + baris["durasi"],
                        "" + baris["total_harga"],
                        "" + baris["status"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        // ── Klik baris → tampilkan form detail transaksi ─────
        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = guna2DataGridView1.Rows[e.RowIndex];

            // Kirim semua data baris langsung ke FDetailTransaksi
            FDetailTransaksi detail = new FDetailTransaksi(
                idPemesanan  : row.Cells[0].Value?.ToString() ?? "-",
                pelanggan    : row.Cells[1].Value?.ToString() ?? "-",
                lapangan     : row.Cells[2].Value?.ToString() ?? "-",
                tanggal      : row.Cells[3].Value?.ToString() ?? "-",
                jamMulai     : row.Cells[4].Value?.ToString() ?? "-",
                jamSelesai   : row.Cells[5].Value?.ToString() ?? "-",
                durasi       : row.Cells[6].Value?.ToString() ?? "-",
                total        : row.Cells[7].Value?.ToString() ?? "0",
                status       : row.Cells[8].Value?.ToString() ?? "-"
            );
            detail.ShowDialog(this);
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            tampildata(txtCari.Text);
        }
    }
}
