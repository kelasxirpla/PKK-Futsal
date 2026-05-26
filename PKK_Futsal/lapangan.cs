using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PKK_Futsal
{
    public partial class lapangan : UserControl
    {
        public lapangan()
        {
            InitializeComponent();
        }

        public int IdLapangan { get; set; }

        public string NamaLapangan
        {
            set { lblNama.Text = value; }
        }

        public string JenisLapangan
        {
            set { lbljenis.Text = value; }
        }

        public string Harga
        {
            set { lblHarga.Text = value; }
        }

        // ── Setter gambar dari BLOB (byte array dari database) ──
        // Cara pakai: uc.GambarLapangan = (byte[])row["Gambar"];
        public byte[] GambarLapangan
        {
            set
            {
                // Cek apakah data gambar ada dan tidak kosong
                if (value != null && value.Length > 0)
                {
                    try
                    {
                        // Ubah byte array menjadi Image menggunakan MemoryStream
                        // MemoryStream = tempat penyimpanan data di memori (bukan file)
                        using (var ms = new MemoryStream(value))
                        {
                            guna2PictureBox1.Image = Image.FromStream(ms);
                            guna2PictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
                        }
                    }
                    catch
                    {
                        // Jika gambar rusak atau format tidak dikenal, tampilkan kosong
                        guna2PictureBox1.Image = null;
                    }
                }
                else
                {
                    // Tidak ada gambar di database — kosongkan PictureBox
                    guna2PictureBox1.Image = null;
                }
            }
        }

        private void label2_Click(object sender, EventArgs e) { }

        private void lapangan_Load(object sender, EventArgs e) { }

        public event Action<int, string, string, string> OnEdit;
        public event Action OnDelete;

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            OnEdit?.Invoke(IdLapangan, lblNama.Text, lbljenis.Text, lblHarga.Text);
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Hapus data?", "Konfirmasi", MessageBoxButtons.YesNo);
            if (confirm == DialogResult.Yes)
            {
                DB.CRUD($"DELETE FROM tlapangan WHERE id_lapangan={IdLapangan}");
                OnDelete?.Invoke();
            }
        }
    }
}
