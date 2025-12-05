using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;

namespace restaurantelie30170
{
    public partial class historique : Form
    {
        string connectionString = "datasource=localhost;username=root;password=;database=quainquallerie";
        private MySqlCommand command;
        private MySqlDataAdapter adapter;
        private DataTable dataTable;

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }

        public historique()
        {
            InitializeComponent();
        }

        private void historique_Load(object sender, EventArgs e)
        {
            LblJour.Text = rapportjours().ToString();
            lblSem.Text = RapportHebdomadaire().ToString();
            lblMoi.Text = RapportMensual().ToString();
            SeconnecterPayerJour();
            historiqueeee();
            ree();
        }

        public void ree()
        {
            double somme = 0.0;

            foreach (DataGridViewRow row in historiquedatagridview.Rows)
            {
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null && double.TryParse(cell.Value.ToString(), out double cellValue))
                    {
                        somme += cellValue;
                    }
                }
            }

            totaly.Text = "La somme des prix est : " + somme.ToString();
        }

        public double rapportjours()
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    DateTime dateNow = DateTime.Today;

                    string query = "SELECT sum(totale) FROM payment WHERE datep = @dateAchat";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@dateAchat", dateNow);

                    object result = cmd.ExecuteScalar();
                    return result != null && result != DBNull.Value ? Convert.ToDouble(result) : 0.0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message);
                return 0.0;
            }
        }

        public void SeconnecterPayerJour()
        {
            try
            {
                using (MySqlConnection con = GetConnection())
                {
                    DateTime dateNow = DateTime.Today;
                    string query = "SELECT * FROM payment WHERE datep = @DateNow";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@DateNow", dateNow);

                    adapter = new MySqlDataAdapter(cmd);
                    dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewRapport.DataSource = dataTable;
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void SeconnecterPayerSemaine()
        {
            try
            {
                using (MySqlConnection con = GetConnection())
                {
                    DateTime dateDebutSemaine = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek - 6);
                    DateTime dateFinSemaine = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);

                    string query = "SELECT * FROM payment WHERE datep >= @DateDebut AND datep <= @DateFin";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@DateDebut", dateDebutSemaine);
                    cmd.Parameters.AddWithValue("@DateFin", dateFinSemaine);

                    adapter = new MySqlDataAdapter(cmd);
                    dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewRapport.DataSource = dataTable;
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public void SeconnecterPayerMois()
        {
            try
            {
                using (MySqlConnection con = GetConnection())
                {
                    DateTime dateDebutMois = new DateTime(DateTime.Today.Year, DateTime.Today.Month - 1, 1);
                    DateTime dateFinMois = dateDebutMois.AddMonths(1).AddDays(-1);

                    string query = "SELECT * FROM payment WHERE datep >= @DateDebut AND datep <= @DateFin";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@DateDebut", dateDebutMois);
                    cmd.Parameters.AddWithValue("@DateFin", dateFinMois);

                    adapter = new MySqlDataAdapter(cmd);
                    dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewRapport.DataSource = dataTable;
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        public double RapportHebdomadaire()
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    DateTime dateDebutSemaine = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek - 6);
                    DateTime dateFinSemaine = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);

                    string query = "SELECT sum(totale) FROM payment WHERE datep >= @DateDebut AND datep <= @DateFin";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DateDebut", dateDebutSemaine);
                    cmd.Parameters.AddWithValue("@DateFin", dateFinSemaine);

                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result != null && result != DBNull.Value ? Convert.ToDouble(result) : 0.0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message);
                return 0.0;
            }
        }

        public double RapportMensual()
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    DateTime dateDebutMois = new DateTime(DateTime.Today.Year, DateTime.Today.Month - 1, 1);
                    DateTime dateFinMois = dateDebutMois.AddMonths(1).AddDays(-1);

                    string query = "SELECT sum(totale) FROM payment WHERE datep >= @DateDebut AND datep <= @DateFin";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@DateDebut", dateDebutMois);
                    cmd.Parameters.AddWithValue("@DateFin", dateFinMois);

                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    return result != null && result != DBNull.Value ? Convert.ToDouble(result) : 0.0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur: " + ex.Message);
                return 0.0;
            }
        }

        private void lblMoi_Click(object sender, EventArgs e)
        {
            SeconnecterPayerMois();
        }

        private void LblJour_Click(object sender, EventArgs e)
        {
            SeconnecterPayerJour();
        }

        private void lblSem_Click(object sender, EventArgs e)
        {
            SeconnecterPayerSemaine();
        }

        public void historiqueeee()
        {
            try
            {
                using (MySqlConnection conn = GetConnection())
                {
                    conn.Open();
                    string query = "SELECT `id_histo` as '#ID', `command_idp` as 'id_commande', `emailp`, `produitp`, `prixp`, `quantitep`, `datep`, `totale` FROM historique";
                    command = new MySqlCommand(query, conn);
                    adapter = new MySqlDataAdapter(command);
                    dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    historiquedatagridview.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Une erreur est survenue : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(lilibe.Text))
                {
                    MessageBox.Show("Veuillez entrer l'ID dans le champ vide.");
                    return;
                }

                using (MySqlConnection con = GetConnection())
                {
                    string query = "SELECT * FROM historique WHERE id_histo = @IdHisto";
                    MySqlCommand cmd = new MySqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@IdHisto", lilibe.Text);

                    adapter = new MySqlDataAdapter(cmd);
                    dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    historiquedatagridview.DataSource = dataTable;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void menuToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            cart menu = new cart();
            menu.ShowDialog();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void parDefautToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
    }
}
