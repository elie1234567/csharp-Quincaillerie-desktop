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
    public partial class electroMateriaux : Form
    {
        public int selectedEmployeeId;
        private dbelectro dese;
        private MySqlCommand command;
        private MySqlDataAdapter adapter;
        private DataTable dataTable;
        private string connectionString = dbconnection.connexionString;
        private dbMaison boi;
        private Image image;
        public electroMateriaux()
        {
            InitializeComponent();
        }

        private void dessert_Load(object sender, EventArgs e)
        {
            rafrachir();
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2GradientCircleButton4_Click(object sender, EventArgs e)
        {
          this.Hide();
            cart m = new cart();
            m.ShowDialog();
            this.Hide();
            
        }
        public void rafrachir()
        {
            try
            {
                string connectionString = dbconnection.connexionString; // Remplacez par votre chaîne de connexion

                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT `idE` as '#ID', `articlee` as 'article', `quantitee` as 'quantite', `prixee`, `imagee` FROM products ORDER BY articlee ASC"; // Remplacez YourTable et ColumnName par vos valeurs réelles
                    command = new MySqlCommand(query, conn);
                    adapter = new MySqlDataAdapter(command);
                    dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    guna2DataGridView3.DataSource = dataTable;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Une erreur est survenue : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void guna2GradientCircleButton5_Click(object sender, EventArgs e)
        {
           
        }

        private void enregistrebtn_Click(object sender, EventArgs e)
        {
            dese = new dbelectro();


            //    //Vérification pour éviter les champs vides
            if (string.IsNullOrWhiteSpace(articled.Text) ||
               string.IsNullOrWhiteSpace(quantited.Text) ||
               string.IsNullOrWhiteSpace(prixdes.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs avant de continuer.", "Champs vides", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            else
            {
                // Stockage des noms dans des variables
                string nomd = articled.Text;
                int quantitede = Convert.ToInt32(quantited.Text);
                int prixd = Convert.ToInt32(prixdes.Text);

                dese.CreatedesertItem(nomd, quantitede, prixd, picturedesse.Image);
                MessageBox.Show("Enregistrement avec succès !");
            }

           idd.Clear();
            articled.Clear();
            quantited.Text = null;
            prixdes.Text = null;
            picturedesse.Image = null;
            
            rafrachir();
            }

        

        private void editbtn_Click(object sender, EventArgs e)
        {
            dese = new dbelectro();


            //    //Vérification pour éviter les champs vides
            if (string.IsNullOrWhiteSpace(articled.Text) ||
               string.IsNullOrWhiteSpace(quantited.Text) ||
               string.IsNullOrWhiteSpace(prixdes.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs avant de continuer.", "Champs vides", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            else
            {
                // Stockage des noms dans des variables
                int id = Convert.ToInt32(idd.Text);
                string articleee = articled.Text;
                int quantiteee = Convert.ToInt32(quantited.Text);
                int prixee = Convert.ToInt32(prixdes.Text);

                dese.UpdatedessertItem(id, articleee, quantiteee, prixee, picturedesse.Image); ;
                MessageBox.Show("update avec succès !");
            }

            idd.Clear();
            articled.Clear();
            quantited.Text = null;
            prixdes.Text = null;
            picturedesse.Image = null;
            rafrachir(); 
        
    }

    private void deletebtn_Click(object sender, EventArgs e)
        {
            if (((string.IsNullOrEmpty(idd.Text)) && (string.IsNullOrEmpty(idd.Text))))
            {
                MessageBox.Show("enter id ...");
                return;
            }
            else
            {
                string connection = "datasource=localhost;username=root;password=;database=quainquallerie";
                string query = "DELETE FROM products WHERE idE='" + this.idd.Text + "'";
                MySqlConnection conn = new MySqlConnection(connection);
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader dr;

                conn.Open();
                try
                {

                    dr = cmd.ExecuteReader(); ;
                    MessageBox.Show("are you to delete dessert record?", "information", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show(" not delete\n" + ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                conn.Close();
                rafrachir();
            }
        }

        private void recherdess_TextChanged(object sender, EventArgs e)
        {
            dbelectro.displayanddessert("SELECT idE,articlee,quantitee,prixee,imagee FROM products WHERE idE LIKE '%" + recherdess.Text + "%'", guna2DataGridView3);

        }

        private void guna2DataGridView3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            idd.Text = guna2DataGridView3.SelectedRows[0].Cells[0].Value.ToString();
            articled.Text = guna2DataGridView3.SelectedRows[0].Cells[1].Value.ToString();
            quantited.Text = guna2DataGridView3.SelectedRows[0].Cells[2].Value.ToString();
            prixdes.Text = guna2DataGridView3.SelectedRows[0].Cells[3].Value.ToString();

            try
            {
                // Vérifier si la cellule contenant l'image est NULL
                if (guna2DataGridView3.SelectedRows[0].Cells[4].Value != DBNull.Value)
                {
                    // Récupérer le contenu BLOB de l'image
                    byte[] imageBytes = (byte[])guna2DataGridView3.SelectedRows[0].Cells[4].Value;

                    // Convertir le tableau de bytes en une image
                    using (MemoryStream ms = new MemoryStream(imageBytes))
                    {
                        // Charger l'image depuis le flux
                        Image loadedImage = Image.FromStream(ms);

                        // Ajuster la taille de l'image pour qu'elle s'adapte à la taille du PictureBox
                        picturedesse.SizeMode = PictureBoxSizeMode.Zoom;
                        picturedesse.Image = loadedImage;
                    }
                }
                else
                {
                    // Si la cellule est NULL, ne pas essayer de charger une image
                    picturedesse.Image = null;
                }
            }
            catch (Exception ex)
            {
                picturedesse.Image = null;
                Console.WriteLine("Erreur lors du chargement de l'image : " + ex.Message);
            }






        }

        private void guna2DataGridView3_CellContentClick(object sender, DataGridViewCellEventArgs e)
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
                picturedesse.Image = image;
            }
        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
