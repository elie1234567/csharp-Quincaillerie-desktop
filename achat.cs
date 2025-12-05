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
using Word = Microsoft.Office.Interop.Word;

namespace restaurantelie30170
{

    public partial class achat : Form
    {
        private List<string> elie = new List<string>();
        private List<string> loi = new List<string>();
        private List<string> en = new List<string>();
        private List<string> re = new List<string>();
        private string connectionString = dbconnection.connexionString;
        public achat()
        {
            InitializeComponent();
        }
        private void LoadExistingCodeClients()
        {
            string connectionString = "server=localhost; user=root; password=; database=quainquallerie"; // Remplacez par votre chaîne de connexion
            string query = "SELECT idv FROM productvoitures"; // Remplacez par votre requête SQL pour obtenir les codes clients

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string codeClient = reader["idv"].ToString(); // Utilisez le nom de colonne correct
                            elie.Add(codeClient);
                        }
                    }
                }
            }
        }
        private void UpdateComboBox()
        {
            // Mettez à jour le contenu du ComboBox avec les codes clients
            guna2ComboBox2.DataSource = null;
            guna2ComboBox2.DataSource = elie;
        }
        private void dessertload()
        {
            string connectionString = "server=localhost; user=root; password=; database=quainquallerie"; // Remplacez par votre chaîne de connexion
            string query = "SELECT idE FROM products"; // Remplacez par votre requête SQL pour obtenir les codes clients

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string li = reader["idE"].ToString(); // Utilisez le nom de colonne correct
                            loi.Add(li);
                        }
                    }
                }
            }
        }
        private void DESSERT()
        {
            // Mettez à jour le contenu du ComboBox avec les codes clients
            guna2ComboBox1.DataSource = null;
            guna2ComboBox1.DataSource = loi;

        }
        private void entrer()
        {
            string connectionString = "server=localhost; user=root; password=; database=quainquallerie"; // Remplacez par votre chaîne de connexion
            string query = "SELECT idm FROM product_maisons"; // Remplacez par votre requête SQL pour obtenir les codes clients

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string li = reader["idm"].ToString(); // Utilisez le nom de colonne correct
                            en.Add(li);
                        }
                    }
                }
            }
        }
        private void entrerr()
        {
            // Mettez à jour le contenu du ComboBox avec les codes clients
            guna2ComboBox3.DataSource = null;
            guna2ComboBox3.DataSource = en;
        }
        private void repas()
        {
            string connectionString = "server=localhost; user=root; password=; database=quainquallerie"; // Remplacez par votre chaîne de connexion
            string query = "SELECT idp FROM product_pieces"; // Remplacez par votre requête SQL pour obtenir les codes clients

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                using (MySqlCommand command = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string r = reader["idp"].ToString(); // Utilisez le nom de colonne correct
                            re.Add(r);
                        }
                    }
                }
            }
        }
        private void repass()
        {
            // Mettez à jour le contenu du ComboBox avec les codes clients
            guna2ComboBox4.DataSource = null;
            guna2ComboBox4.DataSource = re;

        }
        private void achat_Load(object sender, EventArgs e)
        {
            rafrachi();
            LoadExistingCodeClients();
            UpdateComboBox();
            dessertload();
            DESSERT();
            entrer();
            entrerr();
            repas();
            repass();




        }


        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void prixcomm_TextChanged(object sender, EventArgs e)
        {

        }

        private void produitcom_TextChanged(object sender, EventArgs e)
        {

        }

        private void emailcom_TextChanged(object sender, EventArgs e)
        {

        }

        private void prixcomm_TextChanged_1(object sender, EventArgs e)
        {

            Calculercomm();
            benefice();
        }

        private void guna2TextBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2ImageButton3_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrEmpty(guna2ComboBox1.Text))
                {
                    MessageBox.Show("Entrer le code dans le champ vide");
                }
                else
                {
                    string sql = "datasource=localhost;username=root;password=;database=quainquallerie";
                    string query = "SELECT * FROM products WHERE idE='" + this.guna2ComboBox1.Text + "'";
                    MySqlConnection con = new MySqlConnection(sql);
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    MySqlDataAdapter adp = new MySqlDataAdapter();
                    adp.SelectCommand = cmd;
                    DataTable tbl = new DataTable();
                    adp.Fill(tbl);

                    // Vérifiez si la requête a renvoyé des résultats
                    if (tbl.Rows.Count > 0)
                    {
                        DataRow row = tbl.Rows[0];
                        string result = row["articlee"].ToString();
                        string resul = row["quantitee"].ToString();
                        string resa = row["prixee"].ToString();
                        byte[] imageBytes = (byte[])row["imagee"]; // Ré

                        // Remplacez "nom" par le nom de la colonne souhaitée
                        produiteee.Text = result;
                        stock.Text = resul;
                        guna2NumericUpDown1.Text = resul;
                        prixcomm.Text = resa;


                        // Remplacez "textBox1" par le nom de votre TextBox
                        if (imageBytes != null && imageBytes.Length > 0)
                        {
                            using (var ms = new MemoryStream(imageBytes))
                            {
                                Image originalImage = Image.FromStream(ms);
                                Image resizedImage = ResizeImage(originalImage, 200, 200);
                                picturedesse.Image = resizedImage;
                            }
                        }
                        else
                        {
                            MessageBox.Show("L'image est vide");
                        }

                    }
                    else
                    {
                        MessageBox.Show("Aucun résultat trouvé");
                    }
                    con.Open();
                }
            }



            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(guna2ComboBox2.Text))
                {
                    MessageBox.Show("Entrer le code dans le champ vide");
                }
                else
                {
                    string sql = "datasource=localhost;username=root;password=;database=quainquallerie";
                    string query = "SELECT * FROM productvoitures WHERE idv='" + this.guna2ComboBox2.Text + "'";
                    MySqlConnection con = new MySqlConnection(sql);
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    MySqlDataAdapter adp = new MySqlDataAdapter();
                    adp.SelectCommand = cmd;
                    DataTable tbl = new DataTable();
                    adp.Fill(tbl);

                    // Vérifiez si la requête a renvoyé des résultats
                    if (tbl.Rows.Count > 0)
                    {
                        DataRow row = tbl.Rows[0];
                        string result = row["articlev"].ToString();
                        string resul = row["quantitev"].ToString();
                        string resa = row["prixev"].ToString();
                        byte[] imageBytes = (byte[])row["imagev"]; // Récupération de l'image BLOB

                        // Remplacez "nom" par le nom de la colonne souhaitée
                        produiteee.Text = result;
                        stock.Text = resul;
                        guna2NumericUpDown1.Text = resul;
                        prixcomm.Text = resa;

                        // Charger l'image à partir des données BLOB et l'afficher dans le PictureBox
                        if (imageBytes != null && imageBytes.Length > 0)
                        {
                            using (var ms = new MemoryStream(imageBytes))
                            {
                                Image originalImage = Image.FromStream(ms);
                                Image resizedImage = ResizeImage(originalImage, 200, 200);
                                picturedesse.Image = resizedImage;
                            }
                        }
                        else
                        {
                            MessageBox.Show("L'image est vide");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Aucun résultat trouvé");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    
        private void guna2ImageButton2_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrEmpty(guna2ComboBox3.Text))
                {
                    MessageBox.Show("Entrer le code dans le champ vide");
                }
                else
                {
                    string sql = "datasource=localhost;username=root;password=;database=quainquallerie";
                    string query = "SELECT * FROM product_maisons WHERE idm='" + this.guna2ComboBox3.Text + "'";
                    MySqlConnection con = new MySqlConnection(sql);
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    MySqlDataAdapter adp = new MySqlDataAdapter();
                    adp.SelectCommand = cmd;
                    DataTable tbl = new DataTable();
                    adp.Fill(tbl);

                    // Vérifiez si la requête a renvoyé des résultats
                    if (tbl.Rows.Count > 0)
                    {
                        DataRow row = tbl.Rows[0];
                        string result = row["articlem"].ToString();
                        string resul = row["quantitem"].ToString();
                        string resa = row["prixem"].ToString();
                        byte[] imageBytes = (byte[])row["imagem"]; // Ré

                        // Remplacez "nom" par le nom de la colonne souhaitée

                        produiteee.Text = result;
                        guna2NumericUpDown1.Text = resul;
                        prixcomm.Text = resa;
                        stock.Text = resul;

                        // Remplacez "textBox1" par le nom de votre TextBox
                        // Charger l'image à partir des données BLOB et l'afficher dans le PictureBox
                        if (imageBytes != null && imageBytes.Length > 0)
                        {
                            using (var ms = new MemoryStream(imageBytes))
                            {
                                Image originalImage = Image.FromStream(ms);
                                Image resizedImage = ResizeImage(originalImage, 200, 200);
                                picturedesse.Image = resizedImage;
                            }
                        }
                        else
                        {
                            MessageBox.Show("L'image est vide");
                        }
                    }
                
                    else
                    {
                        MessageBox.Show("Aucun résultat trouvé");
                    }
                    con.Open();
                }
            }



            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void guna2ImageButton4_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrEmpty(guna2ComboBox4.Text))
                {
                    MessageBox.Show("Entrer le code dans le champ vide");
                }
                else
                {
                    string sql = "datasource=localhost;username=root;password=;database=quainquallerie";
                    string query = "SELECT * FROM product_pieces WHERE idp='" + this.guna2ComboBox4.Text + "'";
                    MySqlConnection con = new MySqlConnection(sql);
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    MySqlDataAdapter adp = new MySqlDataAdapter();
                    adp.SelectCommand = cmd;
                    DataTable tbl = new DataTable();
                    adp.Fill(tbl);

                    // Vérifiez si la requête a renvoyé des résultats
                    if (tbl.Rows.Count > 0)
                    {
                        DataRow row = tbl.Rows[0];
                        string result = row["articlep"].ToString();
                        string resul = row["quantitep"].ToString();
                        string resa = row["prixep"].ToString();
                        byte[] imageBytes = (byte[])row["imagep"]; 

                        // Remplacez "nom" par le nom de la colonne souhaitée
                        produiteee.Text = result;
                        stock.Text = resul;
                        guna2NumericUpDown1.Text = resul;
                        prixcomm.Text = resa;

                        if (imageBytes != null && imageBytes.Length > 0)
                        {
                            using (var ms = new MemoryStream(imageBytes))
                            {
                                Image originalImage = Image.FromStream(ms);
                                Image resizedImage = ResizeImage(originalImage, 200, 200);
                                picturedesse.Image = resizedImage;
                            }
                        }
                        else
                        {
                            MessageBox.Show("L'image est vide");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Aucun résultat trouvé");
                    }
                    con.Open();
                }
            }



            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {

        }
        public void lekazozy()
        {
           /// achate a = new achate(codecli.Text.Trim(), produiteee.Text.Trim(), prixcomm.Text.Trim(), guna2NumericUpDown1.Text.Trim(), dateTimePicker1.Text.Trim(), label1.Text.Trim());
            if (((string.IsNullOrEmpty(codecli.Text)) && (string.IsNullOrEmpty(produiteee.Text))) || (string.IsNullOrEmpty(prixcomm.Text)) || (string.IsNullOrEmpty(dateTimePicker1.Text)) || (string.IsNullOrEmpty(label1.Text) || (string.IsNullOrEmpty(guna2NumericUpDown1.Text))))
            {
                MessageBox.Show("fenoy ny banga tompoko azafady...");
                return;
            }
            else
            {
                string connection = "datasource=localhost;username=root;password=;database=quainquallerie";
                string query = "INSERT INTO  historique(command_idp,emailp,produitp,prixp,quantitep,datep,totale)VALUES('" + this.guna2ComboBox1.Text + "','" + this.codecli.Text + "','" + this.produiteee.Text + "','" + this.prixcomm.Text + "','" + this.guna2NumericUpDown1.Text + "','" + this.dateTimePicker1.Text + "','" + this.label1.Text + "')";

                MySqlConnection conn = new MySqlConnection(connection);
                MySqlCommand cmd = new MySqlCommand(query, conn);
                MySqlDataReader dr;
                conn.Open();

                try
                {
                    dr = cmd.ExecuteReader(); ;
                    MessageBox.Show("  mercii beaucoup !", "information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show(" not insert\n" + ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                conn.Close();

            }
        }
        private void Calculercomm()
        {
            int valeurNumeric = (int)guna2NumericUpDown1.Value;
            int valeurTextbox;

            // Vérifie si le contenu de prixachata est un entier valide
            if (int.TryParse(prixcomm.Text, out valeurTextbox))
            {
                int calcul = valeurNumeric * valeurTextbox;
                label1.Text = calcul.ToString();
            }
        }
        private void benefice()
        {
            int valeurTextbox1;
            int valeurTextbox2;

          
            if (int.TryParse(prixcomm.Text, out valeurTextbox1) && int.TryParse(prixachat.Text, out valeurTextbox2))
            {
                // Effectue la soustraction
                int resultat = valeurTextbox1 - valeurTextbox2;
              
                label11.Text = resultat.ToString();
            }
            else
            {
               
                label11.Text = "Entrée non valide";
            }

            // Calcule et affiche 20% de valeurTextbox1
            calculerPourcentage();
        }

        private void calculerPourcentage()
        {
            int valeurTextbox;

            // Vérifie si le contenu de prixcomm.Text est un entier valide
            if (int.TryParse(prixcomm.Text, out valeurTextbox))
            {
            
                double pourcentage = valeurTextbox * 20 / 100.0;
                // Affiche le résultat dans prixachata.Text
                prixachat.Text = pourcentage.ToString();
            }
            else
            {
              
                prixachat.Text = "Entrée non valide";
            }
        }


        private void guna2NumericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            Calculercomm();
        }

        private void enrgistrebtn_Click(object sender, EventArgs e)
        {
            if (codecli.Text.Trim().Length < 1)
            {
                MessageBox.Show("textbox is empty ");
                return;

            }

            if (produiteee.Text.Trim().Length < 1)
            {
                MessageBox.Show("textbox is empty ");
                return;

            }

            if (prixcomm.Text.Trim().Length < 1)
            {
                MessageBox.Show("slot name is empty ");
                return;

            }
            if (guna2NumericUpDown1.Text.Trim().Length < 1)
            {
                MessageBox.Show("slot name is empty ");
                return;

            }
            if (dateTimePicker1.Text.Trim().Length < 1)
            {
                MessageBox.Show("slot name is empty ");
                return;

            }
            if (label1.Text.Trim().Length < 1)
            {
                MessageBox.Show("slot name is empty ");
                return;

            }
            if (label11.Text.Trim().Length < 1)
            {
                MessageBox.Show("slot name is empty ");
                return;

            }
            if (prixachat.Text.Trim().Length < 1)
            {
                MessageBox.Show("slot name is empty ");
                return;

            }
            if (enrgistrebtn.Text == "achat")
            {


                achate a = new achate(codecli.Text.Trim(), produiteee.Text.Trim(), prixcomm.Text.Trim(),guna2NumericUpDown1.Text.Trim(),dateTimePicker1.Text.Trim(),label1.Text.Trim(), label11.Text.Trim(), prixachat.Text.Trim());
                dbachate.addv(a);
                rafrachi();
                lekazozy();

            }
        }

        private void codecli_TextChanged(object sender, EventArgs e)
        {

        }
        public void mampihenaquantiter()
        {
            // Récupérer les valeurs des contrôles
            string quantiteStr = guna2NumericUpDown1.Value.ToString();
            string nom = produiteee.Text;
            int quantiteASoustraire;

            if (int.TryParse(quantiteStr, out quantiteASoustraire))
            {
                if (quantiteASoustraire > 0)
                {
                    using (MySqlConnection con = new MySqlConnection(dbconnection.connexionString))
                    {
                        con.Open();

                        // Récupérer la quantité actuelle du produit
                        string selectQuery = "SELECT quantitep FROM product_pieces WHERE articlep = @Nom";
                        using (MySqlCommand selectCommand = new MySqlCommand(selectQuery, con))
                        {
                            selectCommand.Parameters.AddWithValue("@Nom", nom);
                            int quantiteActuelle = Convert.ToInt32(selectCommand.ExecuteScalar());

                            if (quantiteASoustraire <= quantiteActuelle)
                            {
                                // Mettre à jour la quantité
                                string updateQuery = "UPDATE product_pieces SET quantitep = quantitep - @Quantite WHERE articlep = @Nom";
                                using (MySqlCommand updateCommand = new MySqlCommand(updateQuery, con))
                                {
                                    updateCommand.Parameters.AddWithValue("@Quantite", quantiteASoustraire);
                                    updateCommand.Parameters.AddWithValue("@Nom", nom);
                                    updateCommand.ExecuteNonQuery();

                                    MessageBox.Show("Quantité soustraite avec succès.", "Succès");
                                }
                            }
                            else
                            {
                                MessageBox.Show("La quantité à soustraire dépasse la quantité disponible.", "Erreur");
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("La quantité à soustraire doit être supérieure à 0.", "Erreur");
                }
            }
            else
            {
                MessageBox.Show("Veuillez entrer une valeur numérique valide pour la quantité.", "Erreur");
            }
        }

        public void mampihenaquantiteM()
        {
            // Récupérer les valeurs des contrôles
            string quantiteStr = guna2NumericUpDown1.Value.ToString();
            string nom = produiteee.Text;
            int quantiteASoustraire;

            if (int.TryParse(quantiteStr, out quantiteASoustraire))
            {
                if (quantiteASoustraire > 0)
                {
                    using (MySqlConnection con = new MySqlConnection(dbconnection.connexionString))
                    {
                        con.Open();

                        // Récupérer la quantité actuelle du produit
                        string selectQuery = "SELECT quantitem FROM product_maisons WHERE articlem = @Nom";
                        using (MySqlCommand selectCommand = new MySqlCommand(selectQuery, con))
                        {
                            selectCommand.Parameters.AddWithValue("@Nom", nom);
                            int quantiteActuelle = Convert.ToInt32(selectCommand.ExecuteScalar());

                            if (quantiteASoustraire <= quantiteActuelle)
                            {
                                // Mettre à jour la quantité
                                string updateQuery = "UPDATE product_maisons SET quantitem = quantitem - @Quantite WHERE articlem = @Nom";
                                using (MySqlCommand updateCommand = new MySqlCommand(updateQuery, con))
                                {
                                    updateCommand.Parameters.AddWithValue("@Quantite", quantiteASoustraire);
                                    updateCommand.Parameters.AddWithValue("@Nom", nom);
                                    updateCommand.ExecuteNonQuery();

                                    MessageBox.Show("Quantité soustraite avec succès.", "Succès");
                                }
                            }
                            else
                            {
                                MessageBox.Show("La quantité à soustraire dépasse la quantité disponible.", "Erreur");
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("La quantité à soustraire doit être supérieure à 0.", "Erreur");
                }
            }
            else
            {
                MessageBox.Show("Veuillez entrer une valeur numérique valide pour la quantité.", "Erreur");
            }
        }

        public void rafrachi()
        {
            try
            {
                string sql = "datasource=localhost;username=root;password=;database=quainquallerie";
                string query = "SELECT * FROM  achats";
                MySqlConnection con = new MySqlConnection(sql);
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataAdapter adp = new MySqlDataAdapter();
                adp.SelectCommand = cmd;
                DataTable tb = new DataTable();
                adp.Fill(tb);
                dataachat.DataSource = tb;


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }
        

        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            

        }

        private void guna2ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void guna2ComboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void guna2GradientCircleButton4_Click(object sender, EventArgs e)
        {
            this.Hide();
            historique h = new historique();
            h.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void boissonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            mampihenaquantiter();
        }

        private void repasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            mampihenaquantiteM();
        }

        private void entrerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            mampihenaquantE();

        }
        public void mampihenaquantE()
        {
            // Récupérer les valeurs des contrôles
            string quantiteStr = guna2NumericUpDown1.Value.ToString();
            string nom = produiteee.Text;
            int quantiteASoustraire;

            if (int.TryParse(quantiteStr, out quantiteASoustraire))
            {
                if (quantiteASoustraire > 0)
                {
                    using (MySqlConnection con = new MySqlConnection(dbconnection.connexionString))
                    {
                        con.Open();

                        // Récupérer la quantité actuelle du produit
                        string selectQuery = "SELECT quantitee FROM products WHERE articlee = @Nom";
                        using (MySqlCommand selectCommand = new MySqlCommand(selectQuery, con))
                        {
                            selectCommand.Parameters.AddWithValue("@Nom", nom);
                            int quantiteActuelle = Convert.ToInt32(selectCommand.ExecuteScalar());

                            if (quantiteASoustraire <= quantiteActuelle)
                            {
                                // Mettre à jour la quantité
                                string updateQuery = "UPDATE products SET quantitee = quantitee - @Quantite WHERE articlee = @Nom";
                                using (MySqlCommand updateCommand = new MySqlCommand(updateQuery, con))
                                {
                                    updateCommand.Parameters.AddWithValue("@Quantite", quantiteASoustraire);
                                    updateCommand.Parameters.AddWithValue("@Nom", nom);
                                    updateCommand.ExecuteNonQuery();

                                    MessageBox.Show("Quantité soustraite avec succès.", "Succès");
                                }
                            }
                            else
                            {
                                MessageBox.Show("La quantité à soustraire dépasse la quantité disponible.", "Erreur");
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("La quantité à soustraire doit être supérieure à 0.", "Erreur");
                }
            }
            else
            {
                MessageBox.Show("Veuillez entrer une valeur numérique valide pour la quantité.", "Erreur");
            }
        }

        private void dessertToolStripMenuItem_Click(object sender, EventArgs e)
        {
            mampihenaquantiteVoiture();
        }
        public void mampihenaquantiteVoiture()
        {
            // Récupérer les valeurs des contrôles
            string quantiteStr = guna2NumericUpDown1.Value.ToString();
            string nom = produiteee.Text;
            int quantiteASoustraire;

            if (int.TryParse(quantiteStr, out quantiteASoustraire))
            {
                if (quantiteASoustraire > 0)
                {
                    using (MySqlConnection con = new MySqlConnection(dbconnection.connexionString))
                    {
                        con.Open();

                        // Récupérer la quantité actuelle du produit
                        string selectQuery = "SELECT quantitev FROM productvoitures WHERE articlev = @Nom";
                        using (MySqlCommand selectCommand = new MySqlCommand(selectQuery, con))
                        {
                            selectCommand.Parameters.AddWithValue("@Nom", nom);
                            int quantiteActuelle = Convert.ToInt32(selectCommand.ExecuteScalar());

                            if (quantiteASoustraire <= quantiteActuelle)
                            {
                                // Mettre à jour la quantité
                                string updateQuery = "UPDATE productvoitures SET quantitev = quantitev - @Quantite WHERE articlev = @Nom";
                                using (MySqlCommand updateCommand = new MySqlCommand(updateQuery, con))
                                {
                                    updateCommand.Parameters.AddWithValue("@Quantite", quantiteASoustraire);
                                    updateCommand.Parameters.AddWithValue("@Nom", nom);
                                    updateCommand.ExecuteNonQuery();

                                    MessageBox.Show("Quantité soustraite avec succès.", "Succès");
                                }
                            }
                            else
                            {
                                MessageBox.Show("La quantité à soustraire dépasse la quantité disponible.", "Erreur");
                            }
                        }
                    }
                }
                else
                {
                    MessageBox.Show("La quantité à soustraire doit être supérieure à 0.", "Erreur");
                }
            }
            else
            {
                MessageBox.Show("Veuillez entrer une valeur numérique valide pour la quantité.", "Erreur");
            }
        }

        private void retourToolStripMenuItem_Click(object sender, EventArgs e)
        {
         
            Form1 pa = new Form1();
             pa.ShowDialog();
            this.Hide();
        }

        private void stock_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void guna2ComboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            ExportDataGridViewToWord(dataachat);
        }
        public void ExportDataGridViewToWord(DataGridView dataachat)
        {
            Word.Application wordApp = new Word.Application();
            try
            {
                // Créer un nouveau document Word
                Word.Document doc = wordApp.Documents.Add();

                // Insérer un tableau dans le document Word
                Word.Table table = doc.Tables.Add(doc.Range(), dataachat.Rows.Count + 2, dataachat.Columns.Count);

                // Appliquer des bordures à l'extérieur et à l'intérieur du tableau
                table.Borders.OutsideLineStyle = Word.WdLineStyle.wdLineStyleSingle;
                table.Borders.InsideLineStyle = Word.WdLineStyle.wdLineStyleSingle;

                // Insérer le texte "Impression Employes" dans la première cellule du tableau
                Word.Cell titleCell = table.Cell(1, 1);
                titleCell.Range.Text = "Impression Employes";
                titleCell.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
                titleCell.Range.ParagraphFormat.SpaceBefore = 0;
                titleCell.Range.ParagraphFormat.SpaceAfter = 0;
                titleCell.Range.Font.Size = 14; // Taille de la police
                titleCell.Range.Font.Bold = 1; // Gras

                // Fusionner les cellules pour créer une seule cellule pour le titre
                titleCell.Merge(table.Cell(1, dataachat.Columns.Count));

                // Remplir la deuxième ligne du tableau avec les en-têtes des colonnes
                for (int col = 0; col < dataachat.Columns.Count; col++)
                {
                    table.Cell(2, col + 1).Range.Text = dataachat.Columns[col].HeaderText;
                }

                // Remplir les données du DataGridView dans le tableau
                for (int row = 0; row < dataachat.Rows.Count; row++)
                {
                    for (int col = 0; col < dataachat.Columns.Count; col++)
                    {
                        var cellValue = dataachat.Rows[row].Cells[col].Value;
                        table.Cell(row + 3, col + 1).Range.Text = cellValue != null ? cellValue.ToString() : string.Empty;
                    }
                }

                // Ajuster la taille du tableau pour qu'elle s'adapte à la page
                table.AutoFitBehavior(Word.WdAutoFitBehavior.wdAutoFitContent);

                // Demander à l'utilisateur de spécifier le chemin du fichier Word
                SaveFileDialog saveFileDialog = new SaveFileDialog();
                saveFileDialog.Filter = "Fichiers Word|*.docx";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveFileDialog.FileName;
                    doc.SaveAs2(filePath);

                    // Ouvrir le document Word
                    wordApp.Visible = true;

                    MessageBox.Show("Le contenu du DataGridView a été copié dans le document Word et ouvert.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Une erreur s'est produite : " + ex.Message);
            }
            finally
            {
                // Fermer Word si nécessaire
                // wordApp.Quit();
            }
        }



        private void validationParToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void dataachat_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }
        private Image ResizeImage(Image image, int width, int height)
        {
            var destRect = new Rectangle(0, 0, width, height);
            var destImage = new Bitmap(width, height);

            destImage.SetResolution(image.HorizontalResolution, image.VerticalResolution);

            using (var graphics = Graphics.FromImage(destImage))
            {
                graphics.CompositingMode = System.Drawing.Drawing2D.CompositingMode.SourceCopy;
                graphics.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                using (var wrapMode = new System.Drawing.Imaging.ImageAttributes())
                {
                    wrapMode.SetWrapMode(System.Drawing.Drawing2D.WrapMode.TileFlipXY);
                    graphics.DrawImage(image, destRect, 0, 0, image.Width, image.Height, GraphicsUnit.Pixel, wrapMode);
                }
            }

            return destImage;
        }

        private void picturedesse_Click(object sender, EventArgs e)
        {

        }

        private void prixachat_TextChanged(object sender, EventArgs e)
        {
            benefice();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string creditCardNumber = produiteee.Text;
            string prix = label1.Text;

            // Créer une instance du formulaire cart et passer la valeur du TextBox
            cart b = new cart();
            b.CreditCardNumber = creditCardNumber;
            b.prix = prix;
            b.ShowDialog();
            this.Hide();
        }
    }
}
