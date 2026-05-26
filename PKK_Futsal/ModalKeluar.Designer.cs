
namespace PKK_Futsal
{
    partial class ModalKeluar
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
            this.panelHeader  = new Guna.UI2.WinForms.Guna2Panel();
            this.lblIcon      = new System.Windows.Forms.Label();
            this.panelBody    = new System.Windows.Forms.Panel();
            this.label1       = new System.Windows.Forms.Label();
            this.lblSub       = new System.Windows.Forms.Label();
            this.panelFooter  = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Button2 = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Button1 = new Guna.UI2.WinForms.Guna2Button();

            this.panelHeader.SuspendLayout();
            this.panelBody.SuspendLayout();
            this.panelFooter.SuspendLayout();
            this.SuspendLayout();

            // ── HEADER — merah (warna keluar/bahaya) ─────────
            this.panelHeader.FillColor = System.Drawing.Color.FromArgb(183, 28, 28);
            this.panelHeader.Dock      = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Height    = 90;
            this.panelHeader.Name      = "panelHeader";
            this.panelHeader.TabIndex  = 0;
            this.panelHeader.Controls.Add(this.lblIcon);

            // Emoji ikon keluar — di tengah header
            this.lblIcon.Text      = "🚪";
            this.lblIcon.Font      = new System.Drawing.Font("Segoe UI Emoji", 28f);
            this.lblIcon.AutoSize  = false;
            this.lblIcon.Size      = new System.Drawing.Size(300, 70);
            this.lblIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblIcon.Location  = new System.Drawing.Point(0, 10);
            this.lblIcon.Name      = "lblIcon";
            this.lblIcon.BackColor = System.Drawing.Color.Transparent;
            this.lblIcon.ForeColor = System.Drawing.Color.White;

            // ── BODY — teks konfirmasi ────────────────────────
            this.panelBody.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.panelBody.Dock      = System.Windows.Forms.DockStyle.Fill;
            this.panelBody.Name      = "panelBody";
            this.panelBody.TabIndex  = 1;
            this.panelBody.Controls.Add(this.label1);
            this.panelBody.Controls.Add(this.lblSub);

            // label1 — teks utama (diisi dari constructor), bold, tengah
            this.label1.Text      = "Apakah Mau Keluar?";
            this.label1.Font      = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(30, 30, 40);
            this.label1.AutoSize  = false;
            this.label1.Size      = new System.Drawing.Size(260, 34);
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Location  = new System.Drawing.Point(20, 18);
            this.label1.Name      = "label1";
            this.label1.BackColor = System.Drawing.Color.Transparent;

            // lblSub — teks keterangan tambahan
            this.lblSub.Text      = "Semua perubahan yang belum disimpan akan hilang.";
            this.lblSub.Font      = new System.Drawing.Font("Segoe UI", 8.5f);
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 110, 130);
            this.lblSub.AutoSize  = false;
            this.lblSub.Size      = new System.Drawing.Size(260, 30);
            this.lblSub.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSub.Location  = new System.Drawing.Point(20, 54);
            this.lblSub.Name      = "lblSub";
            this.lblSub.BackColor = System.Drawing.Color.Transparent;

            // ── FOOTER — dua tombol ───────────────────────────
            this.panelFooter.FillColor = System.Drawing.Color.White;
            this.panelFooter.Dock      = System.Windows.Forms.DockStyle.Bottom;
            this.panelFooter.Height    = 60;
            this.panelFooter.Name      = "panelFooter";
            this.panelFooter.TabIndex  = 2;
            this.panelFooter.Controls.Add(this.guna2Button2);
            this.panelFooter.Controls.Add(this.guna2Button1);

            // Tombol Batal (kiri) — outline biru
            this.guna2Button2.FillColor    = System.Drawing.Color.White;
            this.guna2Button2.ForeColor    = System.Drawing.Color.FromArgb(25, 65, 130);
            this.guna2Button2.BorderColor  = System.Drawing.Color.FromArgb(25, 65, 130);
            this.guna2Button2.Font         = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.guna2Button2.BorderRadius = 6;
            this.guna2Button2.Location     = new System.Drawing.Point(20, 13);
            this.guna2Button2.Size         = new System.Drawing.Size(110, 34);
            this.guna2Button2.Text         = "✕  Batal";
            this.guna2Button2.Name         = "guna2Button2";
            this.guna2Button2.TabIndex     = 0;
            this.guna2Button2.Cursor       = System.Windows.Forms.Cursors.Hand;
            this.guna2Button2.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button2.DisabledState.FillColor   = System.Drawing.Color.FromArgb(169, 169, 169);
            this.guna2Button2.DisabledState.ForeColor   = System.Drawing.Color.FromArgb(141, 141, 141);
            this.guna2Button2.Click += new System.EventHandler(this.guna2Button2_Click);

            // Tombol Ya/Keluar (kanan) — solid merah
            this.guna2Button1.FillColor    = System.Drawing.Color.FromArgb(183, 28, 28);
            this.guna2Button1.ForeColor    = System.Drawing.Color.White;
            this.guna2Button1.HoverState.FillColor = System.Drawing.Color.FromArgb(211, 47, 47);
            this.guna2Button1.Font         = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);
            this.guna2Button1.BorderRadius = 6;
            this.guna2Button1.Location     = new System.Drawing.Point(170, 13);
            this.guna2Button1.Size         = new System.Drawing.Size(110, 34);
            this.guna2Button1.Text         = "🚪  Ya, Keluar";
            this.guna2Button1.Name         = "guna2Button1";
            this.guna2Button1.TabIndex     = 1;
            this.guna2Button1.Cursor       = System.Windows.Forms.Cursors.Hand;
            this.guna2Button1.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.guna2Button1.DisabledState.FillColor   = System.Drawing.Color.FromArgb(169, 169, 169);
            this.guna2Button1.DisabledState.ForeColor   = System.Drawing.Color.FromArgb(141, 141, 141);
            this.guna2Button1.Click += new System.EventHandler(this.guna2Button1_Click);

            // ── FORM ──────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode       = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize          = new System.Drawing.Size(300, 250);
            this.FormBorderStyle     = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox         = false;
            this.MinimizeBox         = false;
            this.StartPosition       = System.Windows.Forms.FormStartPosition.CenterParent;
            this.BackColor           = System.Drawing.Color.FromArgb(245, 247, 250);
            this.Text                = "Konfirmasi Keluar";
            this.Name                = "ModalKeluar";
            // Fill dulu, Bottom, Top terakhir
            this.Controls.Add(this.panelBody);
            this.Controls.Add(this.panelFooter);
            this.Controls.Add(this.panelHeader);

            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.panelBody.ResumeLayout(false);
            this.panelBody.PerformLayout();
            this.panelFooter.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel  panelHeader;
        private System.Windows.Forms.Label    lblIcon;
        private System.Windows.Forms.Panel    panelBody;
        private System.Windows.Forms.Label    label1;
        private System.Windows.Forms.Label    lblSub;
        private Guna.UI2.WinForms.Guna2Panel  panelFooter;
        private Guna.UI2.WinForms.Guna2Button guna2Button2;
        private Guna.UI2.WinForms.Guna2Button guna2Button1;
    }
}
