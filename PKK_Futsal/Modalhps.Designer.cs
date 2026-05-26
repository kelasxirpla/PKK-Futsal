
namespace PKK_Futsal
{
    partial class Modalhps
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
            this.guna2PictureBox1 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.label1           = new System.Windows.Forms.Label();
            this.label2           = new System.Windows.Forms.Label();
            this.guna2Button1     = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button2     = new Guna.UI2.WinForms.Guna2Button();
            this.panelHeader      = new Guna.UI2.WinForms.Guna2Panel();
            this.panelBody        = new System.Windows.Forms.Panel();
            this.panelFooter      = new Guna.UI2.WinForms.Guna2Panel();

            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).BeginInit();
            this.panelHeader.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();

            // ── HEADER — merah (warna bahaya/peringatan) ──────
            this.panelHeader.FillColor = System.Drawing.Color.FromArgb(211, 47, 47);
            this.panelHeader.Dock      = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height    = 80;
            this.panelHeader.Name      = "panelHeader";
            this.panelHeader.TabIndex  = 0;
            this.panelHeader.Controls.Add(this.guna2PictureBox1);

            // ── IKON di tengah header ─────────────────────────
            this.guna2PictureBox1.ImageRotate  = 0F;
            this.guna2PictureBox1.SizeMode     = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.guna2PictureBox1.Size         = new System.Drawing.Size(48, 48);
            this.guna2PictureBox1.Location     = new System.Drawing.Point(126, 16);
            this.guna2PictureBox1.Name         = "guna2PictureBox1";
            this.guna2PictureBox1.BackColor    = System.Drawing.Color.Transparent;
            this.guna2PictureBox1.TabIndex     = 0;
            this.guna2PictureBox1.TabStop      = false;
            this.guna2PictureBox1.Click       += new System.EventHandler(this.guna2PictureBox1_Click);

            // ── BODY — teks pesan ─────────────────────────────
            this.panelBody.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.panelBody.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Name      = "panelBody";
            this.panelBody.TabIndex  = 1;
            this.panelBody.Controls.Add(this.label1);
            this.panelBody.Controls.Add(this.label2);

            // label1 — teks utama (pesanatas), bold, tengah
            this.label1.Text      = "label1";
            this.label1.Font      = new System.Drawing.Font("Segoe UI", 11f, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(30, 30, 40);
            this.label1.AutoSize  = false;
            this.label1.Size      = new System.Drawing.Size(260, 30);
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Location  = new System.Drawing.Point(20, 20);
            this.label1.Name      = "label1";
            this.label1.BackColor = System.Drawing.Color.Transparent;

            // label2 — teks sekunder (pesanbawah), abu-abu, tengah
            this.label2.Text      = "label2";
            this.label2.Font      = new System.Drawing.Font("Segoe UI", 9f);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(100, 110, 130);
            this.label2.AutoSize  = false;
            this.label2.Size      = new System.Drawing.Size(260, 24);
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label2.Location  = new System.Drawing.Point(20, 54);
            this.label2.Name      = "label2";
            this.label2.BackColor = System.Drawing.Color.Transparent;

            // ── FOOTER — dua tombol ───────────────────────────
            this.panelFooter.FillColor = System.Drawing.Color.White;
            this.panelFooter.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Height    = 60;
            this.panelFooter.Name      = "panelFooter";
            this.panelFooter.TabIndex  = 2;
            this.panelFooter.Controls.Add(this.guna2Button1);
            this.panelFooter.Controls.Add(this.guna2Button2);

            // Tombol Batal (kiri) — outline biru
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

            // Tombol Hapus/Ya (kanan) — solid merah
            this.guna2Button2.FillColor    = System.Drawing.Color.FromArgb(211, 47, 47);
            this.guna2Button2.ForeColor    = System.Drawing.Color.White;
            this.guna2Button2.HoverState.FillColor = System.Drawing.Color.FromArgb(183, 28, 28);
            this.guna2Button2.Font         = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.guna2Button2.BorderRadius = 6;
            this.guna2Button2.Location     = new System.Drawing.Point(170, 13);
            this.guna2Button2.Size         = new System.Drawing.Size(110, 34);
            this.guna2Button2.Text         = "🗑  Hapus";
            this.guna2Button2.Name         = "guna2Button2";
            this.guna2Button2.TabIndex     = 1;
            this.guna2Button2.Cursor       = System.Windows.Forms.Cursors.Hand;
            this.guna2Button2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.FillColor   = System.Drawing.Color.FromArgb(169, 169, 169);
            this.guna2Button2.DisabledState.ForeColor   = System.Drawing.Color.FromArgb(141, 141, 141);
            this.guna2Button2.Click += new System.EventHandler(this.guna2Button2_Click);

            // ── FORM ──────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(300, 240);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox         = false;
            this.MinimizeBox         = false;
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterParent;
            this.BackColor           = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Text                = "Konfirmasi";
            this.Name                = "Modalhps";
            // Fill dulu, Bottom, Top terakhir
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);

            this.panelHeader.ResumeLayout(false);
            this.panelBody.ResumeLayout(false);
            this.panelFooter.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2PictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel      panelHeader;
        private System.Windows.Forms.Panel        panelBody;
        private Guna.UI2.WinForms.Guna2Panel      panelFooter;
        private Guna.UI2.WinForms.Guna2PictureBox guna2PictureBox1;
        private System.Windows.Forms.Label        label1;
        private System.Windows.Forms.Label        label2;
        private Guna.UI2.WinForms.Guna2Button     guna2Button1;
        private Guna.UI2.WinForms.Guna2Button     guna2Button2;
    }
}
