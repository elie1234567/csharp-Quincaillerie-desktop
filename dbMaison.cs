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
    internal class dbMaison
    {
        private Classboi boi;
        private string connectionString = dbconnection.connexionString; // Chaîne de connexion MySQL

        public dbMaison()
        {
        }

        public dbMaison(string connectionString)
        {
            this.connectionString = connectionString;
            //bindingSource = new BindingSource();

        }
        public static void displayandSearchboiss(string query, DataGridView dgv)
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

        private static MySqlConnection GetConnection()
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

        public void CreateboiItem(string nom, int quantite, int prix, Image image)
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



                string query = "INSERT INTO product_maisons ( articlem, quantitem, prixem, imagem) VALUES (@articleboi, @quantiteboi, @prixboi,@imageData)";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@articleboi", nom);
                command.Parameters.AddWithValue("@quantiteboi", quantite);
                command.Parameters.AddWithValue("@prixboi", prix);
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

        

        // boissons.UpdateboiItem(articlee, quantitee, prixe, Pictureage.Image);
        public void UpdateboiItem(int id, string articlee, int quantitee, int prixe, Image image)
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

                        string query = "UPDATE product_maisons SET articlem = @article,quantitem=@quantite,prixem =@prix,imagem =@imageData WHERE idm=@id";
                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@article", articlee);
                            command.Parameters.AddWithValue("@quantite", quantitee);
                            command.Parameters.AddWithValue("@prix", prixe);
                            command.Parameters.AddWithValue("@imageData", imageData);
                            command.Parameters.AddWithValue("@id", id);

                            command.ExecuteNonQuery();
                        }
                    }
                }
                else
                {
                    // Si image est null, effectuez la mise à jour sans l'image
                    string query = "UPDATE product_maisons SET articlem = @article, quantitem = @quantite, prixem = @prix WHERE idm = @id";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@article", articlee);
                        command.Parameters.AddWithValue("@quantite", quantitee);
                        command.Parameters.AddWithValue("@prix", prixe);
                        command.Parameters.AddWithValue("@id", id);

                        command.ExecuteNonQuery();
                    }
                }
            }
        }

        internal void DeleteItem(int idboii)
        {
            using (var connection = new MySqlConnection(connectionString))
            {
                connection.Open();

                // Demander confirmation à l'utilisateur

                // L'utilisateur a confirmé, exécuter la suppression
                string query = "DELETE FROM product_maisons WHERE idm = @idboii";
                MySqlCommand command = new MySqlCommand(query, connection);

                command.Parameters.AddWithValue("@idboii",idboii);

                command.ExecuteNonQuery();

            }
        }

        internal Classboi getOneMenu(int Id)
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    MySqlCommand cmd = new MySqlCommand();
                    cmd.CommandText = "SELECT * FROM product_maisons WHERE idm = @id";
                    cmd.Connection = conn;
                    cmd.CommandType = CommandType.Text;
                    cmd.Parameters.AddWithValue("@id", Id);

                    boi = new Classboi();
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            boi.idboi = Convert.ToInt32(reader["idm"]);
                            boi.articleboi = reader["articlem"].ToString();
                            boi.quantiteboi = reader["quantitem"].ToString();
                            boi.prixboi = reader["prixem"].ToString();
                            byte[] imageData = (byte[])reader["imagem"];
                           boi.Image = ByteArrayToImage(imageData);
                            

                        }
                    }
                    return boi;
                }
            }
            catch (MySqlException ex)
            {
                return null;
            }
        }

        private Image ByteArrayToImage(byte[] byteArray)
        {
            using (MemoryStream ms = new MemoryStream(byteArray))
            {
                return Image.FromStream(ms);
            }
        }
    }
}
