using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace PKK_Futsal
{
    class KF
    {
        public static Fadmin fadmin;

        // Menyimpan hak akses user yang sedang login: "admin" atau "petugas"
        // Diset saat login di FLogin.cs, dibaca di form lain
        public static string hakAkses = "";

        public static void untukfrom(Form formapa, Panel pnlapa)
        {
            pnlapa.Controls.Clear();
            pnlapa.Controls.Add(formapa);
            formapa.FormBorderStyle = FormBorderStyle.None;
            formapa.Dock = DockStyle.Fill;
            formapa.Show();
        }
    }
}
