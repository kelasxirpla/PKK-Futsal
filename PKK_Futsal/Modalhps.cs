using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PKK_Futsal
{
    public partial class Modalhps : Form
    {
        public Modalhps(string pesanatas, string pesanbawah, Image gmbr)
        {
            InitializeComponent();
            this.label1.Text = pesanatas;
            this.label2.Text = pesanbawah;
            guna2PictureBox1.Image = gmbr;

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Yes;
            this.Close();       
        }

        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.No;
            this.Close();
        } 
    }
}
