using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace PKK_Futsal
{
    public partial class FDatapetugas : Form
    {
        public FDatapetugas()
        {
            InitializeComponent();
        }

        private void FDatapetugas_Load(object sender, EventArgs e)
        {
            this.Font      = UITheme.FontLabel;
            this.BackColor = UITheme.BgPage;

            // Toolbar
            panelToolbar.FillColor = UITheme.BgCard;

            // Search box
            UIHelper.ApplyGunaInputStyle(guna2TextBox1);
            guna2TextBox1.PlaceholderText = "🔍  Cari nama petugas...";

            // Tombol Cari
            UIHelper.ApplyGunaButtonPrimary(guna2Button2);
            guna2Button2.Text         = "🔍  Cari";
            guna2Button2.BorderRadius = UITheme.BorderRadius;

            // Tombol Tambah
            UIHelper.ApplyGunaButtonPrimary(guna2Button1);
            guna2Button1.Text         = "＋  Tambah Petugas";
            guna2Button1.BorderRadius = UITheme.BorderRadius;

            // Grid style
            ApplyGridStyle();

            // Set ikon gambar ke kolom Edit (Column8) dan Hapus (Column9)
            // NullValue = gambar yang ditampilkan saat sel kosong (default untuk semua baris)
            Column8.DefaultCellStyle.NullValue = UIHelper.BuatIkonEdit(22);
            Column9.DefaultCellStyle.NullValue = UIHelper.BuatIkonHapus(22);
            Column8.Width = 36;
            Column9.Width = 36;

            // Posisi tombol responsif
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
            guna2DataGridView1.ColumnHeadersDefaultCellStyle.ForeColor          = System.Drawing.Color.White;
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
                DB.CRUD($"SELECT * FROM `tpetugas` WHERE nama LIKE '%{cariapa}%'");
                foreach (DataRow baris in DB.DS.Tables[0].Rows)
                {
                    guna2DataGridView1.Rows.Add(
                        "" + baris["id_petugas"],
                        "" + baris["nama"],
                        "" + baris["alamat"],
                        "" + baris["telepon"],
                        "" + baris["username"],
                        "" + baris["password"],
                        "" + baris["hak"]);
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
            FRegist input = new FRegist();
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

            if (col == 7) // Edit
            {
                FRegist edit = new FRegist();
                edit.atas.Text      = "Edit Data Petugas";
                edit.bawah.Text     = "Perbarui informasi petugas.";
                edit.id             = id;
                edit.txtnama.Text   = guna2DataGridView1.Rows[row].Cells[1].Value.ToString();
                edit.txtalamat.Text = guna2DataGridView1.Rows[row].Cells[2].Value.ToString();
                edit.txttlpn.Text   = guna2DataGridView1.Rows[row].Cells[3].Value.ToString();
                edit.txtuser.Text   = guna2DataGridView1.Rows[row].Cells[4].Value.ToString();
                edit.txtpass.Text   = guna2DataGridView1.Rows[row].Cells[5].Value.ToString();
                edit.cmbk1.SelectedItem = guna2DataGridView1.Rows[row].Cells[6].Value.ToString();
                edit.kondisi        = "ubah";
                DB.dr(this, edit);
                tampildata("");
            }

            if (col == 8) // Hapus
            {
                var ok = MessageBox.Show(
                    "Apakah Anda yakin ingin menghapus data petugas ini?\nData yang dihapus tidak dapat dikembalikan.",
                    "Konfirmasi Hapus", MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
                if (ok == DialogResult.Yes)
                {
                    try
                    {
                        DB.CRUD($"DELETE FROM tpetugas WHERE id_petugas = '{id}'");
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
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e) { }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            tampildata(guna2TextBox1.Text);
        }
    }
}
