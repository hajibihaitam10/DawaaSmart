using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;

namespace App_DawaaSmart
{
    public partial class Authentification : Form
    {
        public Authentification()
        {
            InitializeComponent();
        }

        private void Authentification_Load(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {

        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2HtmlLabel6_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {
            // Définition des deux couleurs
            Color colorTop = ColorTranslator.FromHtml("#004B8D");
            Color colorBottom = ColorTranslator.FromHtml("#00D1FF");

            // Création du dégradé (90 degrés pour un flux vertical)
            using (LinearGradientBrush lgb = new LinearGradientBrush(guna2Panel1.ClientRectangle, colorTop, colorBottom, 90F))
            {
                e.Graphics.FillRectangle(lgb, guna2Panel1.ClientRectangle);
            }
        }

    }
}
