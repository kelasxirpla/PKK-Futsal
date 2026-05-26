using System;
using System.Drawing;
using System.Windows.Forms;

namespace PKK_Futsal
{
    public partial class FRegist : Form
    {
        public FRegist()
        {
            InitializeComponent();
        }

        public string kondisi = "simpan";
        public string id      = "";

        private void FRegist_Load(object sender, EventArgs e)
        {
            this.Font = UITheme.FontLabel;

            bool isEdit = kondisi == "ubah";

            // Update header sesuai mode
            lblHeader.Text    = isEdit ? "👤  Edit Petugas" : "👤  Tambah Petugas";
            lblSubHeader.Text = isEdit
                ? "Perbarui informasi petugas"
                : "Isi semua informasi petugas baru";

            // Input style
            UIHelper.ApplyGunaInputStyle(txtnama);
            txtnama.PlaceholderText = "Nama lengkap petugas";

            UIHelper.ApplyGunaInputStyle(txtalamat);
            txtalamat.PlaceholderText = "Alamat lengkap";

            UIHelper.ApplyGunaInputStyle(txttlpn);
            txttlpn.PlaceholderText = "08xxxxxxxxxx";

            UIHelper.ApplyGunaInputStyle(txtuser);
            txtuser.PlaceholderText = "Username login";

            UIHelper.ApplyGunaInputStyle(txtpass);
            txtpass.PlaceholderText = "Password petugas";
            txtpass.PasswordChar    = '●';

            // Tombol Simpan — teks sesuai mode
            guna2Button2.Text = isEdit ? "💾  Simpan Perubahan" : "💾  Simpan";

            // Posisi tombol Simpan responsif di footer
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
            if (string.IsNullOrWhiteSpace(txtnama.Text)   ||
                string.IsNullOrWhiteSpace(txtalamat.Text) ||
                string.IsNullOrWhiteSpace(txttlpn.Text)   ||
                string.IsNullOrWhiteSpace(txtuser.Text)   ||
                string.IsNullOrWhiteSpace(txtpass.Text)   ||
                cmbk1.SelectedItem == null)
            {
                MessageBox.Show("Mohon lengkapi semua data yang diperlukan.",
                    "Validasi Gagal", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            this.Cursor = Cursors.WaitCursor;
            try
            {
                if (kondisi == "simpan")
                {
                    DB.CRUD($"INSERT INTO tpetugas (nama, alamat, telepon, username, password, hak) " +
                            $"VALUES ('{txtnama.Text}', '{txtalamat.Text}', '{txttlpn.Text}', " +
                            $"'{txtuser.Text}', '{txtpass.Text}', '{cmbk1.SelectedItem}')");
                }
                else if (kondisi == "ubah")
                {
                    DB.CRUD($"UPDATE tpetugas SET nama = '{txtnama.Text}', alamat = '{txtalamat.Text}', " +
                            $"telepon = '{txttlpn.Text}', username = '{txtuser.Text}', " +
                            $"password = '{txtpass.Text}', hak = '{cmbk1.SelectedItem}' " +
                            $"WHERE id_petugas = '{id}'");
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

        // Event handlers yang dibutuhkan Designer
        private void guna2ComboBox1_DropDown(object sender, EventArgs e) { }
        private void cmbk1_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txtnama_TextChanged(object sender, EventArgs e) { }
        private void txtalamat_TextChanged(object sender, EventArgs e) { }
        private void txttlpn_TextChanged(object sender, EventArgs e) { }
        private void txtuser_TextChanged(object sender, EventArgs e) { }
        private void txtpass_TextChanged(object sender, EventArgs e) { }
        private void guna2Panel1_Paint(object sender, PaintEventArgs e) { }
        private void guna2Panel2_Paint(object sender, PaintEventArgs e) { }
        private void guna2Panel3_Paint(object sender, PaintEventArgs e) { }
        private void guna2Panel4_Paint(object sender, PaintEventArgs e) { }
        private void guna2Panel5_Paint(object sender, PaintEventArgs e) { }
        private void guna2Panel6_Paint(object sender, PaintEventArgs e) { }
        private void atas_Click(object sender, EventArgs e) { }
        private void bawah_Click(object sender, EventArgs e) { }
    }
}
