using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Drawing;
using MySql.Data.MySqlClient;
using System.Windows.Forms;

namespace PKK_Futsal
{
    class DB
    {
        public static MySqlConnection Koneksi = new MySqlConnection("server='127.0.0.1'; username='root'; password=; database='db_futsalpkk'");
        public static DataSet DS = new DataSet();
        public static MySqlDataAdapter DA;
        public static MySqlCommand Perintah;

        public static void CRUD(string Query)
        {
            Console.WriteLine(Query);
            DS.Tables.Clear();
            Perintah = new MySqlCommand(Query, Koneksi);
            DA = new MySqlDataAdapter(Perintah);
            DA.Fill(DS);
        }

        public static FLogin login = new FLogin();

        public static DialogResult dr(Form parent, Form modalnya)
        {
            Form modalbackground = new Form
            {
                StartPosition = FormStartPosition.Manual,
                FormBorderStyle = FormBorderStyle.None,
                Opacity = 0.5,
                BackColor = Color.Black,
                Size = Screen.PrimaryScreen.Bounds.Size,
                Location = Screen.PrimaryScreen.Bounds.Location,
                ShowInTaskbar = false,
                TopMost = true
            };
            modalbackground.Show();
            modalbackground.BringToFront();

            int x = (Screen.PrimaryScreen.Bounds.Width - modalnya.Width) / 2;
            int y = (Screen.PrimaryScreen.Bounds.Height - modalnya.Height) / 2;
            modalnya.StartPosition = FormStartPosition.Manual;
            modalnya.Location = new Point(x, 0);
            modalnya.Opacity = 1;
            modalnya.TopMost = true;

            Timer timer = new Timer();
            timer.Interval = 5;
            timer.Tick += (s, e) =>
            {
                if (modalnya.Top < y)
                {
                    modalnya.Top += 20;
                    if (modalnya.Top > y) modalnya.Top = y;
                }
                else
                {
                    timer.Stop();
                }
            };
            timer.Start();
            var dialogR = modalnya.ShowDialog(parent);
            modalbackground.Close();
            modalbackground.Dispose();
            return dialogR;
        }

        public static void ShowModal(Form parent, string title, string message, Image icon)
        {

            // Membuat background modal
            Form modalbackground = new Form
            {
                StartPosition = FormStartPosition.Manual,
                FormBorderStyle = FormBorderStyle.None,
                Opacity = .50d,
                BackColor = Color.Black,
                Size = Screen.PrimaryScreen.Bounds.Size,
                Location = Screen.PrimaryScreen.Bounds.Location,
                ShowInTaskbar = false
            };

            using (Modal modal = new Modal(title, message, icon))
            {
                modalbackground.Show();
                modal.Owner = modalbackground;

                modal.ShowDialog();
                modalbackground.Dispose();
            }

        }
    }
}
