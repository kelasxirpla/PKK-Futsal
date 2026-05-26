using System;
using System.Drawing;
using System.Windows.Forms;

namespace PKK_Futsal
{
    public partial class Modalpgna : Form
    {
        public Modalpgna()
        {
            InitializeComponent();
        }

        public string kondisi = "simpan";
        public string id      = "";

        private void Modalpgna_Load(object sender, EventArgs e)
        {
            this.Font = UITheme.FontLabel;

            bool isEdit = kondisi == "ubah";

            // Update header sesuai mode
            lblHeader.Text    = isEdit ? "👥  Edit Pengguna" : "👥  Tambah Pengguna";
            lblSubHeader.Text = isEdit
                ? "Perbarui informasi pengguna"
                : "Isi informasi pengguna baru";

            // Input style
            UIHelper.ApplyGunaInputStyle(txtnama);
            txtnama.PlaceholderText = "Nama lengkap pengguna";

            UIHelper.ApplyGunaInputStyle(txttlpn);
            txttlpn.PlaceholderText = "08xxxxxxxxxx";

            // Tombol Simpan — teks sesuai mode
            guna2Button2.Text = isEdit ? "💾  Simpan Perubahan" : "💾  Simpan";

            // Posisi tombol Simpan responsif
            this.Resize += (s, ev) => RepositionFooter();
            RepositionFooter();
        }

        private void RepositionFooter()
        {
            int w = panelFooter.Width;
            guna2Button2.Location = new Point(w - guna2Button2.Width - 20, 13);
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtnama.Text) ||
                string.IsNullOrWhiteSpace(txttlpn.Text))
            {
                MessageBox.Show(
                    "Mohon lengkapi semua data:\n• Nama tidak boleh kosong\n• Nomor telepon tidak boleh kosong",
                    "Validasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.Cursor = Cursors.WaitCursor;
            try
            {
                if (kondisi == "simpan")
                {
                    DB.CRUD($"INSERT INTO `tpengguna` (`id_pengguna`, `nama`, `telepon`) " +
                            $"VALUES (NULL, '{txtnama.Text}', '{txttlpn.Text}')");
                }
                else
                {
                    DB.CRUD($"UPDATE tpengguna SET nama = '{txtnama.Text}', " +
                            $"telepon = '{txttlpn.Text}' WHERE id_pengguna = '{id}'");
                }

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menyimpan data: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                this.Cursor = Cursors.Default;
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e) { this.Close(); }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e) { }
        private void guna2Panel2_Paint(object sender, PaintEventArgs e) { }
        private void atas_Click(object sender, EventArgs e) { }
        private void bawah_Click(object sender, EventArgs e) { }
    }
}
