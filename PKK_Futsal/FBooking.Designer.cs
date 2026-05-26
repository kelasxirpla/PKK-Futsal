
namespace PKK_Futsal
{
    partial class FBooking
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
            this.components = new System.ComponentModel.Container();
            this.panelHeader = new Guna.UI2.WinForms.Guna2Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblSubHeader = new System.Windows.Forms.Label();
            this.panelBody = new System.Windows.Forms.Panel();
            this.lblPelanggan = new System.Windows.Forms.Label();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.cbPelanggan = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblLapangan = new System.Windows.Forms.Label();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.cbLapangan = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblTanggal = new System.Windows.Forms.Label();
            this.panel = new Guna.UI2.WinForms.Guna2Panel();
            this.dtTanggal = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblJamMulai = new System.Windows.Forms.Label();
            this.guna2Panel4 = new Guna.UI2.WinForms.Guna2Panel();
            this.dtMulai = new Guna.UI2.WinForms.Guna2DateTimePicker();
            this.lblDurasi = new System.Windows.Forms.Label();
            this.guna2Panel5 = new Guna.UI2.WinForms.Guna2Panel();
            this.txtDurasi = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblSelesai = new System.Windows.Forms.Label();
            this.guna2Panel6 = new Guna.UI2.WinForms.Guna2Panel();
            this.txtSelesai = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.guna2Panel7 = new Guna.UI2.WinForms.Guna2Panel();
            this.txtTotal = new Guna.UI2.WinForms.Guna2TextBox();
            this.panelFooter = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            this.JamMulai = new System.Windows.Forms.Timer(this.components);
            this.panelHeader.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            this.guna2Panel2.SuspendLayout();
            this.panel.SuspendLayout();
            this.guna2Panel4.SuspendLayout();
            this.guna2Panel5.SuspendLayout();
            this.guna2Panel6.SuspendLayout();
            this.guna2Panel7.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.Controls.Add(this.lblHeader);
            this.panelHeader.Controls.Add(this.lblSubHeader);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(65)))), ((int)(((byte)(130)))));
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(600, 70);
            this.panelHeader.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(20, 12);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(191, 25);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "📋  Tambah Booking";
            // 
            // lblSubHeader
            // 
            this.lblSubHeader.AutoSize = true;
            this.lblSubHeader.BackColor = System.Drawing.Color.Transparent;
            this.lblSubHeader.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(180)))), ((int)(((byte)(210)))), ((int)(((byte)(255)))));
            this.lblSubHeader.Location = new System.Drawing.Point(20, 40);
            this.lblSubHeader.Name = "lblSubHeader";
            this.lblSubHeader.Size = new System.Drawing.Size(230, 15);
            this.lblSubHeader.TabIndex = 1;
            this.lblSubHeader.Text = "Isi semua data pemesanan lapangan futsal";
            // 
            // panelBody
            // 
            this.panelBody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.panelBody.Controls.Add(this.lblPelanggan);
            this.panelBody.Controls.Add(this.guna2Panel1);
            this.panelBody.Controls.Add(this.lblLapangan);
            this.panelBody.Controls.Add(this.guna2Panel2);
            this.panelBody.Controls.Add(this.lblTanggal);
            this.panelBody.Controls.Add(this.panel);
            this.panelBody.Controls.Add(this.lblJamMulai);
            this.panelBody.Controls.Add(this.guna2Panel4);
            this.panelBody.Controls.Add(this.lblDurasi);
            this.panelBody.Controls.Add(this.guna2Panel5);
            this.panelBody.Controls.Add(this.lblSelesai);
            this.panelBody.Controls.Add(this.guna2Panel6);
            this.panelBody.Controls.Add(this.lblTotal);
            this.panelBody.Controls.Add(this.guna2Panel7);
            this.panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Location = new System.Drawing.Point(0, 70);
            this.panelBody.Name = "panelBody";
            this.panelBody.Padding = new System.Windows.Forms.Padding(20, 16, 20, 0);
            this.panelBody.Size = new System.Drawing.Size(600, 310);
            this.panelBody.TabIndex = 1;
            // 
            // lblPelanggan
            // 
            this.lblPelanggan.AutoSize = true;
            this.lblPelanggan.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblPelanggan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(130)))));
            this.lblPelanggan.Location = new System.Drawing.Point(20, 16);
            this.lblPelanggan.Name = "lblPelanggan";
            this.lblPelanggan.Size = new System.Drawing.Size(64, 15);
            this.lblPelanggan.TabIndex = 0;
            this.lblPelanggan.Text = "Pelanggan";
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BorderRadius = 6;
            this.guna2Panel1.Controls.Add(this.cbPelanggan);
            this.guna2Panel1.FillColor = System.Drawing.Color.White;
            this.guna2Panel1.Location = new System.Drawing.Point(20, 34);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(260, 42);
            this.guna2Panel1.TabIndex = 0;
            // 
            // cbPelanggan
            // 
            this.cbPelanggan.BackColor = System.Drawing.Color.Transparent;
            this.cbPelanggan.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbPelanggan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPelanggan.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(65)))), ((int)(((byte)(130)))));
            this.cbPelanggan.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(65)))), ((int)(((byte)(130)))));
            this.cbPelanggan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbPelanggan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            this.cbPelanggan.ItemHeight = 28;
            this.cbPelanggan.Location = new System.Drawing.Point(8, 5);
            this.cbPelanggan.Name = "cbPelanggan";
            this.cbPelanggan.Size = new System.Drawing.Size(244, 34);
            this.cbPelanggan.TabIndex = 0;
            // 
            // lblLapangan
            // 
            this.lblLapangan.AutoSize = true;
            this.lblLapangan.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblLapangan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(130)))));
            this.lblLapangan.Location = new System.Drawing.Point(20, 88);
            this.lblLapangan.Name = "lblLapangan";
            this.lblLapangan.Size = new System.Drawing.Size(59, 15);
            this.lblLapangan.TabIndex = 1;
            this.lblLapangan.Text = "Lapangan";
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BorderRadius = 6;
            this.guna2Panel2.Controls.Add(this.cbLapangan);
            this.guna2Panel2.FillColor = System.Drawing.Color.White;
            this.guna2Panel2.Location = new System.Drawing.Point(20, 106);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(260, 42);
            this.guna2Panel2.TabIndex = 1;
            // 
            // cbLapangan
            // 
            this.cbLapangan.BackColor = System.Drawing.Color.Transparent;
            this.cbLapangan.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cbLapangan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbLapangan.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(65)))), ((int)(((byte)(130)))));
            this.cbLapangan.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(65)))), ((int)(((byte)(130)))));
            this.cbLapangan.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.cbLapangan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            this.cbLapangan.ItemHeight = 28;
            this.cbLapangan.Location = new System.Drawing.Point(8, 5);
            this.cbLapangan.Name = "cbLapangan";
            this.cbLapangan.Size = new System.Drawing.Size(244, 34);
            this.cbLapangan.TabIndex = 0;
            this.cbLapangan.SelectedIndexChanged += new System.EventHandler(this.cbLapangan_SelectedIndexChanged);
            // 
            // lblTanggal
            // 
            this.lblTanggal.AutoSize = true;
            this.lblTanggal.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTanggal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(130)))));
            this.lblTanggal.Location = new System.Drawing.Point(20, 160);
            this.lblTanggal.Name = "lblTanggal";
            this.lblTanggal.Size = new System.Drawing.Size(98, 15);
            this.lblTanggal.TabIndex = 2;
            this.lblTanggal.Text = "Tanggal Booking";
            // 
            // panel
            // 
            this.panel.BorderRadius = 6;
            this.panel.Controls.Add(this.dtTanggal);
            this.panel.FillColor = System.Drawing.Color.White;
            this.panel.Location = new System.Drawing.Point(20, 178);
            this.panel.Name = "panel";
            this.panel.Size = new System.Drawing.Size(260, 42);
            this.panel.TabIndex = 2;
            // 
            // dtTanggal
            // 
            this.dtTanggal.Checked = true;
            this.dtTanggal.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtTanggal.Format = System.Windows.Forms.DateTimePickerFormat.Long;
            this.dtTanggal.Location = new System.Drawing.Point(8, 6);
            this.dtTanggal.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtTanggal.MinDate = new System.DateTime(2026, 5, 19, 0, 0, 0, 0);
            this.dtTanggal.Name = "dtTanggal";
            this.dtTanggal.ShowUpDown = true;
            this.dtTanggal.Size = new System.Drawing.Size(244, 30);
            this.dtTanggal.TabIndex = 0;
            this.dtTanggal.Value = new System.DateTime(2026, 5, 19, 0, 0, 0, 0);
            // 
            // lblJamMulai
            // 
            this.lblJamMulai.AutoSize = true;
            this.lblJamMulai.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblJamMulai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(130)))));
            this.lblJamMulai.Location = new System.Drawing.Point(20, 232);
            this.lblJamMulai.Name = "lblJamMulai";
            this.lblJamMulai.Size = new System.Drawing.Size(62, 15);
            this.lblJamMulai.TabIndex = 3;
            this.lblJamMulai.Text = "Jam Mulai";
            // 
            // guna2Panel4
            // 
            this.guna2Panel4.BorderRadius = 6;
            this.guna2Panel4.Controls.Add(this.dtMulai);
            this.guna2Panel4.FillColor = System.Drawing.Color.White;
            this.guna2Panel4.Location = new System.Drawing.Point(20, 250);
            this.guna2Panel4.Name = "guna2Panel4";
            this.guna2Panel4.Size = new System.Drawing.Size(260, 42);
            this.guna2Panel4.TabIndex = 3;
            // 
            // dtMulai
            // 
            this.dtMulai.Checked = true;
            this.dtMulai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.dtMulai.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtMulai.Location = new System.Drawing.Point(8, 6);
            this.dtMulai.MaxDate = new System.DateTime(9998, 12, 31, 0, 0, 0, 0);
            this.dtMulai.MinDate = new System.DateTime(1753, 1, 1, 0, 0, 0, 0);
            this.dtMulai.Name = "dtMulai";
            this.dtMulai.ShowUpDown = true;
            this.dtMulai.Size = new System.Drawing.Size(244, 30);
            this.dtMulai.TabIndex = 0;
            this.dtMulai.Value = new System.DateTime(2026, 5, 6, 21, 30, 45, 424);
            // 
            // lblDurasi
            // 
            this.lblDurasi.AutoSize = true;
            this.lblDurasi.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblDurasi.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(130)))));
            this.lblDurasi.Location = new System.Drawing.Point(300, 16);
            this.lblDurasi.Name = "lblDurasi";
            this.lblDurasi.Size = new System.Drawing.Size(74, 15);
            this.lblDurasi.TabIndex = 4;
            this.lblDurasi.Text = "Durasi (jam)";
            // 
            // guna2Panel5
            // 
            this.guna2Panel5.BorderRadius = 6;
            this.guna2Panel5.Controls.Add(this.txtDurasi);
            this.guna2Panel5.FillColor = System.Drawing.Color.White;
            this.guna2Panel5.Location = new System.Drawing.Point(300, 34);
            this.guna2Panel5.Name = "guna2Panel5";
            this.guna2Panel5.Size = new System.Drawing.Size(260, 42);
            this.guna2Panel5.TabIndex = 4;
            // 
            // txtDurasi
            // 
            this.txtDurasi.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDurasi.DefaultText = "";
            this.txtDurasi.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(65)))), ((int)(((byte)(130)))));
            this.txtDurasi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtDurasi.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(65)))), ((int)(((byte)(130)))));
            this.txtDurasi.Location = new System.Drawing.Point(8, 6);
            this.txtDurasi.Name = "txtDurasi";
            this.txtDurasi.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(170)))), ((int)(((byte)(185)))));
            this.txtDurasi.PlaceholderText = "Contoh: 2";
            this.txtDurasi.SelectedText = "";
            this.txtDurasi.Size = new System.Drawing.Size(244, 30);
            this.txtDurasi.TabIndex = 0;
            this.txtDurasi.TextChanged += new System.EventHandler(this.txtDurasi_TextChanged);
            // 
            // lblSelesai
            // 
            this.lblSelesai.AutoSize = true;
            this.lblSelesai.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblSelesai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(130)))));
            this.lblSelesai.Location = new System.Drawing.Point(300, 88);
            this.lblSelesai.Name = "lblSelesai";
            this.lblSelesai.Size = new System.Drawing.Size(130, 15);
            this.lblSelesai.TabIndex = 5;
            this.lblSelesai.Text = "Jam Selesai (otomatis)";
            // 
            // guna2Panel6
            // 
            this.guna2Panel6.BorderRadius = 6;
            this.guna2Panel6.Controls.Add(this.txtSelesai);
            this.guna2Panel6.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(252)))));
            this.guna2Panel6.Location = new System.Drawing.Point(300, 106);
            this.guna2Panel6.Name = "guna2Panel6";
            this.guna2Panel6.Size = new System.Drawing.Size(260, 42);
            this.guna2Panel6.TabIndex = 5;
            // 
            // txtSelesai
            // 
            this.txtSelesai.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtSelesai.DefaultText = "";
            this.txtSelesai.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(65)))), ((int)(((byte)(130)))));
            this.txtSelesai.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSelesai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(130)))));
            this.txtSelesai.Location = new System.Drawing.Point(8, 6);
            this.txtSelesai.Name = "txtSelesai";
            this.txtSelesai.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(170)))), ((int)(((byte)(185)))));
            this.txtSelesai.PlaceholderText = "Terisi otomatis";
            this.txtSelesai.ReadOnly = true;
            this.txtSelesai.SelectedText = "";
            this.txtSelesai.Size = new System.Drawing.Size(244, 30);
            this.txtSelesai.TabIndex = 1;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(130)))));
            this.lblTotal.Location = new System.Drawing.Point(300, 160);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(96, 15);
            this.lblTotal.TabIndex = 6;
            this.lblTotal.Text = "Total Harga (Rp)";
            // 
            // guna2Panel7
            // 
            this.guna2Panel7.BorderRadius = 6;
            this.guna2Panel7.Controls.Add(this.txtTotal);
            this.guna2Panel7.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(242)))), ((int)(((byte)(255)))));
            this.guna2Panel7.Location = new System.Drawing.Point(300, 178);
            this.guna2Panel7.Name = "guna2Panel7";
            this.guna2Panel7.Size = new System.Drawing.Size(260, 42);
            this.guna2Panel7.TabIndex = 6;
            // 
            // txtTotal
            // 
            this.txtTotal.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtTotal.DefaultText = "";
            this.txtTotal.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(65)))), ((int)(((byte)(130)))));
            this.txtTotal.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.txtTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(65)))), ((int)(((byte)(130)))));
            this.txtTotal.Location = new System.Drawing.Point(8, 6);
            this.txtTotal.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(160)))), ((int)(((byte)(170)))), ((int)(((byte)(185)))));
            this.txtTotal.PlaceholderText = "Terisi otomatis";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.SelectedText = "";
            this.txtTotal.Size = new System.Drawing.Size(244, 30);
            this.txtTotal.TabIndex = 2;
            // 
            // panelFooter
            // 
            this.panelFooter.Controls.Add(this.guna2Button1);
            this.panelFooter.Controls.Add(this.guna2Button2);
            this.panelFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.FillColor = System.Drawing.Color.White;
            this.panelFooter.Location = new System.Drawing.Point(0, 380);
            this.panelFooter.Name = "panelFooter";
            this.panelFooter.Size = new System.Drawing.Size(600, 60);
            this.panelFooter.TabIndex = 2;
            // 
            // guna2Button1
            // 
            this.guna2Button1.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(65)))), ((int)(((byte)(130)))));
            this.guna2Button1.BorderRadius = 6;
            this.guna2Button1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button1.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button1.FillColor = System.Drawing.Color.White;
            this.guna2Button1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.guna2Button1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(65)))), ((int)(((byte)(130)))));
            this.guna2Button1.Location = new System.Drawing.Point(20, 13);
            this.guna2Button1.Name = "guna2Button1";
            this.guna2Button1.Size = new System.Drawing.Size(110, 34);
            this.guna2Button1.TabIndex = 0;
            this.guna2Button1.Text = "✕  Batal";
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);
            // 
            // guna2Button2
            // 
            this.guna2Button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2Button2.BorderRadius = 6;
            this.guna2Button2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.guna2Button2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.guna2Button2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.guna2Button2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(65)))), ((int)(((byte)(130)))));
            this.guna2Button2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.guna2Button2.ForeColor = System.Drawing.Color.White;
            this.guna2Button2.Location = new System.Drawing.Point(830, 13);
            this.guna2Button2.Name = "guna2Button2";
            this.guna2Button2.Size = new System.Drawing.Size(150, 34);
            this.guna2Button2.TabIndex = 1;
            this.guna2Button2.Text = "💾  Simpan Booking";
            this.guna2Button2.Click += new System.EventHandler(this.guna2Button2_Click);
            // 
            // JamMulai
            // 
            this.JamMulai.Enabled = true;
            this.JamMulai.Tick += new System.EventHandler(this.JamMulai_Tick);
            // 
            // FBooking
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(600, 440);
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FBooking";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Tambah Booking";
            this.Load += new System.EventHandler(this.FBooking_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel2.ResumeLayout(false);
            this.panel.ResumeLayout(false);
            this.guna2Panel4.ResumeLayout(false);
            this.guna2Panel5.ResumeLayout(false);
            this.guna2Panel6.ResumeLayout(false);
            this.guna2Panel7.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        // Header
        private Guna.UI2.WinForms.Guna2Panel  panelHeader;
        private System.Windows.Forms.Label    lblHeader;
        private System.Windows.Forms.Label    lblSubHeader;

        // Body
        private System.Windows.Forms.Panel    panelBody;

        // Kolom kiri
        private System.Windows.Forms.Label    lblPelanggan;
        private Guna.UI2.WinForms.Guna2Panel  guna2Panel1;

        private System.Windows.Forms.Label    lblLapangan;
        private Guna.UI2.WinForms.Guna2Panel  guna2Panel2;

        private System.Windows.Forms.Label    lblTanggal;
        private Guna.UI2.WinForms.Guna2Panel  panel;

        private System.Windows.Forms.Label    lblJamMulai;
        private Guna.UI2.WinForms.Guna2Panel  guna2Panel4;

        // Kolom kanan
        private System.Windows.Forms.Label    lblDurasi;
        private Guna.UI2.WinForms.Guna2Panel  guna2Panel5;

        private System.Windows.Forms.Label    lblSelesai;
        private Guna.UI2.WinForms.Guna2Panel  guna2Panel6;

        private System.Windows.Forms.Label    lblTotal;
        private Guna.UI2.WinForms.Guna2Panel  guna2Panel7;

        // Footer
        private Guna.UI2.WinForms.Guna2Panel  panelFooter;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
        private Guna.UI2.WinForms.Guna2Button guna2Button2;

        private System.Windows.Forms.Timer    JamMulai;
        public Guna.UI2.WinForms.Guna2ComboBox cbPelanggan;
        public Guna.UI2.WinForms.Guna2ComboBox cbLapangan;
        public Guna.UI2.WinForms.Guna2DateTimePicker dtTanggal;
        public Guna.UI2.WinForms.Guna2DateTimePicker dtMulai;
        public Guna.UI2.WinForms.Guna2TextBox txtDurasi;
        public Guna.UI2.WinForms.Guna2TextBox txtSelesai;
        public Guna.UI2.WinForms.Guna2TextBox txtTotal;
    }
}
