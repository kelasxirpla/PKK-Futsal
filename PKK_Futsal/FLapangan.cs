using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace PKK_Futsal
{
    public partial class FLapangan : Form
    {
        public FLapangan()
        {
            InitializeComponent();
        }

        public string kondisi    = "simpan";
        public string id         = "";
        public int    IdLapangan { get; set; } = 0;

        // Menyimpan gambar yang dipilih user sebagai byte array
        // byte[] = kumpulan byte, cara C# menyimpan data biner seperti gambar
        private byte[] _gambarDipilih = null;

        private void FLapangan_Load(object sender, EventArgs e)
        {
            this.Font = UITheme.FontLabel;

            bool isEdit = IdLapangan != 0;
            lblHeader.Text    = isEdit ? "🏟  Edit Lapangan" : "🏟  Tambah Lapangan";
            lblSubHeader.Text = isEdit
                ? "Perbarui informasi lapangan futsal"
                : "Isi informasi lapangan futsal baru";

            UIHelper.ApplyGunaInputStyle(txtnama);
            txtnama.PlaceholderText = "Contoh: Lapangan A";

            // cmbJenis sudah diisi di Designer, tidak perlu ApplyGunaInputStyle
            // Jika mode edit, pilih item yang sesuai dengan data yang ada
            if (isEdit)
            {
                // Pilih item di ComboBox yang cocok dengan nilai dari database
                // Contoh: jika jenis = "vinly", maka item "vinly" akan terpilih
                // (nilai diset dari luar via cmbJenis.SelectedItem = jenis)
            }

            UIHelper.ApplyGunaInputStyle(txthrg);
            txthrg.PlaceholderText = "Contoh: 100000";

            guna2Button2.Text = isEdit ? "💾  Simpan Perubahan" : "💾  Simpan";

            // Jika mode edit, muat gambar yang sudah ada dari database
            if (isEdit)
                MuatGambarDariDatabase();

            this.Resize += (s, ev) => RepositionFooter();
            RepositionFooter();
        }

        // ─────────────────────────────────────────────
        //  MUAT GAMBAR DARI DATABASE (mode edit)
        // ─────────────────────────────────────────────
        private void MuatGambarDariDatabase()
        {
            try
            {
                DB.CRUD($"SELECT Gambar FROM tlapangan WHERE id_lapangan = {IdLapangan}");

                if (DB.DS.Tables[0].Rows.Count > 0)
                {
                    var row = DB.DS.Tables[0].Rows[0];

                    // Cek apakah kolom Gambar ada dan tidak kosong
                    if (row["Gambar"] != DBNull.Value)
                    {
                        _gambarDipilih = (byte[])row["Gambar"];

                        // Tampilkan gambar di PictureBox preview
                        TampilkanPreview(_gambarDipilih);
                    }
                }
            }
            catch { /* gambar belum ada — abaikan */ }
        }

        // ─────────────────────────────────────────────
        //  PILIH GAMBAR — klik area gambar atau tombol
        // ─────────────────────────────────────────────
        private void PilihGambar()
        {
            // OpenFileDialog = kotak dialog untuk memilih file
            using (var dialog = new OpenFileDialog())
            {
                dialog.Title  = "Pilih Gambar Lapangan";
                dialog.Filter = "File Gambar|*.jpg;*.jpeg;*.png;*.bmp";

                // Jika user klik OK (memilih file)
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    // Baca file gambar menjadi byte array
                    // File.ReadAllBytes = baca semua isi file sebagai byte
                    _gambarDipilih = File.ReadAllBytes(dialog.FileName);

                    // Tampilkan preview gambar yang dipilih
                    TampilkanPreview(_gambarDipilih);
                }
            }
        }

        // ─────────────────────────────────────────────
        //  TAMPILKAN PREVIEW GAMBAR
        // ─────────────────────────────────────────────
        private void TampilkanPreview(byte[] dataGambar)
        {
            try
            {
                // Ubah byte array menjadi Image menggunakan MemoryStream
                using (var ms = new MemoryStream(dataGambar))
                {
                    // Tampilkan di PictureBox yang ada di body form
                    picPreview.Image    = Image.FromStream(ms);
                    picPreview.SizeMode = PictureBoxSizeMode.Zoom;
                    picPreview.Visible  = true;
                }
            }
            catch
            {
                picPreview.Image = null;
            }
        }

        private void RepositionFooter()
        {
            int w = panelFooter.Width;
            // Tombol Simpan selalu di pojok kanan footer
            guna2Button2.Location = new System.Drawing.Point(w - guna2Button2.Width - 20, 13);
        }

        // ─────────────────────────────────────────────
        //  SIMPAN DATA + GAMBAR
        // ─────────────────────────────────────────────
        private void guna2Button2_Click(object sender, EventArgs e)
        {
            string nama  = txtnama.Text.Trim();
            // Ambil nilai jenis dari ComboBox — SelectedItem bisa null jika belum dipilih
            string jenis = cmbJenis.SelectedItem != null ? cmbJenis.SelectedItem.ToString() : "";
            string harga = txthrg.Text.Trim();

            if (string.IsNullOrWhiteSpace(nama) ||
                string.IsNullOrWhiteSpace(jenis) ||
                string.IsNullOrWhiteSpace(harga))
            {
                MessageBox.Show(
                    "Mohon lengkapi semua data:\n• Nama lapangan\n• Jenis lapangan\n• Harga per jam",
                    "Validasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.Cursor = Cursors.WaitCursor;
            try
            {
                if (IdLapangan == 0)
                {
                    // ── INSERT baru ───────────────────────────
                    if (_gambarDipilih != null)
                    {
                        // Simpan dengan gambar menggunakan parameterized query
                        // @gambar = placeholder untuk data biner (tidak bisa pakai string biasa)
                        DB.Koneksi.Open();
                        string sql = "INSERT INTO tlapangan (nama_lapangan, jenis_lapangan, harga_perjam, Gambar) " +
                                     "VALUES (@nama, @jenis, @harga, @gambar)";
                        var cmd = new MySqlCommand(sql, DB.Koneksi);
                        cmd.Parameters.AddWithValue("@nama",   nama);
                        cmd.Parameters.AddWithValue("@jenis",  jenis);
                        cmd.Parameters.AddWithValue("@harga",  harga);
                        cmd.Parameters.AddWithValue("@gambar", _gambarDipilih);
                        cmd.ExecuteNonQuery();
                        DB.Koneksi.Close();
                    }
                    else
                    {
                        // Simpan tanpa gambar
                        DB.CRUD($"INSERT INTO tlapangan (nama_lapangan, jenis_lapangan, harga_perjam) " +
                                $"VALUES ('{nama}', '{jenis}', '{harga}')");
                    }
                }
                else
                {
                    // ── UPDATE data yang sudah ada ────────────
                    if (_gambarDipilih != null)
                    {
                        // Update termasuk gambar baru
                        DB.Koneksi.Open();
                        string sql = "UPDATE tlapangan SET nama_lapangan=@nama, jenis_lapangan=@jenis, " +
                                     "harga_perjam=@harga, Gambar=@gambar WHERE id_lapangan=@id";
                        var cmd = new MySqlCommand(sql, DB.Koneksi);
                        cmd.Parameters.AddWithValue("@nama",   nama);
                        cmd.Parameters.AddWithValue("@jenis",  jenis);
                        cmd.Parameters.AddWithValue("@harga",  harga);
                        cmd.Parameters.AddWithValue("@gambar", _gambarDipilih);
                        cmd.Parameters.AddWithValue("@id",     IdLapangan);
                        cmd.ExecuteNonQuery();
                        DB.Koneksi.Close();
                    }
                    else
                    {
                        // Update tanpa mengubah gambar
                        DB.CRUD($"UPDATE tlapangan SET nama_lapangan = '{nama}', " +
                                $"jenis_lapangan = '{jenis}', harga_perjam = '{harga}' " +
                                $"WHERE id_lapangan = {IdLapangan}");
                    }
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                // Pastikan koneksi ditutup jika terjadi error
                if (DB.Koneksi.State == System.Data.ConnectionState.Open)
                    DB.Koneksi.Close();

                MessageBox.Show("Gagal menyimpan data: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Klik tombol pilih gambar
        private void btnPilihGambar_Click(object sender, EventArgs e)
        {
            PilihGambar();
        }

        // Klik langsung pada PictureBox preview juga bisa pilih gambar
        private void picPreview_Click(object sender, EventArgs e)
        {
            PilihGambar();
        }
    }
}
