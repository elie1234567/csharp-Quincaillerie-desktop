using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace restaurantelie30170
{
    public partial class MenuForm : Form
    {
        private bool disableButtons;
        public MenuForm(bool disableButtons)
        {
            InitializeComponent();
            this.disableButtons = disableButtons;
            this.Load += new System.EventHandler(this.MenuForm_Load);
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {
            if (disableButtons)
            {
                
                guna2Button7.Enabled = false;
                guna2Button6.Enabled = false;
            }
        }
        public void loadForm(object Form)
        {
            if (this.gunaelie.Controls.Count >0)this.gunaelie.Controls.RemoveAt(0);
            Form f= Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.gunaelie.Controls.Add(f);
            this.gunaelie.Tag = f;
            f.Show();







        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            loadForm(new piecesMateriaux());
        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {
            loadForm(new voitureMateriel()); 
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            loadForm(new electroMateriaux());
        }

        private void guna2Button3_Click(object sender, EventArgs e)
        {
            loadForm(new MaisonMaterilel());
        }

        private void gunaelie_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button6_Click(object sender, EventArgs e)
        {
            loadForm(new payment());
        }

        private void guna2Button5_Click(object sender, EventArgs e)
        {
             loadForm(new historique());
        }

        private void guna2Button7_Click(object sender, EventArgs e)
        {
            loadForm(new achat());
        }

        private void guna2ImageButton7_Click(object sender, EventArgs e)
        {
            Form1 a = new Form1();
            a.ShowDialog();
            this.Hide();
        }
    }
}
