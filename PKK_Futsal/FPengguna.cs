using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PKK_Futsal
{
    public partial class FPengguna : Form
    {
        public FPengguna()
        {
            InitializeComponent();
        }

        private void FPengguna_Load(object sender, EventArgs e)
        {
            this.Font      = UITheme.FontLabel;
            this.BackColor = UITheme.BgPage;

            panelToolbar.FillColor = UITheme.BgCard;

            UIHelper.ApplyGunaInputStyle(guna2TextBox1);
            guna2TextBox1.PlaceholderText = "🔍  Cari nama pengguna...";

            UIHelper.ApplyGunaButtonPrimary(guna2Button2);
            guna2Button2.Text         = "🔍  Cari";
            guna2Button2.BorderRadius = UITheme.BorderRadius;

            UIHelper.ApplyGunaButtonPrimary(guna2Button1);
            guna2Button1.Text         = "＋  Tambah Pengguna";
            guna2Button1.BorderRadius = UITheme.BorderRadius;

            ApplyGridStyle();

            this.Resize += (s, ev) => RepositionButtons();
            RepositionButtons();

            tampildata("");
        }

        private void RepositionButtons()
        {
            int panelW     = panelToolbar.Width;
            int btnH       = 32;
            int btnCariW   = 100;
            int btnTambahW = 155;
            int gap        = 8;
            int btnTop     = (panelToolbar.Height - btnH) / 2;

            guna2Button1.Size     = new Size(btnTambahW, btnH);
            guna2Button1.Location = new Point(panelW - btnTambahW - gap, btnTop);

            guna2Button2.Size     = new Size(btnCariW, btnH);
            guna2Button2.Location = new Point(guna2Button1.Left - btnCariW - gap, btnTop);

            guna2TextBox1.Location = new Point(gap, btnTop);
            guna2TextBox1.Size     = new Size(guna2Button2.Left - gap * 2, btnH);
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
                DB.CRUD($"SELECT * FROM `tpengguna` WHERE nama LIKE '%{cariapa}%'");
                foreach (DataRow baris in DB.DS.Tables[0].Rows)
                {
                    guna2DataGridView1.Rows.Add(
                        "" + baris["id_pengguna"],
                        "" + baris["nama"],
                        "" + baris["telepon"]);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal memuat data: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally { this.Cursor = Cursors.Default; }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            Modalpgna input = new Modalpgna();
            DialogResult setuju = DB.dr(this, input);
            if (setuju == DialogResult.OK)
            {
                DB.ShowModal(KF.fadmin, "Sukses", "Data berhasil disimpan", Properties.Resources.verified);
                tampildata("");
            }
        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (guna2DataGridView1.CurrentCell == null) return;
            int row = guna2DataGridView1.CurrentCell.RowIndex;
            int col = guna2DataGridView1.CurrentCell.ColumnIndex;
            string id = guna2DataGridView1.Rows[row].Cells[0].Value.ToString();

            if (col == 3) // Edit
            {
                Modalpgna edit = new Modalpgna();
                edit.atas.Text    = "Edit Data Pengguna";
                edit.bawah.Text   = "Perbarui informasi pengguna.";
                edit.id           = id;
                edit.txtnama.Text = guna2DataGridView1.Rows[row].Cells[1].Value.ToString();
                edit.txttlpn.Text = guna2DataGridView1.Rows[row].Cells[2].Value.ToString();
                edit.kondisi      = "ubah";
                DB.dr(this, edit);
                tampildata("");
            }

            if (col == 4) // Hapus
            {
                var ok = MessageBox.Show(
                    "Apakah Anda yakin ingin menghapus data pengguna ini?\nData yang dihapus tidak dapat dikembalikan.",
                    "Konfirmasi Hapus", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (ok == DialogResult.Yes)
                {
                    try
                    {
                        DB.CRUD($"DELETE FROM tpengguna WHERE id_pengguna = '{id}'");
                        tampildata("");
                        DB.ShowModal(KF.fadmin, "Sukses", "Data berhasil dihapus", Properties.Resources.verified);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Gagal menghapus: " + ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }

            if (col == 5) // Lihat Transaksi — aksi berbeda tergantung siapa yang login
            {
                string namaPengguna = guna2DataGridView1.Rows[row].Cells[1].Value.ToString();

                if (KF.hakAkses == "admin")
                {
                    // ── LOGIN ADMIN → buka form detail transaksi terbaru pengguna ──
                    DB.CRUD(
                        "SELECT tp.id_pemesanan, tl.nama_lapangan, " +
                        "tp.tgl_pemesanan, tp.waktu_mulai, tp.waktu_selesai, " +
                        "tp.durasi, tp.total_harga, tp.status " +
                        "FROM tpemesanan tp " +
                        "JOIN tlapangan tl ON tp.id_lapangan = tl.id_lapangan " +
                        $"WHERE tp.id_pengguna = '{id}' " +
                        "ORDER BY tp.id_pemesanan DESC LIMIT 1");

                    if (DB.DS.Tables[0].Rows.Count == 0)
                    {
                        MessageBox.Show(
                            $"Pengguna '{namaPengguna}' belum memiliki riwayat booking.",
                            "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    var r = DB.DS.Tables[0].Rows[0];
                    FDetailTransaksi detail = new FDetailTransaksi(
                        idPemesanan : r["id_pemesanan"].ToString(),
                        pelanggan   : namaPengguna,
                        lapangan    : r["nama_lapangan"].ToString(),
                        tanggal     : r["tgl_pemesanan"].ToString(),
                        jamMulai    : r["waktu_mulai"].ToString(),
                        jamSelesai  : r["waktu_selesai"].ToString(),
                        durasi      : r["durasi"].ToString(),
                        total       : r["total_harga"].ToString(),
                        status      : r["status"].ToString()
                    );
                    detail.ShowDialog(this);
                }
                else
                {
                    // ── LOGIN PETUGAS → buka FBooking untuk tambah booking ──
                    FBooking fb = new FBooking();
                    fb.ShowDialog();
                    // Refresh tabel setelah booking selesai
                    tampildata(guna2TextBox1.Text);
                }
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            tampildata(guna2TextBox1.Text);
        }
    }
}
