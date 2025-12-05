using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace restaurantelie30170
{
    public partial class piecesMateriaux : Form
    {
        public int selectedEmployeeId;
        private dbpieces entr;
        private MySqlCommand command;
        private MySqlDataAdapter adapter;
        private DataTable dataTable;
        private string connectionString = dbconnection.connexionString;
        private dbMaison boi;
        private Image image;
        public piecesMateriaux()
        {
            InitializeComponent();
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2TextBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2CustomGradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {

        }

        private void guna2GradientPanel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {

        }

       

        private void guna2TextBox3_TextChanged_1(object sender, EventArgs e)
        {
            dbpieces.displayanddentrer("SELECT idp,articlep,quantitep, prixep,imagep FROM product_pieces WHERE idp LIKE '%" + recherentre.Text + "%'", guna2DataGridView4);

        }
        public void rafrachirrr()
        {
            try
            {
                string sql = "datasource=localhost;username=root;password=;database=quainquallerie";
                string query = "SELECT * FROM product_pieces";
                MySqlConnection con = new MySqlConnection(sql);
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataAdapter adp = new MySqlDataAdapter();
                adp.SelectCommand = cmd;
                DataTable tb = new DataTable();
                adp.Fill(tb);
                guna2DataGridView4.DataSource = tb;


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void loadBTN_Click(object sender, EventArgs e)
        {
            
        }

        private void guna2GradientCircleButton4_Click(object sender, EventArgs e)
        {
            this.Hide();
            cart m = new cart();
            m.ShowDialog();
            this.Hide();
        }

        private void guna2TextBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void enreeBTN_Click(object sender, EventArgs e)
        {
            entr = new dbpieces();


            //    //Vérification pour éviter les champs vides
            if (string.IsNullOrWhiteSpace(articleent.Text) ||
               string.IsNullOrWhiteSpace(quantiteent.Text) ||
               string.IsNullOrWhiteSpace(prixentre.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs avant de continuer.", "Champs vides", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            else
            {
                // Stockage des noms dans des variables
                string noment = articleent.Text;
                int quantitent = Convert.ToInt32(quantiteent.Text);
                int prixd = Convert.ToInt32(prixentre.Text);

                entr.CreateentrtItem(noment, quantitent, prixd, picturedessee.Image);
                MessageBox.Show("Enregistrement avec succès !");
            }

            ident.Clear();
            articleent.Clear();
            quantiteent.Text = null;
            prixentre.Text = null;
            picturedessee.Image = null;

            rafrachirrr();
        }
     

        private void editentBTN_Click(object sender, EventArgs e)
        {
            entr = new dbpieces();


            //    //Vérification pour éviter les champs vides
            if (string.IsNullOrWhiteSpace(articleent.Text) ||
               string.IsNullOrWhiteSpace(quantiteent.Text) ||
               string.IsNullOrWhiteSpace(prixentre.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs avant de continuer.", "Champs vides", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            else
            {
                // Stockage des noms dans des variables
                int id = Convert.ToInt32(ident.Text);
                string articleee = articleent.Text;
                int quantiteee = Convert.ToInt32(quantiteent.Text);
                int prixee = Convert.ToInt32(prixentre.Text);

                entr.UpdatedentreItem(id,articleee,quantiteee,prixee, picturedessee.Image); ;
                MessageBox.Show("update avec succès !");
            }

            ident.Clear();
            articleent.Clear();
            quantiteent.Text = null;
            prixentre.Text = null;
            picturedessee.Image = null;
            rafrachirrr();
        }

        private void deleteBTN_Click(object sender, EventArgs e)
        {
            if (((string.IsNullOrEmpty(ident.Text)) && (string.IsNullOrEmpty(ident.Text))))
            {
                MessageBox.Show("enter id ...");
                return;
            }
            else
            {
                string connection = "datasource=localhost;username=root;password=;database=quainquallerie";
                string query = "DELETE FROM product_pieces WHERE idp='" + this.ident.Text + "'";
                MySqlConnection conn = new MySqlConnection(connection);
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader dr;

                conn.Open();
                try
                {

                    dr = cmd.ExecuteReader(); ;
                    MessageBox.Show("are you to delete entrer record?", "information", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show(" not delete\n" + ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                conn.Close();
                rafrachirrr();
            }
        }

        private void guna2DataGridView4_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ident.Text = guna2DataGridView4.SelectedRows[0].Cells[0].Value.ToString();
            articleent.Text = guna2DataGridView4.SelectedRows[0].Cells[1].Value.ToString();
            quantiteent.Text = guna2DataGridView4.SelectedRows[0].Cells[2].Value.ToString();
            prixentre.Text = guna2DataGridView4.SelectedRows[0].Cells[3].Value.ToString();

            try
            {
                // Vérifier si la cellule contenant l'image est NULL
                if (guna2DataGridView4.SelectedRows[0].Cells[4].Value != DBNull.Value)
                {
                    // Récupérer le contenu BLOB de l'image
                    byte[] imageBytes = (byte[])guna2DataGridView4.SelectedRows[0].Cells[4].Value;

                    // Convertir le tableau de bytes en une image
                    using (MemoryStream ms = new MemoryStream(imageBytes))
                    {
                        // Charger l'image depuis le flux
                        Image loadedImage = Image.FromStream(ms);

                        // Ajuster la taille de l'image pour qu'elle s'adapte à la taille du PictureBox
                        picturedessee.SizeMode = PictureBoxSizeMode.Zoom;
                        picturedessee.Image = loadedImage;
                    }
                }
                else
                {
                    // Si la cellule est NULL, ne pas essayer de charger une image
                    picturedessee.Image = null;
                }
            }
            catch (Exception ex)
            {
                picturedessee.Image = null;
                Console.WriteLine("Erreur lors du chargement de l'image : " + ex.Message);
            }


        }
        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void entrer_Load(object sender, EventArgs e)
        {
            rafrachirrr(); 
        }

        private void guna2DataGridView4_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void picturedesse_Click(object sender, EventArgs e)
        {

            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Fichiers image (*.jpg, *.jpeg, *.png, *.gif) | *.jpg; *.jpeg; *.png; *.gif";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string imagePath = openFileDialog.FileName;

                // Afficher l'image dans le PictureBox
                Image image = Image.FromFile(imagePath);
                picturedessee.Image = image;
            }
        }

        private void guna2Panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }
    }
 }


        
