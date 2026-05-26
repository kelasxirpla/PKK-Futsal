using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PKK_Futsal
{
    public partial class FLapang : Form
    {
        public FLapang()
        {
            InitializeComponent();
        }

        private void FLapang_Load(object sender, EventArgs e)
        {
            this.Font      = UITheme.FontLabel;
            this.BackColor = UITheme.BgPage;

            // ── Label judul ───────────────────────────────────
            label1.Font      = UITheme.FontTitle;
            label1.ForeColor = UITheme.TextPrimary;
            label1.Text      = "Data Lapangan";
            label1.Location  = new Point(28, 16);
            label1.AutoSize  = true;

            // ── Panel search ──────────────────────────────────
            guna2Panel1.FillColor = UITheme.BgCard;

            // Search icon + textbox sudah ada di guna2Panel1
            UIHelper.ApplyGunaInputStyle(txtSearch);
            txtSearch.PlaceholderText = "Cari nama / jenis lapangan...";
            txtSearch.Font            = UITheme.FontInput;

            // ── Tombol Tambah — pindah ke sebelah search ──────
            UIHelper.ApplyGunaButtonPrimary(guna2Button1);
            guna2Button1.Text         = "＋  Tambah Lapangan";
            guna2Button1.BorderRadius = UITheme.BorderRadius;
            guna2Button1.Size         = new Size(160, 34);

            // ── FlowLayout ────────────────────────────────────
            flowLayoutPanel1.BackColor = UITheme.BgPage;

            // ── Layout responsif ──────────────────────────────
            this.Resize += (s, ev) => DoLayout();
            DoLayout();

            tampildata();
        }

        private void DoLayout()
        {
            int w      = this.ClientSize.Width;
            int h      = this.ClientSize.Height;
            int padX   = 28;
            int gap    = 10;

            // Label judul — tetap di atas kiri
            label1.Location = new Point(padX, 16);

            // Baris toolbar: search panel (kiri) + tombol Tambah (kanan)
            int toolbarTop = label1.Bottom + 10;
            int toolbarH   = 44;
            int btnW       = 160;

            // Tombol Tambah — pojok kanan
            guna2Button1.Size     = new Size(btnW, 34);
            guna2Button1.Location = new Point(w - btnW - padX, toolbarTop + (toolbarH - 34) / 2);

            // Panel search — dari kiri sampai sebelum tombol Tambah
            int searchW = guna2Button1.Left - padX - gap;
            guna2Panel1.Location = new Point(padX, toolbarTop);
            guna2Panel1.Size     = new Size(searchW, toolbarH);

            // Sesuaikan posisi txtSearch di dalam panel
            txtSearch.Location = new Point(48, (toolbarH - 29) / 2);
            txtSearch.Size     = new Size(guna2Panel1.Width - 60, 29);

            // FlowLayout — di bawah toolbar, isi sisa area
            int flowTop = toolbarTop + toolbarH + gap;
            flowLayoutPanel1.Location = new Point(padX, flowTop);
            flowLayoutPanel1.Size     = new Size(w - padX * 2, h - flowTop - padX);
        }

        public void tampildata(string keyword = "")
        {
            this.Cursor = Cursors.WaitCursor;
            try
            {
                string query = keyword == ""
                    ? "SELECT * FROM tlapangan"
                    : $"SELECT * FROM tlapangan WHERE nama_lapangan LIKE '%{keyword}%' OR jenis_lapangan LIKE '%{keyword}%'";

                DB.CRUD(query);
                flowLayoutPanel1.Controls.Clear();

                foreach (DataRow row in DB.DS.Tables[0].Rows)
                {
                    lapangan uc = new lapangan();
                    uc.Width         = 190;
                    uc.Height        = 260;
                    uc.Margin        = new Padding(10);
                    uc.IdLapangan    = Convert.ToInt32(row["id_lapangan"]);
                    uc.NamaLapangan  = row["nama_lapangan"].ToString();
                    uc.JenisLapangan = row["jenis_lapangan"].ToString();
                    uc.Harga         = row["harga_perjam"].ToString();

                    // Kirim gambar BLOB ke UserControl
                    // Cek dulu apakah kolom Gambar ada dan tidak DBNull
                    if (row.Table.Columns.Contains("Gambar") && row["Gambar"] != DBNull.Value)
                        uc.GambarLapangan = (byte[])row["Gambar"];

                    uc.OnEdit   += EditLapangan;
                    uc.OnDelete += () => tampildata(txtSearch.Text);
                    flowLayoutPanel1.Controls.Add(uc);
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

        public void EditLapangan(int id, string nama, string jenis, string harga)
        {
            FLapangan modal = new FLapangan();
            modal.IdLapangan    = id;
            modal.txtnama.Text  = nama;
            // Set ComboBox ke nilai jenis yang sesuai
            modal.cmbJenis.SelectedItem = jenis;
            modal.txthrg.Text   = harga;
            modal.ShowDialog();
            tampildata(txtSearch.Text);
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            FLapangan modal = new FLapangan();
            modal.IdLapangan = 0;
            modal.ShowDialog();
            tampildata(txtSearch.Text);
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e) { }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            tampildata(txtSearch.Text);
        }
    }
}
