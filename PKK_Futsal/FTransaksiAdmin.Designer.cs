
namespace PKK_Futsal
{
    partial class FTransaksiAdmin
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
            System.Windows.Forms.DataGridViewCellStyle cs1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cs2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle cs3 = new System.Windows.Forms.DataGridViewCellStyle();

            this.panelToolbar      = new Guna.UI2.WinForms.Guna2Panel();
            this.label1            = new System.Windows.Forms.Label();
            this.txtCari           = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnCari           = new Guna.UI2.WinForms.Guna2Button();
            this.lblInfo           = new System.Windows.Forms.Label();
            this.guna2DataGridView1 = new Guna.UI2.WinForms.Guna2DataGridView();

            this.Column1  = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2  = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3  = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4  = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5  = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6  = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7  = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.panelToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2DataGridView1)).BeginInit();
            this.SuspendLayout();

            // ── TOOLBAR ───────────────────────────────────────
            this.panelToolbar.FillColor = System.Drawing.Color.White;
            this.panelToolbar.Dock      = System.Windows.Forms.DockStyle.Top;
            this.panelToolbar.Height    = 56;
            this.panelToolbar.Name      = "panelToolbar";
            this.panelToolbar.TabIndex  = 0;
            this.panelToolbar.Controls.Add(this.label1);
            this.panelToolbar.Controls.Add(this.txtCari);
            this.panelToolbar.Controls.Add(this.btnCari);

            this.label1.Text      = "Data Transaksi";
            this.label1.Font      = new System.Drawing.Font("Segoe UI", 13f, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(15, 40, 80);
            this.label1.AutoSize  = true;
            this.label1.Location  = new System.Drawing.Point(16, 16);
            this.label1.Name      = "label1";
            this.label1.BackColor = System.Drawing.Color.Transparent;

            this.txtCari.Cursor      = System.Windows.Forms.Cursors.IBeam;
            this.txtCari.DefaultText = "";
            this.txtCari.FocusedState.BorderColor = System.Drawing.Color.FromArgb(25, 65, 130);
            this.txtCari.HoverState.BorderColor   = System.Drawing.Color.FromArgb(25, 65, 130);
            this.txtCari.BorderColor  = System.Drawing.Color.FromArgb(220, 225, 235);
            this.txtCari.BorderRadius = 6;
            this.txtCari.FillColor    = System.Drawing.Color.White;
            this.txtCari.Font         = new System.Drawing.Font("Segoe UI", 9.5f);
            this.txtCari.PlaceholderText = "🔍  Cari pelanggan / lapangan...";
            this.txtCari.PlaceholderForeColor = System.Drawing.Color.FromArgb(160, 170, 185);
            this.txtCari.SelectedText = "";
            this.txtCari.Anchor       = System.Windows.Forms.AnchorStyles.Left
                                      | System.Windows.Forms.AnchorStyles.Top
                                      | System.Windows.Forms.AnchorStyles.Right;
            this.txtCari.Location     = new System.Drawing.Point(160, 12);
            this.txtCari.Size         = new System.Drawing.Size(400, 32);
            this.txtCari.Name         = "txtCari";
            this.txtCari.TabIndex     = 0;
            this.txtCari.DisabledState.BorderColor = System.Drawing.Color.FromArgb(208, 208, 208);
            this.txtCari.DisabledState.FillColor   = System.Drawing.Color.FromArgb(226, 226, 226);
            this.txtCari.DisabledState.ForeColor   = System.Drawing.Color.FromArgb(138, 138, 138);

            this.btnCari.FillColor    = System.Drawing.Color.FromArgb(25, 65, 130);
            this.btnCari.ForeColor    = System.Drawing.Color.White;
            this.btnCari.Font         = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.btnCari.BorderRadius = 6;
            this.btnCari.Anchor       = System.Windows.Forms.AnchorStyles.Right | System.Windows.Forms.AnchorStyles.Top;
            this.btnCari.Location     = new System.Drawing.Point(900, 12);
            this.btnCari.Size         = new System.Drawing.Size(100, 32);
            this.btnCari.Text         = "🔍  Cari";
            this.btnCari.Name         = "btnCari";
            this.btnCari.TabIndex     = 1;
            this.btnCari.Cursor       = System.Windows.Forms.Cursors.Hand;
            this.btnCari.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnCari.DisabledState.FillColor   = System.Drawing.Color.FromArgb(169, 169, 169);
            this.btnCari.DisabledState.ForeColor   = System.Drawing.Color.FromArgb(141, 141, 141);
            this.btnCari.Click += new System.EventHandler(this.btnCari_Click);

            // ── Label info ────────────────────────────────────
            this.lblInfo.Text      = "ℹ️  Klik baris untuk melihat detail struk";
            this.lblInfo.Font      = new System.Drawing.Font("Segoe UI", 8f);
            this.lblInfo.ForeColor = System.Drawing.Color.FromArgb(160, 170, 185);
            this.lblInfo.AutoSize  = true;
            this.lblInfo.Location  = new System.Drawing.Point(8, 60);
            this.lblInfo.Name      = "lblInfo";
            this.lblInfo.BackColor = System.Drawing.Color.Transparent;

            // ── DATAGRIDVIEW ──────────────────────────────────
            cs1.BackColor = System.Drawing.Color.FromArgb(240, 244, 252);
            this.guna2DataGridView1.AlternatingRowsDefaultCellStyle = cs1;
            this.guna2DataGridView1.Dock     = System.Windows.Forms.DockStyle.Fill;
            cs2.BackColor = System.Drawing.Color.FromArgb(25, 65, 130);
            cs2.Font      = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            cs2.ForeColor = System.Drawing.Color.White;
            cs2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            cs2.WrapMode  = System.Windows.Forms.DataGridViewTriState.True;
            this.guna2DataGridView1.ColumnHeadersDefaultCellStyle = cs2;
            this.guna2DataGridView1.ColumnHeadersHeight     = 36;
            this.guna2DataGridView1.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.guna2DataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.Column1, this.Column2, this.Column3, this.Column4,
                this.Column5, this.Column6, this.Column7, this.Column10, this.Column11 });
            cs3.BackColor = System.Drawing.Color.White;
            cs3.Font      = new System.Drawing.Font("Segoe UI", 9f);
            cs3.ForeColor = System.Drawing.Color.FromArgb(30, 30, 40);
            cs3.SelectionBackColor = System.Drawing.Color.FromArgb(210, 225, 255);
            cs3.SelectionForeColor = System.Drawing.Color.FromArgb(30, 30, 40);
            this.guna2DataGridView1.DefaultCellStyle  = cs3;
            this.guna2DataGridView1.GridColor         = System.Drawing.Color.FromArgb(210, 218, 230);
            this.guna2DataGridView1.BorderStyle       = System.Windows.Forms.BorderStyle.None;
            this.guna2DataGridView1.BackgroundColor   = System.Drawing.Color.White;
            this.guna2DataGridView1.RowHeadersVisible = false;
            this.guna2DataGridView1.SelectionMode     = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.guna2DataGridView1.MultiSelect       = false;
            this.guna2DataGridView1.ReadOnly          = true;
            this.guna2DataGridView1.AllowUserToAddRows    = false;
            this.guna2DataGridView1.AllowUserToDeleteRows = false;
            this.guna2DataGridView1.AllowUserToResizeRows = false;
            this.guna2DataGridView1.AutoSizeColumnsMode   =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.guna2DataGridView1.Cursor    = System.Windows.Forms.Cursors.Hand;
            this.guna2DataGridView1.Name      = "guna2DataGridView1";
            this.guna2DataGridView1.TabIndex  = 1;
            this.guna2DataGridView1.ThemeStyle.AlternatingRowsStyle.BackColor =
                System.Drawing.Color.FromArgb(240, 244, 252);
            this.guna2DataGridView1.ThemeStyle.BackColor  = System.Drawing.Color.White;
            this.guna2DataGridView1.ThemeStyle.GridColor  = System.Drawing.Color.FromArgb(210, 218, 230);
            this.guna2DataGridView1.ThemeStyle.HeaderStyle.BackColor  = System.Drawing.Color.FromArgb(25, 65, 130);
            this.guna2DataGridView1.ThemeStyle.HeaderStyle.BorderStyle =
                System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.guna2DataGridView1.ThemeStyle.HeaderStyle.Font      =
                new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.guna2DataGridView1.ThemeStyle.HeaderStyle.ForeColor = System.Drawing.Color.White;
            this.guna2DataGridView1.ThemeStyle.HeaderStyle.Height    = 36;
            this.guna2DataGridView1.ThemeStyle.RowsStyle.BackColor   = System.Drawing.Color.White;
            this.guna2DataGridView1.ThemeStyle.RowsStyle.BorderStyle =
                System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.guna2DataGridView1.ThemeStyle.RowsStyle.Font        =
                new System.Drawing.Font("Segoe UI", 9f);
            this.guna2DataGridView1.ThemeStyle.RowsStyle.ForeColor   = System.Drawing.Color.FromArgb(30, 30, 40);
            this.guna2DataGridView1.ThemeStyle.RowsStyle.Height      = 32;
            this.guna2DataGridView1.ThemeStyle.RowsStyle.SelectionBackColor =
                System.Drawing.Color.FromArgb(210, 225, 255);
            this.guna2DataGridView1.ThemeStyle.RowsStyle.SelectionForeColor =
                System.Drawing.Color.FromArgb(30, 30, 40);
            this.guna2DataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.guna2DataGridView1_CellClick);

            // Kolom
            this.Column1.HeaderText  = "ID";          this.Column1.Name  = "Column1";  this.Column1.Width = 50;
            this.Column2.HeaderText  = "Pelanggan";   this.Column2.Name  = "Column2";
            this.Column3.HeaderText  = "Lapangan";    this.Column3.Name  = "Column3";
            this.Column4.HeaderText  = "Tanggal";     this.Column4.Name  = "Column4";
            this.Column5.HeaderText  = "Jam Mulai";   this.Column5.Name  = "Column5";
            this.Column6.HeaderText  = "Jam Selesai"; this.Column6.Name  = "Column6";
            this.Column7.HeaderText  = "Durasi";      this.Column7.Name  = "Column7";  this.Column7.Width = 60;
            this.Column10.HeaderText = "Total";       this.Column10.Name = "Column10";
            this.Column11.HeaderText = "Status";      this.Column11.Name = "Column11"; this.Column11.Width = 80;

            // ── FORM ──────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(1370, 749);
            this.BackColor           = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Controls.Add(this.guna2DataGridView1); // Fill — PERTAMA
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.panelToolbar);       // Top — TERAKHIR
            this.Name = "FTransaksiAdmin";
            this.Text = "FTransaksiAdmin";
            this.Load += new System.EventHandler(this.FTransaksiAdmin_Load);

            this.panelToolbar.ResumeLayout(false);
            this.panelToolbar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2DataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel        panelToolbar;
        private System.Windows.Forms.Label          label1;
        private Guna.UI2.WinForms.Guna2TextBox      txtCari;
        private Guna.UI2.WinForms.Guna2Button       btnCari;
        private System.Windows.Forms.Label          lblInfo;
        private Guna.UI2.WinForms.Guna2DataGridView guna2DataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column11;
    }
}
