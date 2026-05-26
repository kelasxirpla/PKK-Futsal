
namespace PKK_Futsal
{
    partial class FLapangan
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            // Header
            this.panelHeader    = new Guna.UI2.WinForms.Guna2Panel();
            this.lblHeader      = new System.Windows.Forms.Label();
            this.lblSubHeader   = new System.Windows.Forms.Label();

            // Body
            this.panelBody      = new System.Windows.Forms.Panel();

            // Kolom kiri — field teks
            this.lblNama        = new System.Windows.Forms.Label();
            this.guna2Panel1    = new Guna.UI2.WinForms.Guna2Panel();
            this.txtnama        = new Guna.UI2.WinForms.Guna2TextBox();

            this.lblJenis       = new System.Windows.Forms.Label();
            this.guna2Panel2    = new Guna.UI2.WinForms.Guna2Panel();
            this.cmbJenis       = new Guna.UI2.WinForms.Guna2ComboBox();

            this.lblHarga       = new System.Windows.Forms.Label();
            this.guna2Panel3    = new Guna.UI2.WinForms.Guna2Panel();
            this.txthrg         = new Guna.UI2.WinForms.Guna2TextBox();

            // Kolom kanan — gambar
            this.lblGambar      = new System.Windows.Forms.Label();
            this.picPreview     = new System.Windows.Forms.PictureBox();
            this.btnPilihGambar = new Guna.UI2.WinForms.Guna2Button();

            // Footer
            this.panelFooter    = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Button1   = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button2   = new Guna.UI2.WinForms.Guna2Button();

            // Legacy labels (dipertahankan agar tidak break kode lama)
            this.atas  = new System.Windows.Forms.Label();
            this.bawah = new System.Windows.Forms.Label();

            this.panelHeader.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            this.guna2Panel2.SuspendLayout();
            this.guna2Panel3.SuspendLayout();
            this.panelFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).BeginInit();
            this.SuspendLayout();

            // ─────────────────────────────────────────────────
            //  HEADER — biru gelap
            // ─────────────────────────────────────────────────
            this.panelHeader.FillColor = System.Drawing.Color.FromArgb(25, 65, 130);
            this.panelHeader.Dock      = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height    = 70;
            this.panelHeader.Name      = "panelHeader";
            this.panelHeader.TabIndex  = 0;
            this.panelHeader.Controls.Add(this.lblHeader);
            this.panelHeader.Controls.Add(this.lblSubHeader);

            this.lblHeader.Text      = "🏟  Data Lapangan";
            this.lblHeader.Font      = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.AutoSize  = true;
            this.lblHeader.Location  = new System.Drawing.Point(20, 12);
            this.lblHeader.Name      = "lblHeader";
            this.lblHeader.BackColor = System.Drawing.Color.Transparent;

            this.lblSubHeader.Text      = "Isi informasi lapangan futsal";
            this.lblSubHeader.Font      = new System.Drawing.Font("Segoe UI", 9f);
            this.lblSubHeader.ForeColor = System.Drawing.Color.FromArgb(180, 210, 255);
            this.lblSubHeader.AutoSize  = true;
            this.lblSubHeader.Location  = new System.Drawing.Point(20, 40);
            this.lblSubHeader.Name      = "lblSubHeader";
            this.lblSubHeader.BackColor = System.Drawing.Color.Transparent;

            // ─────────────────────────────────────────────────
            //  BODY — abu-abu terang, layout 2 kolom
            //  Kiri (x=20): Nama, Jenis, Harga
            //  Kanan (x=350): Preview gambar + tombol pilih
            // ─────────────────────────────────────────────────
            this.panelBody.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.panelBody.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Name      = "panelBody";
            this.panelBody.TabIndex  = 1;
            this.panelBody.Controls.AddRange(new System.Windows.Forms.Control[] {
                // Kolom kiri
                this.lblNama,  this.guna2Panel1,
                this.lblJenis, this.guna2Panel2,
                this.lblHarga, this.guna2Panel3,
                // Kolom kanan
                this.lblGambar, this.picPreview, this.btnPilihGambar,
                // Legacy
                this.atas, this.bawah
            });

            var fntLbl = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            var clrLbl = System.Drawing.Color.FromArgb(100, 110, 130);

            // ── Nama Lapangan (kiri, y=20) ────────────────────
            this.lblNama.Text      = "Nama Lapangan";
            this.lblNama.Font      = fntLbl;
            this.lblNama.ForeColor = clrLbl;
            this.lblNama.AutoSize  = true;
            this.lblNama.Location  = new System.Drawing.Point(20, 20);
            this.lblNama.Name      = "lblNama";

            this.guna2Panel1.FillColor    = System.Drawing.Color.White;
            this.guna2Panel1.BorderRadius = 6;
            this.guna2Panel1.Location     = new System.Drawing.Point(20, 38);
            this.guna2Panel1.Size         = new System.Drawing.Size(300, 42);
            this.guna2Panel1.Name         = "guna2Panel1";
            this.guna2Panel1.TabIndex     = 0;
            this.guna2Panel1.Controls.Add(this.txtnama);

            this.txtnama.Cursor      = System.Windows.Forms.Cursors.IBeam;
            this.txtnama.DefaultText = "";
            this.txtnama.FocusedState.BorderColor = System.Drawing.Color.FromArgb(25, 65, 130);
            this.txtnama.HoverState.BorderColor   = System.Drawing.Color.FromArgb(25, 65, 130);
            this.txtnama.Font             = new System.Drawing.Font("Segoe UI", 9.5f);
            this.txtnama.PlaceholderText  = "Contoh: Lapangan A";
            this.txtnama.PlaceholderForeColor = System.Drawing.Color.FromArgb(160, 170, 185);
            this.txtnama.SelectedText     = "";
            this.txtnama.Location         = new System.Drawing.Point(8, 7);
            this.txtnama.Size             = new System.Drawing.Size(284, 28);
            this.txtnama.Name             = "txtnama";
            this.txtnama.TabIndex         = 0;
            this.txtnama.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
            this.txtnama.DisabledState.FillColor   = System.Drawing.Color.FromArgb(226, 226, 226);
            this.txtnama.DisabledState.ForeColor   = System.Drawing.Color.FromArgb(138, 138, 138);

            // ── Jenis Lapangan (kiri, y=96) ───────────────────
            this.lblJenis.Text      = "Jenis Lapangan";
            this.lblJenis.Font      = fntLbl;
            this.lblJenis.ForeColor = clrLbl;
            this.lblJenis.AutoSize  = true;
            this.lblJenis.Location  = new System.Drawing.Point(20, 96);
            this.lblJenis.Name      = "lblJenis";

            this.guna2Panel2.FillColor    = System.Drawing.Color.White;
            this.guna2Panel2.BorderRadius = 6;
            this.guna2Panel2.Location     = new System.Drawing.Point(20, 114);
            this.guna2Panel2.Size         = new System.Drawing.Size(300, 42);
            this.guna2Panel2.Name         = "guna2Panel2";
            this.guna2Panel2.TabIndex     = 1;
            this.guna2Panel2.Controls.Add(this.cmbJenis);

            // ComboBox jenis lapangan — isi sesuai nilai ENUM di database
            this.cmbJenis.BackColor       = System.Drawing.Color.Transparent;
            this.cmbJenis.DrawMode        = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbJenis.DropDownStyle   = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbJenis.FocusedColor    = System.Drawing.Color.FromArgb(25, 65, 130);
            this.cmbJenis.FocusedState.BorderColor = System.Drawing.Color.FromArgb(25, 65, 130);
            this.cmbJenis.Font            = new System.Drawing.Font("Segoe UI", 9.5f);
            this.cmbJenis.ForeColor       = System.Drawing.Color.FromArgb(30, 30, 40);
            this.cmbJenis.ItemHeight      = 28;
            // Nilai sesuai ENUM di database: rumput_sintetis, vinly, taraflex
            this.cmbJenis.Items.AddRange(new object[] {
                "rumput_sintetis",
                "vinly",
                "taraflex"
            });
            this.cmbJenis.Location        = new System.Drawing.Point(8, 5);
            this.cmbJenis.Size            = new System.Drawing.Size(284, 34);
            this.cmbJenis.Name            = "cmbJenis";
            this.cmbJenis.TabIndex        = 0;
            this.cmbJenis.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.cmbJenis.DisabledState.FillColor   = System.Drawing.Color.FromArgb(169, 169, 169);
            this.cmbJenis.DisabledState.ForeColor   = System.Drawing.Color.FromArgb(141, 141, 141);

            // ── Harga Per Jam (kiri, y=172) ───────────────────
            this.lblHarga.Text      = "Harga Per Jam (Rp)";
            this.lblHarga.Font      = fntLbl;
            this.lblHarga.ForeColor = clrLbl;
            this.lblHarga.AutoSize  = true;
            this.lblHarga.Location  = new System.Drawing.Point(20, 172);
            this.lblHarga.Name      = "lblHarga";

            this.guna2Panel3.FillColor    = System.Drawing.Color.White;
            this.guna2Panel3.BorderRadius = 6;
            this.guna2Panel3.Location     = new System.Drawing.Point(20, 190);
            this.guna2Panel3.Size         = new System.Drawing.Size(300, 42);
            this.guna2Panel3.Name         = "guna2Panel3";
            this.guna2Panel3.TabIndex     = 2;
            this.guna2Panel3.Controls.Add(this.txthrg);

            this.txthrg.Cursor      = System.Windows.Forms.Cursors.IBeam;
            this.txthrg.DefaultText = "";
            this.txthrg.FocusedState.BorderColor = System.Drawing.Color.FromArgb(25, 65, 130);
            this.txthrg.HoverState.BorderColor   = System.Drawing.Color.FromArgb(25, 65, 130);
            this.txthrg.Font             = new System.Drawing.Font("Segoe UI", 9.5f);
            this.txthrg.PlaceholderText  = "Contoh: 100000";
            this.txthrg.PlaceholderForeColor = System.Drawing.Color.FromArgb(160, 170, 185);
            this.txthrg.SelectedText     = "";
            this.txthrg.Location         = new System.Drawing.Point(8, 7);
            this.txthrg.Size             = new System.Drawing.Size(284, 28);
            this.txthrg.Name             = "txthrg";
            this.txthrg.TabIndex         = 0;
            this.txthrg.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
            this.txthrg.DisabledState.FillColor   = System.Drawing.Color.FromArgb(226, 226, 226);
            this.txthrg.DisabledState.ForeColor   = System.Drawing.Color.FromArgb(138, 138, 138);

            // ── Gambar Lapangan (kanan, x=350) ────────────────
            this.lblGambar.Text      = "Foto Lapangan";
            this.lblGambar.Font      = fntLbl;
            this.lblGambar.ForeColor = clrLbl;
            this.lblGambar.AutoSize  = true;
            this.lblGambar.Location  = new System.Drawing.Point(350, 20);
            this.lblGambar.Name      = "lblGambar";

            // PictureBox preview — kotak abu-abu, klik untuk pilih gambar
            this.picPreview.BackColor  = System.Drawing.Color.FromArgb(220, 225, 235);
            this.picPreview.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.picPreview.Location   = new System.Drawing.Point(350, 38);
            this.picPreview.Size       = new System.Drawing.Size(200, 150);
            this.picPreview.SizeMode   = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPreview.Name       = "picPreview";
            this.picPreview.TabIndex   = 3;
            this.picPreview.TabStop    = false;
            this.picPreview.Cursor     = System.Windows.Forms.Cursors.Hand;
            this.picPreview.Click     += new System.EventHandler(this.picPreview_Click);

            // Tombol pilih gambar — di bawah preview
            this.btnPilihGambar.FillColor    = System.Drawing.Color.FromArgb(25, 65, 130);
            this.btnPilihGambar.ForeColor    = System.Drawing.Color.White;
            this.btnPilihGambar.Font         = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.btnPilihGambar.BorderRadius = 6;
            this.btnPilihGambar.Location     = new System.Drawing.Point(350, 196);
            this.btnPilihGambar.Size         = new System.Drawing.Size(200, 34);
            this.btnPilihGambar.Text         = "🖼  Pilih Foto";
            this.btnPilihGambar.Name         = "btnPilihGambar";
            this.btnPilihGambar.TabIndex     = 4;
            this.btnPilihGambar.Cursor       = System.Windows.Forms.Cursors.Hand;
            this.btnPilihGambar.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPilihGambar.DisabledState.FillColor   = System.Drawing.Color.FromArgb(169, 169, 169);
            this.btnPilihGambar.DisabledState.ForeColor   = System.Drawing.Color.FromArgb(141, 141, 141);
            this.btnPilihGambar.Click += new System.EventHandler(this.btnPilihGambar_Click);

            // ── Legacy labels (hidden) ────────────────────────
            this.atas.Text     = "";
            this.atas.AutoSize = true;
            this.atas.Location = new System.Drawing.Point(0, 0);
            this.atas.Name     = "atas";
            this.atas.Visible  = false;

            this.bawah.Text     = "";
            this.bawah.AutoSize = true;
            this.bawah.Location = new System.Drawing.Point(0, 0);
            this.bawah.Name     = "bawah";
            this.bawah.Visible  = false;

            // ─────────────────────────────────────────────────
            //  FOOTER — tombol Batal & Simpan
            // ─────────────────────────────────────────────────
            this.panelFooter.FillColor = System.Drawing.Color.White;
            this.panelFooter.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Height    = 60;
            this.panelFooter.Name      = "panelFooter";
            this.panelFooter.TabIndex  = 2;
            this.panelFooter.Controls.Add(this.guna2Button1);
            this.panelFooter.Controls.Add(this.guna2Button2);

            this.guna2Button1.FillColor    = System.Drawing.Color.White;
            this.guna2Button1.ForeColor    = System.Drawing.Color.FromArgb(25, 65, 130);
            this.guna2Button1.BorderColor  = System.Drawing.Color.FromArgb(25, 65, 130);
            this.guna2Button1.Font         = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.guna2Button1.BorderRadius = 6;
            this.guna2Button1.Location     = new System.Drawing.Point(20, 13);
            this.guna2Button1.Size         = new System.Drawing.Size(110, 34);
            this.guna2Button1.Text         = "✕  Batal";
            this.guna2Button1.Name         = "guna2Button1";
            this.guna2Button1.TabIndex     = 0;
            this.guna2Button1.Cursor       = System.Windows.Forms.Cursors.Hand;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor   = System.Drawing.Color.FromArgb(169, 169, 169);
            this.guna2Button1.DisabledState.ForeColor   = System.Drawing.Color.FromArgb(141, 141, 141);
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);

            this.guna2Button2.FillColor    = System.Drawing.Color.FromArgb(25, 65, 130);
            this.guna2Button2.ForeColor    = System.Drawing.Color.White;
            this.guna2Button2.Font         = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.guna2Button2.BorderRadius = 6;
            this.guna2Button2.Location     = new System.Drawing.Point(430, 13);
            this.guna2Button2.Size         = new System.Drawing.Size(130, 34);
            this.guna2Button2.Text         = "💾  Simpan";
            this.guna2Button2.Name         = "guna2Button2";
            this.guna2Button2.TabIndex     = 1;
            this.guna2Button2.Cursor       = System.Windows.Forms.Cursors.Hand;
            this.guna2Button2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.FillColor   = System.Drawing.Color.FromArgb(169, 169, 169);
            this.guna2Button2.DisabledState.ForeColor   = System.Drawing.Color.FromArgb(141, 141, 141);
            this.guna2Button2.Click += new System.EventHandler(this.guna2Button2_Click);

            // ─────────────────────────────────────────────────
            //  FORM — diperlebar karena ada kolom gambar
            // ─────────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(580, 390);  // lebih lebar dari sebelumnya
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox         = false;
            this.MinimizeBox         = false;
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterParent;
            this.BackColor           = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Text                = "Data Lapangan";
            this.Name                = "FLapangan";
            this.Controls.Add(this.panelBody);    // Fill — harus PERTAMA
            this.Controls.Add(this.panelFooter);  // Bottom
            this.Controls.Add(this.panelHeader);  // Top — harus TERAKHIR
            this.Load += new System.EventHandler(this.FLapangan_Load);

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel2.ResumeLayout(false);
            this.guna2Panel3.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picPreview)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        // Header
        private Guna.UI2.WinForms.Guna2Panel   panelHeader;
        private System.Windows.Forms.Label     lblHeader;
        private System.Windows.Forms.Label     lblSubHeader;

        // Body — kolom kiri
        private System.Windows.Forms.Panel     panelBody;
        private System.Windows.Forms.Label     lblNama;
        private Guna.UI2.WinForms.Guna2Panel   guna2Panel1;
        public  Guna.UI2.WinForms.Guna2TextBox txtnama;
        private System.Windows.Forms.Label     lblJenis;
        private Guna.UI2.WinForms.Guna2Panel   guna2Panel2;
        public  Guna.UI2.WinForms.Guna2ComboBox cmbJenis;
        private System.Windows.Forms.Label     lblHarga;
        private Guna.UI2.WinForms.Guna2Panel   guna2Panel3;
        public  Guna.UI2.WinForms.Guna2TextBox txthrg;

        // Body — kolom kanan (gambar)
        private System.Windows.Forms.Label          lblGambar;
        private System.Windows.Forms.PictureBox     picPreview;
        private Guna.UI2.WinForms.Guna2Button       btnPilihGambar;

        // Footer
        private Guna.UI2.WinForms.Guna2Panel   panelFooter;
        private Guna.UI2.WinForms.Guna2Button  guna2Button1;
        private Guna.UI2.WinForms.Guna2Button  guna2Button2;

        // Legacy (dipertahankan)
        public System.Windows.Forms.Label atas;
        public System.Windows.Forms.Label bawah;
    }
}
