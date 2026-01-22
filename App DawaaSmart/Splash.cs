using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace App_DawaaSmart
{
    public partial class Splash : Form
    {
        public Splash()
        {
            InitializeComponent();
            timer1 = new Timer();
            timer1.Interval = 3000; // 3 secondes
            timer1.Tick += timer1_Tick;
        }

        private void Splash_Load(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();

            // Ouvrir le Dashboard
            Authentification authentification = new Authentification();
            authentification.Show();

            // Fermer le Splash
            this.Hide();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
