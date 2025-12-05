using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.Text.RegularExpressions;



namespace restaurantelie30170
{
    public partial class Form2 : Form

    {
        public string CreditCardNumber { get; set; }
        public string prix { get; set; }
        public string idc { get; set; }
        private static readonly Regex visaRegex = new Regex(@"^4[0-9]{12}(?:[0-9]{3})?$");
        private static readonly Regex masterCardRegex = new Regex(@"^5[1-5][0-9]{14}$|^2(22[1-9]|2[3-9][0-9]|[3-6][0-9]{2}|7[01][0-9]|720)[0-9]{12}$");

        public Form2()
        {
            InitializeComponent();
        }
        private bool IsCreditCardValid(string cardNumber)
        {
            return visaRegex.IsMatch(cardNumber) || masterCardRegex.IsMatch(cardNumber);
        }
        public void effacer()
        {
            if (((string.IsNullOrEmpty(guna2TextBox1.Text)) && (string.IsNullOrEmpty(guna2TextBox1.Text))))
            {
                MessageBox.Show("enter id ...");
                return;
            }
            else
            {
                string connection = "datasource=localhost;username=root;password=;database=quainquallerie";
                string query = "DELETE FROM commandes WHERE command_id='" + this.guna2TextBox1.Text + "'";
                MySqlConnection conn = new MySqlConnection(connection);
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader dr;

                conn.Open();
                try
                {

                    dr = cmd.ExecuteReader(); ;
                    MessageBox.Show("comande avec succes!", "information", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Information);
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show(" not delete\n" + ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                conn.Close();
                
            }
        }

        private void enrgistrebtn_Click(object sender, EventArgs e)
        {
            // Récupérer les valeurs des TextBox
            string valeurA = a.Text;
            string valeurB = b.Text;
            string valeurC = c.Text;
            string valeurD = d.Text;
            string valeurgu = guna2ComboBox1.Text;
            string valeure = ef.Text;
            string valeurf = f.Text.Replace(" ", ""); // Ce sera le numéro de carte de crédit
            string valeurG = g.Text;
            string valeur3 = guna2ComboBox3.Text;
            string valeurH = h.Text;
            string valeuri = i.Text;
            if (string.IsNullOrEmpty(valeurA) ||
            string.IsNullOrEmpty(valeurB) ||
            string.IsNullOrEmpty(valeurC) ||
            string.IsNullOrEmpty(valeurD) ||
            string.IsNullOrEmpty(valeurgu) ||
            string.IsNullOrEmpty(valeure) ||
            string.IsNullOrEmpty(valeurf) ||
            string.IsNullOrEmpty(valeurG) ||
            string.IsNullOrEmpty(valeur3) ||
            string.IsNullOrEmpty(valeurH) ||
            string.IsNullOrEmpty(valeuri))
            {
                MessageBox.Show("Veuillez remplir tous les champs.");
                return;
            }

            // Valider le numéro de carte de crédit
            if (!IsCreditCardValid(valeurf))
            {
                MessageBox.Show("Le numéro de carte de crédit est invalide.");
                return;
            }

            // Chaîne de connexion à la base de données
            string connectionString = "server=localhost;user=root;password=;database=quainquallerie";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "INSERT INTO customers (nom, prenom, adresse, city, state, zipcode, creditcode, expiryM, expiryY, Cvv, prix) VALUES (@A, @B, @C, @D, @E, @F, @G, @H, @I, @J, @K)";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        // Ajouter les paramètres
                        command.Parameters.AddWithValue("@A", valeurA);
                        command.Parameters.AddWithValue("@B", valeurB);
                        command.Parameters.AddWithValue("@C", valeurC);
                        command.Parameters.AddWithValue("@D", valeurD);
                        command.Parameters.AddWithValue("@E", valeurgu);
                        command.Parameters.AddWithValue("@F", valeure);
                        command.Parameters.AddWithValue("@G", valeurf); // Utiliser le numéro de carte de crédit validé
                        command.Parameters.AddWithValue("@H", valeurG);
                        command.Parameters.AddWithValue("@I", valeur3);
                        command.Parameters.AddWithValue("@J", valeurH);
                        command.Parameters.AddWithValue("@K", valeuri);

                        // Exécuter la requête
                        command.ExecuteNonQuery();
                        MessageBox.Show("verification avec succes !");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Une erreur est survenue : " + ex.Message);
                }
            }
        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void guna2GradientCircleButton1_Click(object sender, EventArgs e)
        {
            effacer();
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            b.Text = CreditCardNumber;
            i.Text = prix;
            guna2TextBox1.Text = idc;
        }
    }
}
