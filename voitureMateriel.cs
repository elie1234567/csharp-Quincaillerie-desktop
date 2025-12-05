using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using MySql.Data.MySqlClient;

namespace restaurantelie30170
{
    public partial class voitureMateriel : Form
    {

        public int selectedEmployeeId;
        private dbrevoiture rep;
        private MySqlCommand command;
        private MySqlDataAdapter adapter;
        private DataTable dataTable;
        private string connectionString = dbconnection.connexionString;
        private dbMaison boi;
        private Image image;

        public voitureMateriel()
        {
            InitializeComponent();
        }



        private void addrep_Click(object sender, EventArgs e)
        {

            rep = new dbrevoiture();


            //    //Vérification pour éviter les champs vides
            if (string.IsNullOrWhiteSpace(rrepastxt.Text) ||
               string.IsNullOrWhiteSpace(quantitetxt.Text) ||
               string.IsNullOrWhiteSpace(prixreptxt.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs avant de continuer.", "Champs vides", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            else
            {
                // Stockage des noms dans des variables
                string nome = rrepastxt.Text;
                int quantitee = Convert.ToInt32(quantitetxt.Text);
                int prixee = Convert.ToInt32(prixreptxt.Text);

                rep.CreaterepItem(nome, quantitee, prixee, pictureboral.Image);
                MessageBox.Show("Enregistrement avec succès !");
            }

            idrepastxt.Clear();
            rrepastxt.Clear();
            quantitetxt.Text = null;
            prixreptxt.Text = null;
            pictureboral.Image = null;
            rafraichir();

        }
        public void rafraichir()
        {
            try
            {
                string connectionString = dbconnection.connexionString; // Remplacez par votre chaîne de connexion

                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT `idv` as '#ID', `articlev` as 'article', `quantitev` as 'quantite', `prixev`, `imagev` FROM productvoitures ORDER BY articlev ASC"; // Remplacez YourTable et ColumnName par vos valeurs réelles
                    command = new MySqlCommand(query, conn);
                    adapter = new MySqlDataAdapter(command);
                    dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    guna2DataGridView1.DataSource = dataTable;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Une erreur est survenue : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        public void loadBTN_Click(object sender, EventArgs e)
        {
            //    try
            //    {
            //        string sql = "datasource=localhost;username=root;password=;database=resto";
            //        string query = "SELECT * FROM  repas";
            //        MySqlConnection con = new MySqlConnection(sql);
            //        MySqlCommand cmd = new MySqlCommand(query, con);
            //        MySqlDataAdapter adp = new MySqlDataAdapter();
            //        adp.SelectCommand = cmd;
            //        DataTable tb = new DataTable();
            //        adp.Fill(tb);
            //        tb.Columns.Add("picture", Type.GetType("System.Byte[]"));
            //        foreach(DataRow row in tb.Rows)
            //        {
            //            row["picture"] = File.ReadAllBytes(Application.StartupPath + @"\Image\" + Path.GetFileName(row["imager"].ToString()));
            //        }
            //        guna2DataGridView1.DataSource = tb;


            //    }
            //    catch (Exception ex)
            //    {
            //        MessageBox.Show(ex.Message);
            //    }

        }

        private void guna2GradientCircleButton4_Click(object sender, EventArgs e)
        {
            this.Hide();
            cart m = new cart();
            m.ShowDialog();
            this.Hide();
        }

        private void guna2DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // rrepastxt.Text + "','" + this.quantitetxt.Text + "','" + this.prixreptxt.Text + "','" + Path.GetFileName(guna2PictureBox1.ImageLocation) + "')";
            idrepastxt.Text = guna2DataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            rrepastxt.Text = guna2DataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            quantitetxt.Text = guna2DataGridView1.SelectedRows[0].Cells[2].Value.ToString();
            prixreptxt.Text = guna2DataGridView1.SelectedRows[0].Cells[3].Value.ToString();

            try
            {
                // Vérifier si la cellule contenant l'image est NULL
                if (guna2DataGridView1.SelectedRows[0].Cells[4].Value != DBNull.Value)
                {
                    // Récupérer le contenu BLOB de l'image
                    byte[] imageBytes = (byte[])guna2DataGridView1.SelectedRows[0].Cells[4].Value;

                    // Convertir le tableau de bytes en une image
                    using (MemoryStream ms = new MemoryStream(imageBytes))
                    {
                        // Charger l'image depuis le flux
                        Image loadedImage = Image.FromStream(ms);

                        // Ajuster la taille de l'image pour qu'elle s'adapte à la taille du PictureBox
                        pictureboral.SizeMode = PictureBoxSizeMode.Zoom;
                        pictureboral.Image = loadedImage;
                    }
                }
                else
                {
                    // Si la cellule est NULL, ne pas essayer de charger une image
                    pictureboral.Image = null;
                }
            }
            catch (Exception ex)
            {
                pictureboral.Image = null;
                Console.WriteLine("Erreur lors du chargement de l'image : " + ex.Message);
            }


        }






        private void editrepbtn_Click(object sender, EventArgs e)
        {
            rep = new dbrevoiture();


            //    //Vérification pour éviter les champs vides
            if (string.IsNullOrWhiteSpace(rrepastxt.Text) ||
               string.IsNullOrWhiteSpace(quantitetxt.Text) ||
               string.IsNullOrWhiteSpace(prixreptxt.Text))
            {
                MessageBox.Show("Veuillez remplir tous les champs avant de continuer.", "Champs vides", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            else
            {
                // Stockage des noms dans des variables
                int id = Convert.ToInt32(idrepastxt.Text);
                string articlee = rrepastxt.Text;
                int quantitee = Convert.ToInt32(quantitetxt.Text);
                int prixe = Convert.ToInt32(prixreptxt.Text);

                rep.UpdaterepItem(id,articlee, quantitee, prixe, pictureboral.Image); ;
                MessageBox.Show("update avec succès !");
            }

            idrepastxt.Clear();
            rrepastxt.Clear();
            quantitetxt.Text = null;
            prixreptxt.Text = null;
            pictureboral.Image = null;
            rafraichir();
        }

   

    private void guna2GradientCircleButton3_Click(object sender, EventArgs e)
        {
            if (((string.IsNullOrEmpty(idrepastxt.Text)) && (string.IsNullOrEmpty(idrepastxt.Text))))
            {
                MessageBox.Show("enter id ...");
                return;
            }
            else
            {
                string connection = "datasource=localhost;username=root;password=;database=quainquallerie";
                string query = "DELETE FROM productvoitures WHERE idv='" + this.idrepastxt.Text +  "'";
                MySqlConnection conn = new MySqlConnection(connection);
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader dr;

                conn.Open();
                try
                {
                   
                    dr = cmd.ExecuteReader(); ;
                    MessageBox.Show("are you to delete repas record?", "information", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show(" not delete\n" + ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                conn.Close();
                rafraichir();
            }
        }

        private void recherrepastxt_TextChanged(object sender, EventArgs e)
        {
            dbrevoiture.displayandSearch("SELECT idv,articlev,quantitev,prixev,imagev FROM productvoitures WHERE idv LIKE '%" + recherrepastxt.Text + "%'", guna2DataGridView1);

        }

        private void guna2DataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void repas_Load(object sender, EventArgs e)
        {
            rafraichir();
        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureboral_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Fichiers image (*.jpg, *.jpeg, *.png, *.gif) | *.jpg; *.jpeg; *.png; *.gif";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                string imagePath = openFileDialog.FileName;

                // Afficher l'image dans le PictureBox
                Image image = Image.FromFile(imagePath);
                pictureboral.Image = image;
            }
        }

        private void prixreptxt_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
