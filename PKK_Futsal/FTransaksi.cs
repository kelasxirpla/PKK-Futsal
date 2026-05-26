using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PKK_Futsal
{
    public partial class FTransaksi : Form
    {
        public FTransaksi()
        {
            InitializeComponent();
        }

        private void FTransaksi_Load(object sender, EventArgs e)
        {
            this.Font      = UITheme.FontLabel;
            this.BackColor = UITheme.BgPage;

            // ── Toolbar ───────────────────────────────────────
            panelToolbar.FillColor = UITheme.BgCard;

            // Label judul
            label1.Font      = UITheme.FontTitle;
            label1.ForeColor = UITheme.TextPrimary;

            // Search box
            UIHelper.ApplyGunaInputStyle(txtCari);
            txtCari.PlaceholderText = "🔍  Cari pelanggan / lapangan...";

            // Tombol Cari
            UIHelper.ApplyGunaButtonPrimary(btnCari);
            btnCari.Text         = "🔍  Cari";
            btnCari.BorderRadius = UITheme.BorderRadius;

            // Tombol Tambah Booking
            UIHelper.ApplyGunaButtonPrimary(btntambah);
            btntambah.Text         = "＋  Tambah Booking";
            btntambah.BorderRadius = UITheme.BorderRadius;

            // ── Grid style ────────────────────────────────────
            ApplyGridStyle();

            // ── Posisi tombol responsif ───────────────────────
            this.Resize += (s, ev) => RepositionToolbar();
            RepositionToolbar();

            tampildata("");
        }

        // Posisikan search + tombol di toolbar saat resize
        private void RepositionToolbar()
        {
            int w          = panelToolbar.Width;
            int btnH       = 32;
            int btnTambahW = 155;
            int btnCariW   = 100;
            int gap        = 8;
            int btnTop     = (panelToolbar.Height - btnH) / 2;

            // Tombol Tambah — pojok kanan
            btntambah.Size     = new Size(btnTambahW, btnH);
            btntambah.Location = new Point(w - btnTambahW - gap, btnTop);

            // Tombol Cari — sebelah kiri Tambah
            btnCari.Size     = new Size(btnCariW, btnH);
            btnCari.Location = new Point(btntambah.Left - btnCariW - gap, btnTop);

            // Search box — dari kanan label sampai sebelum tombol Cari
            int searchLeft  = label1.Right + 16;
            int searchRight = btnCari.Left - gap;
            if (searchRight > searchLeft)
            {
                txtCari.Location = new Point(searchLeft, btnTop);
                txtCari.Size     = new Size(searchRight - searchLeft, btnH);
            }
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
                    "ORDER BY tp.id_pemesanan DESC"  // data terbaru (ID terbesar) di atas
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

        private void btntambah_Click(object sender, EventArgs e)
        {
            FBooking form = new FBooking();
            form.ShowDialog();
            tampildata(txtCari.Text);
        }

        private void btnCari_Click(object sender, EventArgs e)
        {
            tampildata(txtCari.Text);
        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
