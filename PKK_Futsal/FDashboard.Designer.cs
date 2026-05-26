
namespace PKK_Futsal
{
    partial class FDashboard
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblJudul = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.btnRefresh = new Guna.UI2.WinForms.Guna2Button();
            this.panelCards = new System.Windows.Forms.Panel();
            this.lblTerbaru = new System.Windows.Forms.Label();
            this.dgvTerbaru = new Guna.UI2.WinForms.Guna2DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colPelanggan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLapangan = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTanggal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWaktu = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTotal = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTerbaru)).BeginInit();
            this.SuspendLayout();
            // 
            // lblJudul
            // 
            this.lblJudul.AutoSize = true;
            this.lblJudul.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblJudul.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            this.lblJudul.Location = new System.Drawing.Point(24, 16);
            this.lblJudul.Name = "lblJudul";
            this.lblJudul.Size = new System.Drawing.Size(126, 30);
            this.lblJudul.TabIndex = 0;
            this.lblJudul.Text = "Dashboard";
            // 
            // lblSub
            // 
            this.lblSub.AutoSize = true;
            this.lblSub.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(110)))), ((int)(((byte)(130)))));
            this.lblSub.Location = new System.Drawing.Point(24, 44);
            this.lblSub.Name = "lblSub";
            this.lblSub.Size = new System.Drawing.Size(254, 15);
            this.lblSub.TabIndex = 1;
            this.lblSub.Text = "Selamat datang! Berikut ringkasan data hari ini.";
            // 
            // btnRefresh
            // 
            this.btnRefresh.BorderRadius = 6;
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnRefresh.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnRefresh.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnRefresh.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(65)))), ((int)(((byte)(130)))));
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(900, 16);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 32);
            this.btnRefresh.TabIndex = 2;
            this.btnRefresh.Text = "🔄  Refresh";
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // panelCards
            // 
            this.panelCards.BackColor = System.Drawing.Color.Transparent;
            this.panelCards.Location = new System.Drawing.Point(24, 80);
            this.panelCards.Name = "panelCards";
            this.panelCards.Size = new System.Drawing.Size(1000, 130);
            this.panelCards.TabIndex = 3;
            // 
            // lblTerbaru
            // 
            this.lblTerbaru.AutoSize = true;
            this.lblTerbaru.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTerbaru.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            this.lblTerbaru.Location = new System.Drawing.Point(24, 230);
            this.lblTerbaru.Name = "lblTerbaru";
            this.lblTerbaru.Size = new System.Drawing.Size(155, 20);
            this.lblTerbaru.TabIndex = 4;
            this.lblTerbaru.Text = "📋  Booking Terbaru";
            // 
            // dgvTerbaru
            // 
            this.dgvTerbaru.AllowUserToAddRows = false;
            this.dgvTerbaru.AllowUserToDeleteRows = false;
            this.dgvTerbaru.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(252)))));
            this.dgvTerbaru.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTerbaru.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(65)))), ((int)(((byte)(130)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTerbaru.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTerbaru.ColumnHeadersHeight = 36;
            this.dgvTerbaru.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colPelanggan,
            this.colLapangan,
            this.colTanggal,
            this.colWaktu,
            this.colTotal,
            this.colStatus});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(225)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTerbaru.DefaultCellStyle = dataGridViewCellStyle3;
            this.dgvTerbaru.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.dgvTerbaru.Location = new System.Drawing.Point(24, 260);
            this.dgvTerbaru.MultiSelect = false;
            this.dgvTerbaru.Name = "dgvTerbaru";
            this.dgvTerbaru.ReadOnly = true;
            this.dgvTerbaru.RowHeadersVisible = false;
            this.dgvTerbaru.RowTemplate.Height = 32;
            this.dgvTerbaru.Size = new System.Drawing.Size(1000, 300);
            this.dgvTerbaru.TabIndex = 5;
            this.dgvTerbaru.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(244)))), ((int)(((byte)(252)))));
            this.dgvTerbaru.ThemeStyle.AlternatingRowsStyle.Font = null;
            this.dgvTerbaru.ThemeStyle.AlternatingRowsStyle.ForeColor = System.Drawing.Color.Empty;
            this.dgvTerbaru.ThemeStyle.AlternatingRowsStyle.SelectionBackColor = System.Drawing.Color.Empty;
            this.dgvTerbaru.ThemeStyle.AlternatingRowsStyle.SelectionForeColor = System.Drawing.Color.Empty;
            this.dgvTerbaru.ThemeStyle.BackColor = System.Drawing.Color.White;
            this.dgvTerbaru.ThemeStyle.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(218)))), ((int)(((byte)(230)))));
            this.dgvTerbaru.ThemeStyle.HeaderStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(65)))), ((int)(((byte)(130)))));
            this.dgvTerbaru.ThemeStyle.HeaderStyle.BorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.dgvTerbaru.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvTerbaru.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.dgvTerbaru.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvTerbaru.ThemeStyle.HeaderStyle.Height = 36;
            this.dgvTerbaru.ThemeStyle.ReadOnly = true;
            this.dgvTerbaru.ThemeStyle.RowsStyle.BackColor = System.Drawing.Color.White;
            this.dgvTerbaru.ThemeStyle.RowsStyle.BorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvTerbaru.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dgvTerbaru.ThemeStyle.RowsStyle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            this.dgvTerbaru.ThemeStyle.RowsStyle.Height = 32;
            this.dgvTerbaru.ThemeStyle.RowsStyle.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(210)))), ((int)(((byte)(225)))), ((int)(((byte)(255)))));
            this.dgvTerbaru.ThemeStyle.RowsStyle.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(30)))), ((int)(((byte)(40)))));
            this.dgvTerbaru.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTerbaru_CellContentClick);
            // 
            // colId
            // 
            this.colId.HeaderText = "ID";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            // 
            // colPelanggan
            // 
            this.colPelanggan.HeaderText = "Pelanggan";
            this.colPelanggan.Name = "colPelanggan";
            this.colPelanggan.ReadOnly = true;
            // 
            // colLapangan
            // 
            this.colLapangan.HeaderText = "Lapangan";
            this.colLapangan.Name = "colLapangan";
            this.colLapangan.ReadOnly = true;
            // 
            // colTanggal
            // 
            this.colTanggal.HeaderText = "Tanggal";
            this.colTanggal.Name = "colTanggal";
            this.colTanggal.ReadOnly = true;
            // 
            // colWaktu
            // 
            this.colWaktu.HeaderText = "Waktu";
            this.colWaktu.Name = "colWaktu";
            this.colWaktu.ReadOnly = true;
            // 
            // colTotal
            // 
            this.colTotal.HeaderText = "Total";
            this.colTotal.Name = "colTotal";
            this.colTotal.ReadOnly = true;
            // 
            // colStatus
            // 
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            // 
            // FDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1370, 749);
            this.Controls.Add(this.lblJudul);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.panelCards);
            this.Controls.Add(this.lblTerbaru);
            this.Controls.Add(this.dgvTerbaru);
            this.Name = "FDashboard";
            this.Text = "Dashboard";
            this.Load += new System.EventHandler(this.FDashboard_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTerbaru)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label              lblJudul;
        private System.Windows.Forms.Label              lblSub;
        private Guna.UI2.WinForms.Guna2Button           btnRefresh;
        private System.Windows.Forms.Panel              panelCards;
        private System.Windows.Forms.Label              lblTerbaru;
        private Guna.UI2.WinForms.Guna2DataGridView     dgvTerbaru;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colPelanggan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLapangan;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTanggal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWaktu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTotal;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    }
}
