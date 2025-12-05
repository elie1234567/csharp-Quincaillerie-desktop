using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace restaurantelie30170
{
    internal class dbpieces
    {
       
        private Classdese dess;
        private string connectionString = dbconnection.connexionString;
        public static MySqlConnection GetConnection()
        {
            string sql = "datasource=localhost;username=root;password=;database=quainquallerie";
            MySqlConnection conn = new MySqlConnection(sql);
            try
            {
                conn.Open();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(" Mysql connection\n" + ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            return conn;

        }
       
        public static void displayandSearch(string query, DataGridView dgv)
        {
            string sql = query;
            MySqlConnection con = GetConnection();
            MySqlCommand cmd = new MySqlCommand(sql, con);
            MySqlDataAdapter adp = new MySqlDataAdapter(cmd);
            DataTable tbl = new DataTable();
            adp.Fill(tbl);
            dgv.DataSource = tbl;
            con.Close();
        }
        public static void displayanddentrer(string query, DataGridView dgv)
        {
            string sql = query;
            MySqlConnection con = GetConnection();
            MySqlCommand cmd = new MySqlCommand(sql, con);
            MySqlDataAdapter adp = new MySqlDataAdapter(cmd);
            DataTable tbl = new DataTable();
            adp.Fill(tbl);
            dgv.DataSource = tbl;
            con.Close();
        }

        internal static void addentrer(entreer dt)
        {
            string sql = "INSERT INTO product_pieces VALUES(NULL,@art,@quant,@prix)";
            MySqlConnection con = GetConnection();
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add("@art", MySqlDbType.VarChar).Value = dt.v1;
            cmd.Parameters.Add("@quant", MySqlDbType.Int32).Value = Convert.ToInt32(dt.v2);
            cmd.Parameters.Add("@prix", MySqlDbType.Int32).Value = Convert.ToInt32(dt.v3);
           
            try
            {
                cmd.ExecuteNonQuery();


                MessageBox.Show("add Succefully ", "information", MessageBoxButtons.OK, MessageBoxIcon.Information);



            }
            catch (MySqlException ex)
            {
                MessageBox.Show(" not insert\n" + ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            con.Close();
        }

        internal void CreateentrtItem(string noment, int quantitent, int prixd, Image image)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                int targetWidth = 800;  // Choisissez une largeur appropriée
                int targetHeight = 600; // Choisissez une hauteur appropriée
                                        // Redimensionner l'image et la convertir en tableau d'octets
                byte[] imageData = ResizeImageAndConvertToByteArray(image, targetWidth, targetHeight);
                //    // Convertir l'image en tableau d'octets
                //byte[] imageData = ImageToByteArray(image);



                string query = "INSERT INTO product_pieces( articlep,quantitep,prixep,imagep) VALUES (@articleboi,@quantiteboi,@prixboi,@imageData)";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@articleboi", noment);
                command.Parameters.AddWithValue("@quantiteboi", quantitent);
                command.Parameters.AddWithValue("@prixboi", prixd);
                command.Parameters.AddWithValue("@imageData", imageData);

                command.ExecuteNonQuery();
            }
        }

        private byte[] ResizeImageAndConvertToByteArray(Image image, int targetWidth, int targetHeight)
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

        internal void UpdatedentreItem(int id, string articleee, int quantiteee, int prixee, Image image)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                if (image != null)
                {
                    using (Image tempImage = new Bitmap(image))
                    {
                        int targetWidth = 800;
                        int targetHeight = 600;

                        // Redimensionner l'image et la convertir en tableau d'octets
                        byte[] imageData = ResizeImageAndConvertToByteArray(tempImage, targetWidth, targetHeight);

                        string query = "UPDATE product_pieces SET articlep = @article,quantitep=@quantite,prixep =@prix,imagep =@imageData WHERE idp=@id";
                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@article", articleee);
                            command.Parameters.AddWithValue("@quantite", quantiteee);
                            command.Parameters.AddWithValue("@prix", prixee);
                            command.Parameters.AddWithValue("@imageData", imageData);
                            command.Parameters.AddWithValue("@id", id);

                            command.ExecuteNonQuery();
                        }
                    }
                }
                else
                {
                    // Si image est null, effectuez la mise à jour sans l'image
                    string query = "UPDATE product_pieces SET articlep = @article, quantitep = @quantite, prixep = @prix WHERE idp = @id";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@article", articleee);
                        command.Parameters.AddWithValue("@quantite", quantiteee);
                        command.Parameters.AddWithValue("@prix", prixee);
                        command.Parameters.AddWithValue("@id", id);

                        command.ExecuteNonQuery();
                    }
                }
            }
        }
    }
  }

    

