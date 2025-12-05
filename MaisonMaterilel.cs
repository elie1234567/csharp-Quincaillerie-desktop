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
    public partial class MaisonMaterilel : Form
    {
        public int selectedEmployeeId;
        private dbMaison boissons;
        private MySqlCommand command;
        private MySqlDataAdapter adapter;
        private DataTable dataTable;
        private string connectionString = dbconnection.connexionString;
        private Image image;

        public MaisonMaterilel()
        {
            InitializeComponent();
        }

        private void guna2GradientCircleButton4_Click(object sender, EventArgs e)
        {
            this.Hide();
            cart m = new cart();
            m.ShowDialog();
           
        }

        private void enrgistrebtn_Click(object sender, EventArgs e)
        {

            boissons = new dbMaison();


            //    //Vérification pour éviter les champs vides
            if (string.IsNullOrWhiteSpace(articleboi.Text) ||
               string.IsNullOrWhiteSpace(quantiteboi.Text) ||
               string.IsNullOrWhiteSpace(prixboi.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs avant de continuer.", "Champs vides", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            else
            {
                // Stockage des noms dans des variables
                string nom = articleboi.Text;
                int quantite = Convert.ToInt32(quantiteboi.Text);
                int prix = Convert.ToInt32(prixboi.Text);

                boissons.CreateboiItem(nom, quantite, prix, Pictureage.Image);
                MessageBox.Show("Enregistrement avec succès !");
            }

            idb.Clear();
            articleboi.Clear();
            quantiteboi.Text = null;
            prixboi.Text = null;
            Pictureage.Image = null;
            rafraichirr();
        }


        private void editbtn_Click(object sender, EventArgs e)
        {
            boissons = new dbMaison();


            //    //Vérification pour éviter les champs vides
            if (string.IsNullOrWhiteSpace(articleboi.Text) ||
               string.IsNullOrWhiteSpace(quantiteboi.Text) ||
               string.IsNullOrWhiteSpace(prixboi.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs avant de continuer.", "Champs vides", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            else
            {
                // Stockage des noms dans des variables
                int id = Convert.ToInt32(idb.Text);
                string articlee = articleboi.Text;
                int quantitee = Convert.ToInt32(quantiteboi.Text);
                int prixe = Convert.ToInt32(prixboi.Text);

                boissons.UpdateboiItem(id,articlee,quantitee,prixe,Pictureage.Image); ;
                MessageBox.Show("update avec succès !");
            }

            idb.Clear();
            articleboi.Clear();
            quantiteboi.Text = null;
            prixboi.Text = null;
            Pictureage.Image = null;
            rafraichirr();
        }

    


    private byte[] ResizeImageAndConvertToByteArray(Image tempImage, int targetWidth, int targetHeight)
        {
            // Redimensionner l'image à la taille cible
            Image resizedImage = new Bitmap(targetWidth, targetHeight);
            using (Graphics graphics = Graphics.FromImage(resizedImage))
            {
                graphics.DrawImage(image, 0, 0, targetWidth, targetHeight);
            }

            // Convertir l'image redimensionnée en tableau d'octets
            using (MemoryStream ms = new MemoryStream())
            {
                resizedImage.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                return ms.ToArray();
            }
        }
        private void deletebtn_Click(object sender, EventArgs e)
        {
            boissons = new dbMaison();
            var selectedEmployeeId = Convert.ToInt32(guna2DataGridView2.CurrentRow.Cells[0].Value.ToString());
            Classboi boi = boissons.getOneMenu(selectedEmployeeId);
            DialogResult result = MessageBox.Show($"Voulez-vous vraiment supprimer {boi.articleboi} ?", "Confirmation de suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                boissons.DeleteItem(selectedEmployeeId);
                rafraichirr();
            }
        }
        public void rafraichirr()
        {
            try
            {
                string connectionString = dbconnection.connexionString; // Remplacez par votre chaîne de connexion

                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT `idm` as '#ID', `articlem` as 'articlem', `quantitem` as 'quantite', `prixem`, `imagem` FROM product_maisons ORDER BY articlem ASC"; // Remplacez YourTable et ColumnName par vos valeurs réelles
                    command = new MySqlCommand(query, conn);
                    adapter = new MySqlDataAdapter(command);
                    dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    guna2DataGridView2.DataSource = dataTable;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Une erreur est survenue : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void loadBTN_Click(object sender, EventArgs e)
        {
            
        }

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {

            
        }

        private void guna2DataGridView2_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Récupérer l'ID
            idb.Text = guna2DataGridView2.SelectedRows[0].Cells[0].Value.ToString();

            // Récupérer l'article
            articleboi.Text = guna2DataGridView2.SelectedRows[0].Cells[1].Value.ToString();

            // Récupérer la quantité
            quantiteboi.Text = guna2DataGridView2.SelectedRows[0].Cells[2].Value.ToString();

            // Récupérer le prix
            prixboi.Text = guna2DataGridView2.SelectedRows[0].Cells[3].Value.ToString();

            try
            {
                // Vérifier si la cellule contenant l'image est NULL
                if (guna2DataGridView2.SelectedRows[0].Cells[4].Value != DBNull.Value)
                {
                    // Récupérer le contenu BLOB de l'image
                    byte[] imageBytes = (byte[])guna2DataGridView2.SelectedRows[0].Cells[4].Value;

                    // Convertir le tableau de bytes en une image
                    using (MemoryStream ms = new MemoryStream(imageBytes))
                    {
                        // Charger l'image depuis le flux
                        Image loadedImage = Image.FromStream(ms);

                        // Ajuster la taille de l'image pour qu'elle s'adapte à la taille du PictureBox
                        Pictureage.SizeMode = PictureBoxSizeMode.Zoom;
                        Pictureage.Image = loadedImage;
                    }
                }
                else
                {
                    // Si la cellule est NULL, ne pas essayer de charger une image
                    Pictureage.Image = null;
                }
            }
            catch (Exception ex)
            {
                Pictureage.Image = null;
                Console.WriteLine("Erreur lors du chargement de l'image : " + ex.Message);
            }

        }

        private void rechercheboi_TextChanged(object sender, EventArgs e)
        {
            dbMaison.displayandSearchboiss("SELECT idm,articlem,quantitem, prixem,imagem FROM product_maisons WHERE idm LIKE '%" + rechercheboi.Text + "%'", guna2DataGridView2);

        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void boisson_Load(object sender, EventArgs e)
        {
            rafraichirr();
        }

        private void guna2DataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void importationImageBTN_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Fichiers image (*.jpg, *.jpeg, *.png, *.gif) | *.jpg; *.jpeg; *.png; *.gif";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string imagePath = openFileDialog.FileName;

                // Afficher l'image dans le PictureBox
                Image image = Image.FromFile(imagePath);
                Pictureage.Image = image;
            }
        }

        private void Pictureage_Click(object sender, EventArgs e)
        {

        }
    }

      
    }

