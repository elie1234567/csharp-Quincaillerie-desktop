using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using Word = Microsoft.Office.Interop.Word;



namespace restaurantelie30170
{
    public partial class payment : Form
    {


        public payment()
        {
            InitializeComponent();
        }

        private void quantiteent_TextChanged(object sender, EventArgs e)
        {

        }

        public void rafrachi()
        {
            try
            {
                string sql = "datasource=localhost;username=root;password=;database=quainquallerie";
                string query = "SELECT * FROM  commandes";
                MySqlConnection con = new MySqlConnection(sql);
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataAdapter adp = new MySqlDataAdapter();
                adp.SelectCommand = cmd;
                DataTable tb = new DataTable();
                adp.Fill(tb);
                guna2DataGridcommand.DataSource = tb;


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {

        }
        public void rafrachie()
        {
            try
            {
                string sql = "datasource=localhost;username=root;password=;database=quainquallerie";
                string query = "SELECT * FROM  payment";
                MySqlConnection con = new MySqlConnection(sql);
                MySqlCommand cmd = new MySqlCommand(query, con);
                MySqlDataAdapter adp = new MySqlDataAdapter();
                adp.SelectCommand = cmd;
                DataTable tb = new DataTable();
                adp.Fill(tb);
                guna2DataGridViewpayer.DataSource = tb;


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2DataGridcommand_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public void effacer()
        {
            if (((string.IsNullOrEmpty(idcom.Text)) && (string.IsNullOrEmpty(idcom.Text))))
            {
                MessageBox.Show("enter id ...");
                return;
            }
            else
            {
                string connection = "datasource=localhost;username=root;password=;database=quainquallerie";
                string query = "DELETE FROM commandes WHERE command_id='" + this.idcom.Text + "'";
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
                rafrachi();
            }
        }

        private void payment_Load(object sender, EventArgs e)
        {
            rafrachi();
            AfficherDateEtHeureActuelles();
            rafrachie();
            re();
        }

        private void idcom_TextChanged(object sender, EventArgs e)
        {

        }
        private void AfficherDateEtHeureActuelles()
        {
            // Obtenir la date et l'heure actuelles
            DateTime maintenant = DateTime.Now;

            // Afficher la date et l'heure sur le label
            daty.Text = maintenant.ToString();
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
            // Mise à jour de l'heure dans le label
            // heu.Text = DateTime.Now.ToString("HH:mm:ss");
        }
        private void Calculercomm()
        {
            int valeurNumeric = (int)guna2NumericUpDown1.Value;
            int valeurTextbox;

            // Vérifie si le contenu de prixachata est un entier valide
            if (int.TryParse(prixcomm.Text, out valeurTextbox))
            {
                int calcul = valeurNumeric * valeurTextbox;
                labelcommande.Text = calcul.ToString();
            }
        }

        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void guna2DataGridcommand_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            idcom.Text = guna2DataGridcommand.SelectedRows[0].Cells[0].Value.ToString();
            emailcom.Text = guna2DataGridcommand.SelectedRows[0].Cells[6].Value.ToString();
            produitcom.Text = guna2DataGridcommand.SelectedRows[0].Cells[2].Value.ToString();
            guna2NumericUpDown1.Text = guna2DataGridcommand.SelectedRows[0].Cells[3].Value.ToString();
            prixcomm.Text = guna2DataGridcommand.SelectedRows[0].Cells[4].Value.ToString();
            dateTimePicker1.Text = guna2DataGridcommand.SelectedRows[0].Cells[5].Value.ToString();
        }

        private void prixcomm_TextChanged(object sender, EventArgs e)
        {
            Calculercomm();
        }

        private void guna2NumericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            Calculercomm();
        }

        private void guna2ImageButton3_Click(object sender, EventArgs e)
        {
            try
            {

                if (string.IsNullOrEmpty(idcom.Text))
                {
                    MessageBox.Show("Entrer le code dans le champ vide");
                }
                else
                {
                    string sql = "datasource=localhost;username=root;password=;database=quainquallerie";
                    string query = "SELECT * FROM commandes WHERE command_id='" + this.idcom.Text + "'";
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
                        string resul = row["email"].ToString();
                        string kay = row["idclit"].ToString();
                        string resu = row["quantiter"].ToString();
                        string resa = row["prix"].ToString();
                        string resi = row["date_comm"].ToString();
                        // Remplacez "nom" par le nom de la colonne souhaitée
                        emailcom.Text = kay;
                        produitcom.Text = resul;
                        guna2NumericUpDown1.Text = resu;
                        prixcomm.Text = resa;
                        dateTimePicker1.Text = resi;

                        // Remplacez "textBox1" par le nom de votre TextBox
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

        private void daty_Click(object sender, EventArgs e)
        {

        }

        private void heure_Click(object sender, EventArgs e)
        {

        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2GradientCircleButton4_Click(object sender, EventArgs e)
        {
            this.Hide();
            cart m = new cart();
            m.ShowDialog();
            
        }
        public void insert()
        {


        }
        private void enrgistrebtn_Click(object sender, EventArgs e)
        {

            if (idcom.Text.Trim().Length < 1)
            {
                MessageBox.Show("textbox is empty ");
                return;

            }

            if (emailcom.Text.Trim().Length < 1)
            {
                MessageBox.Show("textbox is empty ");
                return;

            }
            if (produitcom.Text.Trim().Length < 1)
            {
                MessageBox.Show("slot name is empty ");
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
            if (labelcommande.Text.Trim().Length < 1)
            {
                MessageBox.Show("slot name is empty ");
                return;

            }



            if (enrgistrebtn.Text == "enregistrer")
            {


                vente dt = new vente(idcom.Text.Trim(), emailcom.Text.Trim(), produitcom.Text.Trim(), prixcomm.Text.Trim(), guna2NumericUpDown1.Text.Trim(), dateTimePicker1.Text.Trim(), labelcommande.Text.Trim());
                dbpayer.addp(dt);
                rafrachie();
                re();
                effacer();
                lekazozy();

            }
        }

        private void guna2DataGridViewpayer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        public void re()
        {
            double somme = 0.0;

            foreach (DataGridViewRow row in guna2DataGridViewpayer.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && cell.Value is double) // Vérifier si la cellule contient une valeur numérique
                    {
                        somme += (double)cell.Value;
                    }
                }
            }

            tota.Text = "La somme des prix total sont: " + somme.ToString();

        }

        private void editbtn_Click(object sender, EventArgs e)
        {
            this.Hide();
            historique hi = new historique();
            hi.ShowDialog();

        }
        public void lekazozy()
        {

            if (((string.IsNullOrEmpty(idcom.Text)) && (string.IsNullOrEmpty(emailcom.Text))) || (string.IsNullOrEmpty(produitcom.Text)) || (string.IsNullOrEmpty(prixcomm.Text)) || (string.IsNullOrEmpty(guna2NumericUpDown1.Text) || (string.IsNullOrEmpty(dateTimePicker1.Text)))|| (string.IsNullOrEmpty(labelcommande.Text)))
            {
                MessageBox.Show("fenoy ny banga tompoko azafady...");
                return;
            }
            else
            {
                string connection = "datasource=localhost;username=root;password=;database=quainquallerie";
                string query = "INSERT INTO  historique(command_idp,emailp,produitp,prixp,quantitep,datep,totale)VALUES('" + this.idcom.Text + "','" + this.emailcom.Text + "','" + this.produitcom.Text + "','" + this.prixcomm.Text + "','" + this.guna2NumericUpDown1.Text + "','" + this.dateTimePicker1.Text + "','" + this.labelcommande.Text + "')";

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

        private void button2_Click(object sender, EventArgs e)
        {
            ExportDataGridViewToWord(guna2DataGridViewpayer);


        }

public void ExportDataGridViewToWord(DataGridView guna2DataGridViewpayer)
    {
        Word.Application wordApp = new Word.Application();
        try
        {
            // Créer un nouveau document Word
            Word.Document doc = wordApp.Documents.Add();

            // Insérer un tableau dans le document Word
            Word.Table table = doc.Tables.Add(doc.Range(), guna2DataGridViewpayer.Rows.Count + 2, guna2DataGridViewpayer.Columns.Count);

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
            titleCell.Merge(table.Cell(1, guna2DataGridViewpayer.Columns.Count));

            // Remplir la deuxième ligne du tableau avec les en-têtes des colonnes
            for (int col = 0; col < guna2DataGridViewpayer.Columns.Count; col++)
            {
                table.Cell(2, col + 1).Range.Text = guna2DataGridViewpayer.Columns[col].HeaderText;
            }

            // Remplir les données du DataGridView dans le tableau
            for (int row = 0; row < guna2DataGridViewpayer.Rows.Count; row++)
            {
                for (int col = 0; col < guna2DataGridViewpayer.Columns.Count; col++)
                {
                    var cellValue = guna2DataGridViewpayer.Rows[row].Cells[col].Value;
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


    private void tota_Click(object sender, EventArgs e)
        {

        }

        private void guna2Panel2_Paint(object sender, PaintEventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            achat a = new achat();
            a.ShowDialog();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

        }

        private void emailcom_TextChanged(object sender, EventArgs e)
        {

        }

        private void rechercheboi_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            string creditCardNumber = produitcom.Text;
            string prix = labelcommande.Text;
            string idc = idcom.Text;

            Form2 b = new Form2();
            b.CreditCardNumber = creditCardNumber;
            b.prix = prix;
            b.idc = idc;
            b.ShowDialog();
            this.Hide();

        }
    }
}