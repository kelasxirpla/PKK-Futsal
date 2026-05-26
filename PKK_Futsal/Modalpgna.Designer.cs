namespace PKK_Futsal
{
    partial class Modalpgna
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.panelHeader  = new Guna.UI2.WinForms.Guna2Panel();
            this.lblHeader    = new System.Windows.Forms.Label();
            this.lblSubHeader = new System.Windows.Forms.Label();
            this.panelBody    = new System.Windows.Forms.Panel();
            this.lblNama      = new System.Windows.Forms.Label();
            this.guna2Panel1  = new Guna.UI2.WinForms.Guna2Panel();
            this.txtnama      = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblTlpn      = new System.Windows.Forms.Label();
            this.guna2Panel2  = new Guna.UI2.WinForms.Guna2Panel();
            this.txttlpn      = new Guna.UI2.WinForms.Guna2TextBox();
            this.panelFooter  = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            this.atas         = new System.Windows.Forms.Label();
            this.bawah        = new System.Windows.Forms.Label();
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.guna2PictureBox2 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.panelHeader.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            this.guna2Panel2.SuspendLayout();
            this.panelFooter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).BeginInit();
            this.SuspendLayout();
            var fntLbl  = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            var clrLbl  = System.Drawing.Color.FromArgb(100, 110, 130);
            var clrBlue = System.Drawing.Color.FromArgb(25, 65, 130);
            // HEADER
            this.panelHeader.FillColor = clrBlue;
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 70;
            this.panelHeader.Name = "panelHeader"; this.panelHeader.TabIndex = 0;
            this.panelHeader.Controls.Add(this.lblHeader);
            this.panelHeader.Controls.Add(this.lblSubHeader);
            this.lblHeader.Text = "  Data Pengguna";
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.AutoSize = true; this.lblHeader.Location = new System.Drawing.Point(20, 12);
            this.lblHeader.Name = "lblHeader"; this.lblHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblSubHeader.Text = "Isi informasi pengguna";
            this.lblSubHeader.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.lblSubHeader.ForeColor = System.Drawing.Color.FromArgb(180, 210, 255);
            this.lblSubHeader.AutoSize = true; this.lblSubHeader.Location = new System.Drawing.Point(20, 40);
            this.lblSubHeader.Name = "lblSubHeader"; this.lblSubHeader.BackColor = System.Drawing.Color.Transparent;
            // BODY
            this.panelBody.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Name = "panelBody"; this.panelBody.TabIndex = 1;
            this.panelBody.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblNama, this.guna2Panel1, this.lblTlpn, this.guna2Panel2,
                this.atas, this.bawah });
            // Nama
            this.lblNama.Text = "Nama Pengguna"; this.lblNama.Font = fntLbl; this.lblNama.ForeColor = clrLbl;
            this.lblNama.AutoSize = true; this.lblNama.Location = new System.Drawing.Point(20, 20); this.lblNama.Name = "lblNama";
            this.guna2Panel1.FillColor = System.Drawing.Color.White; this.guna2Panel1.BorderRadius = 6;
            this.guna2Panel1.Location = new System.Drawing.Point(20, 38); this.guna2Panel1.Size = new System.Drawing.Size(320, 42);
            this.guna2Panel1.Name = "guna2Panel1"; this.guna2Panel1.TabIndex = 0; this.guna2Panel1.Controls.Add(this.txtnama);
            this.guna2Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel1_Paint);
            this.txtnama.Cursor = System.Windows.Forms.Cursors.IBeam; this.txtnama.DefaultText = "";
            this.txtnama.FocusedState.BorderColor = clrBlue; this.txtnama.HoverState.BorderColor = clrBlue;
            this.txtnama.Font = new System.Drawing.Font("Segoe UI", 9.5f); this.txtnama.PlaceholderText = "Nama lengkap pengguna";
            this.txtnama.PlaceholderForeColor = System.Drawing.Color.FromArgb(160, 170, 185);
            this.txtnama.SelectedText = ""; this.txtnama.Location = new System.Drawing.Point(8, 7); this.txtnama.Size = new System.Drawing.Size(304, 28);
            this.txtnama.Name = "txtnama"; this.txtnama.TabIndex = 0;
            this.txtnama.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208,208,208);
            this.txtnama.DisabledState.FillColor = System.Drawing.Color.FromArgb(226,226,226);
            this.txtnama.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138,138,138);
            // Telepon
            this.lblTlpn.Text = "Nomor Telepon"; this.lblTlpn.Font = fntLbl; this.lblTlpn.ForeColor = clrLbl;
            this.lblTlpn.AutoSize = true; this.lblTlpn.Location = new System.Drawing.Point(20, 96); this.lblTlpn.Name = "lblTlpn";
            this.guna2Panel2.FillColor = System.Drawing.Color.White; this.guna2Panel2.BorderRadius = 6;
            this.guna2Panel2.Location = new System.Drawing.Point(20, 114); this.guna2Panel2.Size = new System.Drawing.Size(320, 42);
            this.guna2Panel2.Name = "guna2Panel2"; this.guna2Panel2.TabIndex = 1; this.guna2Panel2.Controls.Add(this.txttlpn);
            this.guna2Panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel2_Paint);
            this.txttlpn.Cursor = System.Windows.Forms.Cursors.IBeam; this.txttlpn.DefaultText = "";
            this.txttlpn.FocusedState.BorderColor = clrBlue; this.txttlpn.HoverState.BorderColor = clrBlue;
            this.txttlpn.Font = new System.Drawing.Font("Segoe UI", 9.5f); this.txttlpn.PlaceholderText = "08xxxxxxxxxx";
            this.txttlpn.PlaceholderForeColor = System.Drawing.Color.FromArgb(160, 170, 185);
            this.txttlpn.SelectedText = ""; this.txttlpn.Location = new System.Drawing.Point(8, 7); this.txttlpn.Size = new System.Drawing.Size(304, 28);
            this.txttlpn.Name = "txttlpn"; this.txttlpn.TabIndex = 0;
            this.txttlpn.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208,208,208);
            this.txttlpn.DisabledState.FillColor = System.Drawing.Color.FromArgb(226,226,226);
            this.txttlpn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138,138,138);
            // Legacy labels (hidden)
            this.atas.Text = ""; this.atas.AutoSize = true; this.atas.Location = new System.Drawing.Point(0,0);
            this.atas.Name = "atas"; this.atas.Visible = false;
            this.atas.Click += new System.EventHandler(this.atas_Click);
            this.bawah.Text = ""; this.bawah.AutoSize = true; this.bawah.Location = new System.Drawing.Point(0,0);
            this.bawah.Name = "bawah"; this.bawah.Visible = false;
            this.bawah.Click += new System.EventHandler(this.bawah_Click);
            // Legacy PictureBox (hidden)
            this.guna2PictureBox1.Image = global::PKK_Futsal.Properties.Resources.Phone_48px1;
            this.guna2PictureBox1.ImageRotate = 0F; this.guna2PictureBox1.Location = new System.Drawing.Point(0,0);
            this.guna2PictureBox1.Size = new System.Drawing.Size(1,1); this.guna2PictureBox1.Visible = false;
            this.guna2PictureBox1.Name = "guna2PictureBox1"; this.guna2PictureBox1.TabStop = false;
            this.guna2PictureBox2.Image = global::PKK_Futsal.Properties.Resources.User_48px;
            this.guna2PictureBox2.ImageRotate = 0F; this.guna2PictureBox2.Location = new System.Drawing.Point(0,0);
            this.guna2PictureBox2.Size = new System.Drawing.Size(1,1); this.guna2PictureBox2.Visible = false;
            this.guna2PictureBox2.Name = "guna2PictureBox2"; this.guna2PictureBox2.TabStop = false;
            // FOOTER
            this.panelFooter.FillColor = System.Drawing.Color.White;
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Height = 60; this.panelFooter.Name = "panelFooter"; this.panelFooter.TabIndex = 2;
            this.panelFooter.Controls.Add(this.guna2Button1);
            this.panelFooter.Controls.Add(this.guna2Button2);
            this.guna2Button1.FillColor = System.Drawing.Color.White;
            this.guna2Button1.ForeColor = clrBlue; this.guna2Button1.BorderColor = clrBlue;
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.guna2Button1.BorderRadius = 6; this.guna2Button1.Location = new System.Drawing.Point(20, 13);
            this.guna2Button1.Size = new System.Drawing.Size(110, 34); this.guna2Button1.Text = "  Batal";
            this.guna2Button1.Name = "guna2Button1"; this.guna2Button1.TabIndex = 0;
            this.guna2Button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(169,169,169);
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141,141,141);
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);
            this.guna2Button2.FillColor = clrBlue; this.guna2Button2.ForeColor = System.Drawing.Color.White;
            this.guna2Button2.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.guna2Button2.BorderRadius = 6; this.guna2Button2.Location = new System.Drawing.Point(230, 13);
            this.guna2Button2.Size = new System.Drawing.Size(130, 34); this.guna2Button2.Text = "  Simpan";
            this.guna2Button2.Name = "guna2Button2"; this.guna2Button2.TabIndex = 1;
            this.guna2Button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.guna2Button2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.FillColor = System.Drawing.Color.FromArgb(169,169,169);
            this.guna2Button2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141,141,141);
            this.guna2Button2.Click += new System.EventHandler(this.guna2Button2_Click);
            // FORM
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(380, 320);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Text = "Data Pengguna"; this.Name = "Modalpgna";
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.Controls.Add(this.guna2PictureBox1);
            this.Controls.Add(this.guna2PictureBox2);
            this.Load += new System.EventHandler(this.Modalpgna_Load);
            this.panelHeader.ResumeLayout(false); this.panelHeader.PerformLayout();
            this.panelBody.ResumeLayout(false); this.panelBody.PerformLayout();
            this.guna2Panel1.ResumeLayout(false); this.guna2Panel2.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox2)).EndInit();
            this.ResumeLayout(false); this.PerformLayout();
        }
        #endregion
        private Guna.UI2.WinForms.Guna2Panel  panelHeader;
        private System.Windows.Forms.Label    lblHeader;
        private System.Windows.Forms.Label    lblSubHeader;
        private System.Windows.Forms.Panel    panelBody;
        private System.Windows.Forms.Label    lblNama;
        private Guna.UI2.WinForms.Guna2Panel  guna2Panel1;
        public  Guna.UI2.WinForms.Guna2TextBox txtnama;
        private System.Windows.Forms.Label    lblTlpn;
        private Guna.UI2.WinForms.Guna2Panel  guna2Panel2;
        public  Guna.UI2.WinForms.Guna2TextBox txttlpn;
        private Guna.UI2.WinForms.Guna2Panel  panelFooter;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2Button guna2Button2;
        public  System.Windows.Forms.Label    atas;
        public  System.Windows.Forms.Label    bawah;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox2;
    }
}
