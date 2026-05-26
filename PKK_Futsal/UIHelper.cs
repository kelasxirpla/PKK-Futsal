using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace PKK_Futsal
{
    /// <summary>
    /// Kumpulan method reusable untuk styling komponen UI secara konsisten di seluruh aplikasi.
    /// </summary>
    public static class UIHelper
    {
        // ─────────────────────────────────────────────
        //  FORM
        // ─────────────────────────────────────────────

        /// <summary>Terapkan default style ke Form.</summary>
        public static void ApplyFormDefaults(Form form)
        {
            form.Font      = UITheme.FontLabel;
            form.BackColor = UITheme.BgPage;
            form.StartPosition = FormStartPosition.CenterScreen;
        }

        // ─────────────────────────────────────────────
        //  TOMBOL
        // ─────────────────────────────────────────────

        /// <summary>Tombol primer — Simpan, Tambah, Masuk.</summary>
        public static void ApplyButtonPrimary(Button btn)
        {
            btn.BackColor = UITheme.Primary;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = UITheme.PrimaryHover;
            btn.Font   = UITheme.FontButton;
            btn.Height = UITheme.ButtonHeight;
            btn.Cursor = Cursors.Hand;
        }

        /// <summary>Tombol bahaya — Hapus.</summary>
        public static void ApplyButtonDanger(Button btn)
        {
            btn.BackColor = UITheme.Danger;
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(183, 28, 28);
            btn.Font   = UITheme.FontButton;
            btn.Height = UITheme.ButtonHeight;
            btn.Cursor = Cursors.Hand;
        }

        /// <summary>Tombol sekunder — Batal, Edit, Refresh.</summary>
        public static void ApplyButtonSecondary(Button btn)
        {
            btn.BackColor = UITheme.BgCard;
            btn.ForeColor = UITheme.Primary;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize     = 1;
            btn.FlatAppearance.BorderColor    = UITheme.Primary;
            btn.FlatAppearance.MouseOverBackColor = UITheme.PrimaryLight;
            btn.Font   = UITheme.FontButton;
            btn.Height = UITheme.ButtonHeight;
            btn.Cursor = Cursors.Hand;
        }

        // ─────────────────────────────────────────────
        //  INPUT
        // ─────────────────────────────────────────────

        /// <summary>Terapkan style ke TextBox standar WinForms.</summary>
        public static void ApplyInputStyle(TextBox txt)
        {
            txt.BorderStyle = BorderStyle.FixedSingle;
            txt.BackColor   = UITheme.BgInput;
            txt.ForeColor   = UITheme.TextPrimary;
            txt.Font        = UITheme.FontInput;
            txt.Height      = UITheme.InputHeight;
        }

        /// <summary>Terapkan style ke Guna2TextBox.</summary>
        public static void ApplyGunaInputStyle(Guna.UI2.WinForms.Guna2TextBox txt)
        {
            txt.FillColor                    = UITheme.BgInput;
            txt.ForeColor                    = UITheme.TextPrimary;
            txt.Font                         = UITheme.FontInput;
            txt.BorderColor                  = UITheme.BorderLight;
            txt.FocusedState.BorderColor     = UITheme.BorderFocus;
            txt.HoverState.BorderColor       = UITheme.Primary;
            txt.PlaceholderForeColor         = UITheme.TextMuted;
            txt.BorderRadius                 = UITheme.BorderRadius;
        }

        /// <summary>Terapkan style ke Guna2Button primer.</summary>
        public static void ApplyGunaButtonPrimary(Guna.UI2.WinForms.Guna2Button btn)
        {
            btn.FillColor                    = UITheme.Primary;
            btn.ForeColor                    = Color.White;
            btn.Font                         = UITheme.FontButton;
            btn.BorderRadius                 = UITheme.BorderRadius;
            btn.HoverState.FillColor         = UITheme.PrimaryHover;
            btn.Cursor                       = Cursors.Hand;
        }

        /// <summary>Terapkan style ke Guna2Button bahaya (hapus).</summary>
        public static void ApplyGunaButtonDanger(Guna.UI2.WinForms.Guna2Button btn)
        {
            btn.FillColor                    = UITheme.Danger;
            btn.ForeColor                    = Color.White;
            btn.Font                         = UITheme.FontButton;
            btn.BorderRadius                 = UITheme.BorderRadius;
            btn.HoverState.FillColor         = Color.FromArgb(183, 28, 28);
            btn.Cursor                       = Cursors.Hand;
        }

        /// <summary>Terapkan style ke Guna2Button sekunder.</summary>
        public static void ApplyGunaButtonSecondary(Guna.UI2.WinForms.Guna2Button btn)
        {
            btn.FillColor                    = UITheme.BgCard;
            btn.ForeColor                    = UITheme.Primary;
            btn.Font                         = UITheme.FontButton;
            btn.BorderRadius                 = UITheme.BorderRadius;
            btn.BorderColor                  = UITheme.Primary;
            btn.HoverState.FillColor         = UITheme.PrimaryLight;
            btn.Cursor                       = Cursors.Hand;
        }

        // ─────────────────────────────────────────────
        //  LABEL
        // ─────────────────────────────────────────────

        /// <summary>Terapkan style ke Label.</summary>
        public static void ApplyLabelStyle(Label lbl, bool isBold = false)
        {
            lbl.Font      = isBold ? UITheme.FontLabelBold : UITheme.FontLabel;
            lbl.ForeColor = UITheme.TextSecondary;
        }

        // ─────────────────────────────────────────────
        //  DATAGRIDVIEW
        // ─────────────────────────────────────────────

        /// <summary>Terapkan style konsisten ke DataGridView / Guna2DataGridView.</summary>
        public static void ApplyGridStyle(DataGridView dgv)
        {
            dgv.EnableHeadersVisualStyles = false;
            dgv.BorderStyle               = BorderStyle.None;
            dgv.BackgroundColor           = UITheme.BgCard;
            dgv.GridColor                 = UITheme.GridBorder;
            dgv.CellBorderStyle           = DataGridViewCellBorderStyle.SingleHorizontal;

            // Header
            dgv.ColumnHeadersDefaultCellStyle.BackColor          = UITheme.GridHeader;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor          = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font               = UITheme.FontGridHeader;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = UITheme.GridHeader;
            dgv.ColumnHeadersDefaultCellStyle.Alignment          = DataGridViewContentAlignment.MiddleLeft;
            dgv.ColumnHeadersDefaultCellStyle.Padding            = new Padding(8, 0, 0, 0);
            dgv.ColumnHeadersHeight                              = UITheme.GridHeaderHeight;
            dgv.ColumnHeadersBorderStyle                         = DataGridViewHeaderBorderStyle.None;

            // Baris data
            dgv.DefaultCellStyle.Font                = UITheme.FontGrid;
            dgv.DefaultCellStyle.ForeColor           = UITheme.TextPrimary;
            dgv.DefaultCellStyle.BackColor           = UITheme.GridRowNormal;
            dgv.DefaultCellStyle.SelectionBackColor  = UITheme.GridRowSelect;
            dgv.DefaultCellStyle.SelectionForeColor  = UITheme.TextPrimary;
            dgv.DefaultCellStyle.Padding             = new Padding(8, 0, 4, 0);

            // Zebra striping
            dgv.AlternatingRowsDefaultCellStyle.BackColor           = UITheme.GridRowAlt;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor  = UITheme.GridRowSelect;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor  = UITheme.TextPrimary;

            // Ukuran & interaksi
            dgv.RowTemplate.Height    = UITheme.GridRowHeight;
            dgv.RowHeadersVisible     = false;
            dgv.SelectionMode         = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect           = false;
            dgv.ReadOnly              = true;
            dgv.AllowUserToAddRows    = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AutoSizeColumnsMode   = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.Dock                  = DockStyle.Fill;
        }

        // ─────────────────────────────────────────────
        //  IKON UNTUK KOLOM IMAGE DI DATAGRIDVIEW
        // ─────────────────────────────────────────────

        /// <summary>
        /// Buat gambar ikon pensil (edit) dengan GDI+.
        /// Tidak perlu file gambar eksternal.
        /// </summary>
        public static Bitmap BuatIkonEdit(int ukuran = 20)
        {
            var bmp = new Bitmap(ukuran, ukuran);
            using (var g = System.Drawing.Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Warna pensil — oranye/kuning
                var warnaBody  = Color.FromArgb(255, 165, 0);   // oranye
                var warnaTip   = Color.FromArgb(80, 60, 40);    // coklat gelap (ujung)
                var warnaKaret = Color.FromArgb(255, 150, 150);  // merah muda (karet)
                var warnaLogam = Color.FromArgb(200, 200, 210);  // abu (logam)

                // Gambar badan pensil (diagonal)
                var pts = new System.Drawing.PointF[]
                {
                    new System.Drawing.PointF(ukuran * 0.15f, ukuran * 0.85f),
                    new System.Drawing.PointF(ukuran * 0.25f, ukuran * 0.95f),
                    new System.Drawing.PointF(ukuran * 0.95f, ukuran * 0.25f),
                    new System.Drawing.PointF(ukuran * 0.85f, ukuran * 0.15f),
                };
                using (var brush = new System.Drawing.SolidBrush(warnaBody))
                    g.FillPolygon(brush, pts);

                // Ujung pensil (segitiga kecil)
                var ujung = new System.Drawing.PointF[]
                {
                    new System.Drawing.PointF(ukuran * 0.05f, ukuran * 0.95f),
                    new System.Drawing.PointF(ukuran * 0.15f, ukuran * 0.85f),
                    new System.Drawing.PointF(ukuran * 0.25f, ukuran * 0.95f),
                };
                using (var brush = new System.Drawing.SolidBrush(warnaTip))
                    g.FillPolygon(brush, ujung);

                // Karet di ujung atas
                var karet = new System.Drawing.PointF[]
                {
                    new System.Drawing.PointF(ukuran * 0.85f, ukuran * 0.15f),
                    new System.Drawing.PointF(ukuran * 0.95f, ukuran * 0.25f),
                    new System.Drawing.PointF(ukuran * 0.98f, ukuran * 0.10f),
                    new System.Drawing.PointF(ukuran * 0.90f, ukuran * 0.02f),
                };
                using (var brush = new System.Drawing.SolidBrush(warnaKaret))
                    g.FillPolygon(brush, karet);

                // Logam penghubung karet
                var logam = new System.Drawing.PointF[]
                {
                    new System.Drawing.PointF(ukuran * 0.82f, ukuran * 0.18f),
                    new System.Drawing.PointF(ukuran * 0.85f, ukuran * 0.15f),
                    new System.Drawing.PointF(ukuran * 0.90f, ukuran * 0.02f),
                    new System.Drawing.PointF(ukuran * 0.87f, ukuran * 0.00f),
                };
                using (var brush = new System.Drawing.SolidBrush(warnaLogam))
                    g.FillPolygon(brush, logam);
            }
            return bmp;
        }

        /// <summary>
        /// Buat gambar ikon tempat sampah (hapus) dengan GDI+.
        /// Tidak perlu file gambar eksternal.
        /// </summary>
        public static Bitmap BuatIkonHapus(int ukuran = 20)
        {
            var bmp = new Bitmap(ukuran, ukuran);
            using (var g = System.Drawing.Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // Warna merah untuk ikon hapus
                var warnaTong  = Color.FromArgb(211, 47, 47);   // merah
                var warnaTerang = Color.FromArgb(239, 83, 80);  // merah terang

                float m = ukuran / 20f; // skala

                // Tutup tempat sampah (trapesium atas)
                var tutup = new System.Drawing.PointF[]
                {
                    new System.Drawing.PointF(3*m, 4*m),
                    new System.Drawing.PointF(17*m, 4*m),
                    new System.Drawing.PointF(16*m, 6*m),
                    new System.Drawing.PointF(4*m, 6*m),
                };
                using (var brush = new System.Drawing.SolidBrush(warnaTerang))
                    g.FillPolygon(brush, tutup);

                // Gagang tutup (persegi kecil di tengah atas)
                using (var brush = new System.Drawing.SolidBrush(warnaTerang))
                    g.FillRectangle(brush, 7*m, 2*m, 6*m, 2*m);

                // Badan tempat sampah (trapesium bawah)
                var badan = new System.Drawing.PointF[]
                {
                    new System.Drawing.PointF(4*m, 6*m),
                    new System.Drawing.PointF(16*m, 6*m),
                    new System.Drawing.PointF(15*m, 18*m),
                    new System.Drawing.PointF(5*m, 18*m),
                };
                using (var brush = new System.Drawing.SolidBrush(warnaTong))
                    g.FillPolygon(brush, badan);

                // Garis-garis di badan (3 garis vertikal)
                using (var pen = new System.Drawing.Pen(Color.FromArgb(180, 255, 255, 255), 1.2f))
                {
                    g.DrawLine(pen, 8*m, 8*m, 7.5f*m, 16*m);
                    g.DrawLine(pen, 10*m, 8*m, 10*m, 16*m);
                    g.DrawLine(pen, 12*m, 8*m, 12.5f*m, 16*m);
                }
            }
            return bmp;
        }

        /// <summary>Ambil semua kontrol bertipe T secara rekursif dari container.</summary>
        public static IEnumerable<T> GetAllControls<T>(Control parent) where T : Control
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is T match) yield return match;
                foreach (var child in GetAllControls<T>(ctrl))
                    yield return child;
            }
        }

        /// <summary>Set cursor loading dan nonaktifkan tombol saat proses berjalan.</summary>
        public static void SetLoading(Form form, bool isLoading, Button primaryButton = null)
        {
            form.Cursor = isLoading ? Cursors.WaitCursor : Cursors.Default;
            if (primaryButton != null)
            {
                primaryButton.Enabled = !isLoading;
                primaryButton.Text    = isLoading
                    ? "Memproses..."
                    : (primaryButton.Tag?.ToString() ?? primaryButton.Text);
            }
        }

        /// <summary>
        /// Tampilkan toast notification singkat di pojok kanan bawah form.
        /// </summary>
        public static void ShowToast(Form parent, string message, bool isSuccess = true)
        {
            var toast = new Label
            {
                Text      = (isSuccess ? "✔  " : "✖  ") + message,
                AutoSize  = false,
                Size      = new Size(320, 44),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = isSuccess ? UITheme.Success : UITheme.Danger,
                ForeColor = Color.White,
                Font      = UITheme.FontLabelBold,
                Padding   = new Padding(12, 0, 0, 0)
            };
            toast.Location = new Point(
                parent.ClientSize.Width  - toast.Width  - 16,
                parent.ClientSize.Height - toast.Height - 16);
            parent.Controls.Add(toast);
            toast.BringToFront();

            var timer = new Timer { Interval = 2500 };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                if (parent.Controls.Contains(toast))
                    parent.Controls.Remove(toast);
                toast.Dispose();
                timer.Dispose();
            };
            timer.Start();
        }
    }
}
