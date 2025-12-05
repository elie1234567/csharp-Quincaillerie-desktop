using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;

namespace restaurantelie30170
{
    public partial class chargement : Form
    {
        System.Timers.Timer timer;
        public chargement()
        {
            InitializeComponent();
        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void chargement_Load(object sender, EventArgs e)
        {
            timer = new System.Timers.Timer();
            timer.Start();
            timer.Interval = 50;
            timer.Elapsed += OnTimeEvent;
        }

        private void OnTimeEvent(object sender, ElapsedEventArgs e)
        {
            Invoke(new Action(() =>

            {
                cerclechatgement.Value += 1;
                if (cerclechatgement.Value == 99)//A chaque 100 tiers on incrémente le séconde en 1
                {
                    Form1 choix = new Form1();
                    choix.Show();
                    timer.Stop();
                    this.Hide();
                }
            }));
        }

        private void guna2CircleProgressBar1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {

        }

        private void guna2ImageButton2_Click(object sender, EventArgs e)
        {

        }
    }
}
