using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestion_Academica.Capa_Vista
{
    public partial class PagInicio : Form
    {
        public PagInicio()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void PagInicio_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
            login.FormClosed += (s, args) => this.Close();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Process.Start("https://wa.me/591XXXXXXXX");
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Process.Start("https://www.facebook.com/Gandarillas1965/");
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Process.Start("");
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
