using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PKK_Futsal
{
    public partial class FBooking : Form
    {
        public FBooking()
        {
            InitializeComponent();
        }

        int hargaLapangan = 0;

        private void FBooking_Load(object sender, EventArgs e)
        {
            this.Font = UITheme.FontLabel;

            // Batasi dtTanggal: tidak boleh pilih tanggal sebelum hari ini
            // DateTime.Today = tanggal hari ini tanpa jam (00:00:00)
            dtTanggal.MinDate = DateTime.Today;  // minimum = hari ini
            dtTanggal.Value   = DateTime.Today;  // default tampil hari ini

            // Posisi tombol Simpan di footer responsif
            this.Resize += (s, ev) => RepositionFooter();
            RepositionFooter();

            LoadPelanggan();
            LoadLapangan();
            AmbilHargaLapangan();
        }

        /// <summary>Posisikan tombol Simpan di kanan footer.</summary>
        private void RepositionFooter()
        {
            int w = panelFooter.Width;
            guna2Button2.Location = new Point(w - guna2Button2.Width - 20, 13);
        }

        // ─────────────────────────────────────────────
        //  LOAD DATA
        // ─────────────────────────────────────────────

        void LoadPelanggan()
        {
            DB.CRUD("SELECT * FROM tpengguna");
            cbPelanggan.DataSource    = DB.DS.Tables[0];
            cbPelanggan.DisplayMember = "nama";
            cbPelanggan.ValueMember   = "id_pengguna";
        }

        void LoadLapangan()
        {
            DB.CRUD("SELECT * FROM tlapangan");
            cbLapangan.DataSource    = DB.DS.Tables[0];
            cbLapangan.DisplayMember = "nama_lapangan";
            cbLapangan.ValueMember   = "id_lapangan";
        }

        void AmbilHargaLapangan()
        {
            if (cbLapangan.SelectedValue == null) return;
            DB.CRUD($"SELECT harga_perjam FROM tlapangan WHERE id_lapangan='{cbLapangan.SelectedValue}'");
            if (DB.DS.Tables[0].Rows.Count > 0)
                hargaLapangan = Convert.ToInt32(DB.DS.Tables[0].Rows[0]["harga_perjam"]);
        }

        // ─────────────────────────────────────────────
        //  KALKULASI
        // ─────────────────────────────────────────────

        void HitungTotal()
        {
            if (hargaLapangan != 0 && txtDurasi.Text != "")
            {
                int durasi;
                if (int.TryParse(txtDurasi.Text, out durasi))
                    txtTotal.Text = "Rp " + (hargaLapangan * durasi).ToString("N0");
            }
        }

        bool CekBentrok()
        {
            if (txtDurasi.Text == "" || cbLapangan.SelectedValue == null) return false;

            int idLapangan    = Convert.ToInt32(cbLapangan.SelectedValue);
            string tgl        = dtTanggal.Value.ToString("yyyy-MM-dd");
            string jamMulai   = dtMulai.Value.ToString("HH:mm:ss");
            int durasi        = Convert.ToInt32(txtDurasi.Text);
            DateTime selesai  = dtMulai.Value.AddHours(durasi);
            string jamSelesai = selesai.ToString("HH:mm:ss");

            DB.CRUD("SELECT * FROM tpemesanan " +
                    "WHERE id_lapangan = " + idLapangan +
                    " AND tgl_pemesanan = '" + tgl + "'" +
                    " AND (waktu_mulai < '" + jamSelesai + "'" +
                    " AND waktu_selesai > '" + jamMulai + "')");

            return DB.DS.Tables[0].Rows.Count > 0;
        }

        // ─────────────────────────────────────────────
        //  EVENTS
        // ─────────────────────────────────────────────

        private void txtDurasi_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDurasi.Text))
            {
                txtTotal.Text   = "";
                txtSelesai.Text = "";
                return;
            }

            int durasi;
            if (!int.TryParse(txtDurasi.Text, out durasi))
            {
                txtTotal.Text   = "";
                txtSelesai.Text = "";
                return;
            }

            DateTime selesai = dtMulai.Value.AddHours(durasi);
            txtSelesai.Text  = selesai.ToString("HH:mm");
            HitungTotal();
        }

        private void cbLapangan_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbLapangan.SelectedValue == null) return;
            DB.CRUD($"SELECT harga_perjam FROM tlapangan WHERE id_lapangan='{cbLapangan.SelectedValue}'");
            if (DB.DS.Tables[0].Rows.Count > 0)
            {
                hargaLapangan = Convert.ToInt32(DB.DS.Tables[0].Rows[0]["harga_perjam"]);
                HitungTotal();
            }
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            // Validasi
            if (cbPelanggan.SelectedValue == null || cbLapangan.SelectedValue == null ||
                string.IsNullOrWhiteSpace(txtDurasi.Text) || string.IsNullOrWhiteSpace(txtTotal.Text))
            {
                MessageBox.Show("Mohon lengkapi semua data booking.", "Validasi Gagal",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int durasi;
            if (!int.TryParse(txtDurasi.Text, out durasi))
            {
                MessageBox.Show("Durasi harus berupa angka.", "Validasi Gagal",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (CekBentrok())
            {
                MessageBox.Show("Jadwal bentrok dengan booking yang sudah ada.\nSilakan pilih waktu lain.",
                    "Jadwal Bentrok", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string id_pelanggan = cbPelanggan.SelectedValue.ToString();
            string id_lapangan  = cbLapangan.SelectedValue.ToString();
            string tgl          = dtTanggal.Value.ToString("yyyy-MM-dd");
            string jam_mulai    = dtMulai.Value.ToString("HH:mm:ss");
            // Ambil nilai numerik dari txtTotal (hapus "Rp " dan titik)
            string totalBersih  = txtTotal.Text.Replace("Rp ", "").Replace(".", "").Replace(",", "").Trim();
            DateTime selesai    = dtMulai.Value.AddHours(durasi);
            string jam_selesai  = selesai.ToString("HH:mm:ss");

            this.Cursor = Cursors.WaitCursor;
            try
            {
                DB.CRUD($"INSERT INTO tpemesanan " +
                        $"(id_pengguna, id_lapangan, tgl_pemesanan, waktu_mulai, waktu_selesai, durasi, total_harga, status) VALUES " +
                        $"('{id_pelanggan}', '{id_lapangan}', '{tgl}', '{jam_mulai}', '{jam_selesai}', '{durasi}', '{totalBersih}', 'booking')");

                MessageBox.Show("Booking berhasil disimpan!", "Sukses",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan booking: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void JamMulai_Tick(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDurasi.Text))
                dtMulai.Value = DateTime.Now;
            else
                JamMulai.Stop();
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
