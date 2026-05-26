namespace PKK_Futsal
{
    partial class FRegist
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
            this.lblAlamat    = new System.Windows.Forms.Label();
            this.guna2Panel2  = new Guna.UI2.WinForms.Guna2Panel();
            this.txtalamat    = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblTlpn      = new System.Windows.Forms.Label();
            this.guna2Panel3  = new Guna.UI2.WinForms.Guna2Panel();
            this.txttlpn      = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblUser      = new System.Windows.Forms.Label();
            this.guna2Panel4  = new Guna.UI2.WinForms.Guna2Panel();
            this.txtuser      = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblPass      = new System.Windows.Forms.Label();
            this.guna2Panel5  = new Guna.UI2.WinForms.Guna2Panel();
            this.txtpass      = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblHak       = new System.Windows.Forms.Label();
            this.guna2Panel6  = new Guna.UI2.WinForms.Guna2Panel();
            this.cmbk1        = new Guna.UI2.WinForms.Guna2ComboBox();
            this.panelFooter  = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            this.atas         = new System.Windows.Forms.Label();
            this.bawah        = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            this.guna2Panel2.SuspendLayout();
            this.guna2Panel3.SuspendLayout();
            this.guna2Panel4.SuspendLayout();
            this.guna2Panel5.SuspendLayout();
            this.guna2Panel6.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            var fntLbl = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            var clrLbl = System.Drawing.Color.FromArgb(100, 110, 130);
            var clrBlue = System.Drawing.Color.FromArgb(25, 65, 130);
            // HEADER
            this.panelHeader.FillColor = clrBlue;
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height = 70;
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.TabIndex = 0;
            this.panelHeader.Controls.Add(this.lblHeader);
            this.panelHeader.Controls.Add(this.lblSubHeader);
            this.lblHeader.Text = "  Data Petugas";
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.AutoSize = true;
            this.lblHeader.Location = new System.Drawing.Point(20, 12);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblSubHeader.Text = "Isi semua informasi petugas";
            this.lblSubHeader.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.lblSubHeader.ForeColor = System.Drawing.Color.FromArgb(180, 210, 255);
            this.lblSubHeader.AutoSize = true;
            this.lblSubHeader.Location = new System.Drawing.Point(20, 40);
            this.lblSubHeader.Name = "lblSubHeader";
            this.lblSubHeader.BackColor = System.Drawing.Color.Transparent;
            // BODY
            this.panelBody.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Name = "panelBody";
            this.panelBody.TabIndex = 1;
            this.panelBody.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.lblNama, this.guna2Panel1, this.lblAlamat, this.guna2Panel2,
                this.lblTlpn, this.guna2Panel3, this.lblUser, this.guna2Panel4,
                this.lblPass, this.guna2Panel5, this.lblHak, this.guna2Panel6,
                this.atas, this.bawah });
            // Kolom kiri: Nama, Telepon, Password
            int colL = 20; int colR = 310;
            // Nama
            this.lblNama.Text = "Nama Lengkap"; this.lblNama.Font = fntLbl; this.lblNama.ForeColor = clrLbl;
            this.lblNama.AutoSize = true; this.lblNama.Location = new System.Drawing.Point(colL, 18); this.lblNama.Name = "lblNama";
            this.guna2Panel1.FillColor = System.Drawing.Color.White; this.guna2Panel1.BorderRadius = 6;
            this.guna2Panel1.Location = new System.Drawing.Point(colL, 36); this.guna2Panel1.Size = new System.Drawing.Size(270, 42);
            this.guna2Panel1.Name = "guna2Panel1"; this.guna2Panel1.TabIndex = 0; this.guna2Panel1.Controls.Add(this.txtnama);
            this.guna2Panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel1_Paint);
            this.txtnama.Cursor = System.Windows.Forms.Cursors.IBeam; this.txtnama.DefaultText = "";
            this.txtnama.FocusedState.BorderColor = clrBlue; this.txtnama.HoverState.BorderColor = clrBlue;
            this.txtnama.Font = new System.Drawing.Font("Segoe UI", 9.5f); this.txtnama.PlaceholderText = "Nama lengkap petugas";
            this.txtnama.PlaceholderForeColor = System.Drawing.Color.FromArgb(160, 170, 185);
            this.txtnama.SelectedText = ""; this.txtnama.Location = new System.Drawing.Point(8, 7); this.txtnama.Size = new System.Drawing.Size(254, 28);
            this.txtnama.Name = "txtnama"; this.txtnama.TabIndex = 0;
            this.txtnama.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208,208,208);
            this.txtnama.DisabledState.FillColor = System.Drawing.Color.FromArgb(226,226,226);
            this.txtnama.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138,138,138);
            this.txtnama.TextChanged += new System.EventHandler(this.txtnama_TextChanged);
            // Telepon
            this.lblTlpn.Text = "Nomor Telepon"; this.lblTlpn.Font = fntLbl; this.lblTlpn.ForeColor = clrLbl;
            this.lblTlpn.AutoSize = true; this.lblTlpn.Location = new System.Drawing.Point(colL, 94); this.lblTlpn.Name = "lblTlpn";
            this.guna2Panel3.FillColor = System.Drawing.Color.White; this.guna2Panel3.BorderRadius = 6;
            this.guna2Panel3.Location = new System.Drawing.Point(colL, 112); this.guna2Panel3.Size = new System.Drawing.Size(270, 42);
            this.guna2Panel3.Name = "guna2Panel3"; this.guna2Panel3.TabIndex = 2; this.guna2Panel3.Controls.Add(this.txttlpn);
            this.guna2Panel3.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel3_Paint);
            this.txttlpn.Cursor = System.Windows.Forms.Cursors.IBeam; this.txttlpn.DefaultText = "";
            this.txttlpn.FocusedState.BorderColor = clrBlue; this.txttlpn.HoverState.BorderColor = clrBlue;
            this.txttlpn.Font = new System.Drawing.Font("Segoe UI", 9.5f); this.txttlpn.PlaceholderText = "08xxxxxxxxxx";
            this.txttlpn.PlaceholderForeColor = System.Drawing.Color.FromArgb(160, 170, 185);
            this.txttlpn.SelectedText = ""; this.txttlpn.Location = new System.Drawing.Point(8, 7); this.txttlpn.Size = new System.Drawing.Size(254, 28);
            this.txttlpn.Name = "txttlpn"; this.txttlpn.TabIndex = 0;
            this.txttlpn.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208,208,208);
            this.txttlpn.DisabledState.FillColor = System.Drawing.Color.FromArgb(226,226,226);
            this.txttlpn.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138,138,138);
            this.txttlpn.TextChanged += new System.EventHandler(this.txttlpn_TextChanged);
            // Password
            this.lblPass.Text = "Password"; this.lblPass.Font = fntLbl; this.lblPass.ForeColor = clrLbl;
            this.lblPass.AutoSize = true; this.lblPass.Location = new System.Drawing.Point(colL, 170); this.lblPass.Name = "lblPass";
            this.guna2Panel5.FillColor = System.Drawing.Color.White; this.guna2Panel5.BorderRadius = 6;
            this.guna2Panel5.Location = new System.Drawing.Point(colL, 188); this.guna2Panel5.Size = new System.Drawing.Size(270, 42);
            this.guna2Panel5.Name = "guna2Panel5"; this.guna2Panel5.TabIndex = 4; this.guna2Panel5.Controls.Add(this.txtpass);
            this.guna2Panel5.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel5_Paint);
            this.txtpass.Cursor = System.Windows.Forms.Cursors.IBeam; this.txtpass.DefaultText = "";
            this.txtpass.FocusedState.BorderColor = clrBlue; this.txtpass.HoverState.BorderColor = clrBlue;
            this.txtpass.Font = new System.Drawing.Font("Segoe UI", 9.5f); this.txtpass.PlaceholderText = "Password petugas";
            this.txtpass.PlaceholderForeColor = System.Drawing.Color.FromArgb(160, 170, 185);
            this.txtpass.SelectedText = ""; this.txtpass.Location = new System.Drawing.Point(8, 7); this.txtpass.Size = new System.Drawing.Size(254, 28);
            this.txtpass.Name = "txtpass"; this.txtpass.TabIndex = 0;
            this.txtpass.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208,208,208);
            this.txtpass.DisabledState.FillColor = System.Drawing.Color.FromArgb(226,226,226);
            this.txtpass.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138,138,138);
            this.txtpass.TextChanged += new System.EventHandler(this.txtpass_TextChanged);
            // Kolom kanan: Alamat, Username, Hak Akses
            // Alamat
            this.lblAlamat.Text = "Alamat"; this.lblAlamat.Font = fntLbl; this.lblAlamat.ForeColor = clrLbl;
            this.lblAlamat.AutoSize = true; this.lblAlamat.Location = new System.Drawing.Point(colR, 18); this.lblAlamat.Name = "lblAlamat";
            this.guna2Panel2.FillColor = System.Drawing.Color.White; this.guna2Panel2.BorderRadius = 6;
            this.guna2Panel2.Location = new System.Drawing.Point(colR, 36); this.guna2Panel2.Size = new System.Drawing.Size(270, 42);
            this.guna2Panel2.Name = "guna2Panel2"; this.guna2Panel2.TabIndex = 1; this.guna2Panel2.Controls.Add(this.txtalamat);
            this.guna2Panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel2_Paint);
            this.txtalamat.Cursor = System.Windows.Forms.Cursors.IBeam; this.txtalamat.DefaultText = "";
            this.txtalamat.FocusedState.BorderColor = clrBlue; this.txtalamat.HoverState.BorderColor = clrBlue;
            this.txtalamat.Font = new System.Drawing.Font("Segoe UI", 9.5f); this.txtalamat.PlaceholderText = "Alamat lengkap";
            this.txtalamat.PlaceholderForeColor = System.Drawing.Color.FromArgb(160, 170, 185);
            this.txtalamat.SelectedText = ""; this.txtalamat.Location = new System.Drawing.Point(8, 7); this.txtalamat.Size = new System.Drawing.Size(254, 28);
            this.txtalamat.Name = "txtalamat"; this.txtalamat.TabIndex = 0;
            this.txtalamat.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208,208,208);
            this.txtalamat.DisabledState.FillColor = System.Drawing.Color.FromArgb(226,226,226);
            this.txtalamat.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138,138,138);
            this.txtalamat.TextChanged += new System.EventHandler(this.txtalamat_TextChanged);
            // Username
            this.lblUser.Text = "Username"; this.lblUser.Font = fntLbl; this.lblUser.ForeColor = clrLbl;
            this.lblUser.AutoSize = true; this.lblUser.Location = new System.Drawing.Point(colR, 94); this.lblUser.Name = "lblUser";
            this.guna2Panel4.FillColor = System.Drawing.Color.White; this.guna2Panel4.BorderRadius = 6;
            this.guna2Panel4.Location = new System.Drawing.Point(colR, 112); this.guna2Panel4.Size = new System.Drawing.Size(270, 42);
            this.guna2Panel4.Name = "guna2Panel4"; this.guna2Panel4.TabIndex = 3; this.guna2Panel4.Controls.Add(this.txtuser);
            this.guna2Panel4.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel4_Paint);
            this.txtuser.Cursor = System.Windows.Forms.Cursors.IBeam; this.txtuser.DefaultText = "";
            this.txtuser.FocusedState.BorderColor = clrBlue; this.txtuser.HoverState.BorderColor = clrBlue;
            this.txtuser.Font = new System.Drawing.Font("Segoe UI", 9.5f); this.txtuser.PlaceholderText = "Username login";
            this.txtuser.PlaceholderForeColor = System.Drawing.Color.FromArgb(160, 170, 185);
            this.txtuser.SelectedText = ""; this.txtuser.Location = new System.Drawing.Point(8, 7); this.txtuser.Size = new System.Drawing.Size(254, 28);
            this.txtuser.Name = "txtuser"; this.txtuser.TabIndex = 0;
            this.txtuser.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208,208,208);
            this.txtuser.DisabledState.FillColor = System.Drawing.Color.FromArgb(226,226,226);
            this.txtuser.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138,138,138);
            this.txtuser.TextChanged += new System.EventHandler(this.txtuser_TextChanged);
            // Hak Akses
            this.lblHak.Text = "Hak Akses"; this.lblHak.Font = fntLbl; this.lblHak.ForeColor = clrLbl;
            this.lblHak.AutoSize = true; this.lblHak.Location = new System.Drawing.Point(colR, 170); this.lblHak.Name = "lblHak";
            this.guna2Panel6.FillColor = System.Drawing.Color.White; this.guna2Panel6.BorderRadius = 6;
            this.guna2Panel6.Location = new System.Drawing.Point(colR, 188); this.guna2Panel6.Size = new System.Drawing.Size(270, 42);
            this.guna2Panel6.Name = "guna2Panel6"; this.guna2Panel6.TabIndex = 5; this.guna2Panel6.Controls.Add(this.cmbk1);
            this.guna2Panel6.Paint += new System.Windows.Forms.PaintEventHandler(this.guna2Panel6_Paint);
            this.cmbk1.BackColor = System.Drawing.Color.Transparent;
            this.cmbk1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbk1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbk1.FocusedColor = clrBlue; this.cmbk1.FocusedState.BorderColor = clrBlue;
            this.cmbk1.Font = new System.Drawing.Font("Segoe UI", 9.5f);
            this.cmbk1.ForeColor = System.Drawing.Color.FromArgb(30, 30, 40);
            this.cmbk1.ItemHeight = 28;
            this.cmbk1.Items.AddRange(new object[] { "admin", "petugas" });
            this.cmbk1.Location = new System.Drawing.Point(8, 5); this.cmbk1.Size = new System.Drawing.Size(254, 34);
            this.cmbk1.Name = "cmbk1"; this.cmbk1.TabIndex = 0;
            this.cmbk1.DropDown += new System.EventHandler(this.guna2ComboBox1_DropDown);
            this.cmbk1.SelectedIndexChanged += new System.EventHandler(this.cmbk1_SelectedIndexChanged);
            // Legacy labels
            this.atas.Text = ""; this.atas.AutoSize = true; this.atas.Location = new System.Drawing.Point(0, 0);
            this.atas.Name = "atas"; this.atas.Visible = false;
            this.bawah.Text = ""; this.bawah.AutoSize = true; this.bawah.Location = new System.Drawing.Point(0, 0);
            this.bawah.Name = "bawah"; this.bawah.Visible = false;
            // FOOTER
            this.panelFooter.FillColor = System.Drawing.Color.White;
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Height = 60;
            this.panelFooter.Name = "panelFooter"; this.panelFooter.TabIndex = 2;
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
            this.guna2Button2.BorderRadius = 6; this.guna2Button2.Location = new System.Drawing.Point(460, 13);
            this.guna2Button2.Size = new System.Drawing.Size(140, 34); this.guna2Button2.Text = "  Simpan";
            this.guna2Button2.Name = "guna2Button2"; this.guna2Button2.TabIndex = 1;
            this.guna2Button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.guna2Button2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.FillColor = System.Drawing.Color.FromArgb(169,169,169);
            this.guna2Button2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(141,141,141);
            this.guna2Button2.Click += new System.EventHandler(this.guna2Button2_Click);
            // FORM
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(620, 360);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false; this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Text = "Data Petugas"; this.Name = "FRegist";
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.Load += new System.EventHandler(this.FRegist_Load);
            this.panelHeader.ResumeLayout(false); this.panelHeader.PerformLayout();
            this.panelBody.ResumeLayout(false); this.panelBody.PerformLayout();
            this.guna2Panel1.ResumeLayout(false); this.guna2Panel2.ResumeLayout(false);
            this.guna2Panel3.ResumeLayout(false); this.guna2Panel4.ResumeLayout(false);
            this.guna2Panel5.ResumeLayout(false); this.guna2Panel6.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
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
        private System.Windows.Forms.Label    lblAlamat;
        private Guna.UI2.WinForms.Guna2Panel  guna2Panel2;
        public  Guna.UI2.WinForms.Guna2TextBox txtalamat;
        private System.Windows.Forms.Label    lblTlpn;
        private Guna.UI2.WinForms.Guna2Panel  guna2Panel3;
        public  Guna.UI2.WinForms.Guna2TextBox txttlpn;
        private System.Windows.Forms.Label    lblUser;
        private Guna.UI2.WinForms.Guna2Panel  guna2Panel4;
        public  Guna.UI2.WinForms.Guna2TextBox txtuser;
        private System.Windows.Forms.Label    lblPass;
        private Guna.UI2.WinForms.Guna2Panel  guna2Panel5;
        public  Guna.UI2.WinForms.Guna2TextBox txtpass;
        private System.Windows.Forms.Label    lblHak;
        private Guna.UI2.WinForms.Guna2Panel  guna2Panel6;
        public  Guna.UI2.WinForms.Guna2ComboBox cmbk1;
        private Guna.UI2.WinForms.Guna2Panel  panelFooter;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2Button guna2Button2;
        public  System.Windows.Forms.Label    atas;
        public  System.Windows.Forms.Label    bawah;
    }
}
