using System.Drawing;

namespace PKK_Futsal
{
    /// <summary>
    /// Satu sumber kebenaran untuk semua warna, font, dan ukuran UI.
    /// Ubah nilai di sini = berubah di seluruh aplikasi.
    /// </summary>
    public static class UITheme
    {
        // === WARNA UTAMA ===
        public static readonly Color PrimaryDark   = Color.FromArgb(15,  40,  80);   // sidebar, header
        public static readonly Color Primary       = Color.FromArgb(25,  65,  130);  // tombol utama
        public static readonly Color PrimaryHover  = Color.FromArgb(30,  85,  165);  // hover tombol
        public static readonly Color PrimaryLight  = Color.FromArgb(235, 242, 255);  // row terpilih, bg input focus
        public static readonly Color Accent        = Color.FromArgb(0,   150, 136);  // badge aktif, highlight
        public static readonly Color Danger        = Color.FromArgb(211, 47,  47);   // tombol hapus, error
        public static readonly Color Warning       = Color.FromArgb(245, 124, 0);    // badge pending
        public static readonly Color Success       = Color.FromArgb(46,  125, 50);   // notifikasi sukses

        // === WARNA NETRAL ===
        public static readonly Color BgPage        = Color.FromArgb(245, 247, 250);  // latar belakang halaman
        public static readonly Color BgCard        = Color.White;                    // latar panel / card
        public static readonly Color BgInput       = Color.White;
        public static readonly Color BgSidebar     = Color.FromArgb(15,  40,  80);
        public static readonly Color BgHeader      = Color.FromArgb(25,  65,  130);
        public static readonly Color BorderLight   = Color.FromArgb(220, 225, 235);
        public static readonly Color BorderFocus   = Color.FromArgb(25,  65,  130);

        // === WARNA TEKS ===
        public static readonly Color TextOnDark    = Color.White;
        public static readonly Color TextPrimary   = Color.FromArgb(30,  30,  40);
        public static readonly Color TextSecondary = Color.FromArgb(100, 110, 130);
        public static readonly Color TextMuted     = Color.FromArgb(160, 170, 185);

        // === GRID (DataGridView) ===
        public static readonly Color GridHeader    = Color.FromArgb(25,  65,  130);
        public static readonly Color GridRowAlt    = Color.FromArgb(240, 244, 252);
        public static readonly Color GridRowNormal = Color.White;
        public static readonly Color GridRowSelect = Color.FromArgb(210, 225, 255);
        public static readonly Color GridBorder    = Color.FromArgb(210, 218, 230);

        // === FONT ===
        public static readonly Font FontTitle      = new Font("Segoe UI", 13f, FontStyle.Bold);
        public static readonly Font FontSubtitle   = new Font("Segoe UI", 10f, FontStyle.Regular);
        public static readonly Font FontLabel      = new Font("Segoe UI", 9f,  FontStyle.Regular);
        public static readonly Font FontLabelBold  = new Font("Segoe UI", 9f,  FontStyle.Bold);
        public static readonly Font FontInput      = new Font("Segoe UI", 10f, FontStyle.Regular);
        public static readonly Font FontButton     = new Font("Segoe UI", 9f,  FontStyle.Bold);
        public static readonly Font FontGridHeader = new Font("Segoe UI", 9f,  FontStyle.Bold);
        public static readonly Font FontGrid       = new Font("Segoe UI", 9f,  FontStyle.Regular);
        public static readonly Font FontSmall      = new Font("Segoe UI", 8f,  FontStyle.Regular);
        public static readonly Font FontSidebar    = new Font("Segoe UI", 9.5f, FontStyle.Regular);

        // === UKURAN KOMPONEN ===
        public static readonly int ButtonHeight    = 34;
        public static readonly int InputHeight     = 34;
        public static readonly int SidebarWidth    = 210;
        public static readonly int HeaderHeight    = 56;
        public static readonly int GridRowHeight   = 32;
        public static readonly int GridHeaderHeight = 36;
        public static readonly int BorderRadius    = 6;
        public static readonly int PaddingInner    = 16;
    }
}
