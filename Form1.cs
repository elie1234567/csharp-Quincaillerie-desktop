using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace restaurantelie30170
{
    public partial class Form1 : Form
    {
        public MySqlConnection Conn;
        private string server;
        private string database;
        private string uid;
        private string password;

        public Form1()
        {
            server = "localhost";
            database = "quainquallerie";
            uid = "root";
            password = "";
            string connString = $"SERVER={server};DATABASE={database};UID={uid};PASSWORD={password};";
            Conn = new MySqlConnection(connString);
            InitializeComponent();
        }

        private void guna2GradientPanel2_Paint(object sender, PaintEventArgs e)
        {
        }

        private void guna2HtmlLabel2_Click(object sender, EventArgs e)
        {
        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void guna2TextBox2_TextChanged(object sender, EventArgs e)
        {
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void adminbtn_Click(object sender, EventArgs e)
        {
            String user = nametext.Text;
            String pass = passwordtext.Text;
            if (IsLoginAdmin(user, pass))
            {
                MessageBox.Show($"Welcome {user} !");
                this.Hide();
                MenuForm form = new MenuForm(false);
                form.Show();
            }
            else
            {
                MessageBox.Show($"{user} does not exist or password is incorrect!");
            }
        }

        public bool IsLoginAdmin(string user, string pass)
        {
            string query = $"SELECT * FROM admins WHERE nomA='{user}' AND password='{pass}';";
            return ExecuteLoginQuery(query);
        }

        public bool IsLoginEmployee(string email, string name)
        {
            string query = $"SELECT * FROM employees WHERE email='{email}' AND nom='{name}';";
            return ExecuteLoginQuery(query);
        }

        public bool IsLoginSupplier(string email, string nom)
        {
            string query = $"SELECT * FROM fournisseurs WHERE email='{email}' AND nom='{nom}';";
            return ExecuteLoginQuery(query);
        }

        private bool ExecuteLoginQuery(string query)
        {
            try
            {
                if (OpenConnection())
                {
                    MySqlCommand cmd = new MySqlCommand(query, Conn);
                    MySqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        reader.Close();
                        Conn.Close();
                        return true;
                    }
                    else
                    {
                        reader.Close();
                        Conn.Close();
                        return false;
                    }
                }
                else
                {
                    Conn.Close();
                    return false;
                }
            }
            catch (Exception ex)
            {
                Conn.Close();
                return false;
            }
        }

        private bool OpenConnection()
        {
            try
            {
                Conn.Open();
                return true;
            }
            catch (MySqlException ex)
            {
                switch (ex.Number)
                {
                    case 0:
                        MessageBox.Show("Connection failed");
                        break;
                    case 1045:
                        MessageBox.Show("Server username or password is incorrect");
                        break;
                }
                return false;
            }
        }

        private void userbtn_Click(object sender, EventArgs e)
        {
        }

        private void employerLogin_Click(object sender, EventArgs e)
        {
            String email = nametext.Text;
            String name = passwordtext.Text;
            if (IsLoginEmployee(email, name))
            {
                MessageBox.Show($"Welcome {name} !");
                this.Hide();
                MenuForm form = new MenuForm(false);
                form.Show();
            }
            else
            {
                MessageBox.Show($"{email} does not exist or name is incorrect!");
            }
        }

        private void fournisseur_Click(object sender, EventArgs e)
        {
            String email = nametext.Text;
            String nom = passwordtext.Text;
            if (IsLoginSupplier(email, nom))
            {
                MessageBox.Show($"Welcome {nom} !");
               
                MenuForm form = new MenuForm(true);
                form.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show($"{email} does not exist or nom is incorrect!");
            }
        }
    }
}
