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
    internal class dbrevoiture
    {
        private classrep rep;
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

        internal void CreaterepItem(string nome, int quantitee, int prixee, Image image)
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



                string query = "INSERT INTO productvoitures( articlev,quantitev,prixev,imagev) VALUES (@articlerep, @quantiterep, @prixrep,@imageData)";
                MySqlCommand command = new MySqlCommand(query, connection);
                command.Parameters.AddWithValue("@articlerep", nome);
                command.Parameters.AddWithValue("@quantiterep", quantitee);
                command.Parameters.AddWithValue("@prixrep", prixee);
                command.Parameters.AddWithValue("@imageData",imageData);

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

        internal void UpdaterepItem(int id, string articlee, int quantitee, int prixe, Image image)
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

                        string query = "UPDATE productvoitures SET articlev = @article,quantitev=@quantite,prixev =@prix,imagev =@imageData WHERE idv=@id";
                        using (MySqlCommand command = new MySqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@article",articlee);
                            command.Parameters.AddWithValue("@quantite",quantitee);
                            command.Parameters.AddWithValue("@prix", prixe);
                            command.Parameters.AddWithValue("@imageData",imageData);
                            command.Parameters.AddWithValue("@id", id);

                            command.ExecuteNonQuery();
                        }
                    }
                }
                else
                {
                    // Si image est null, effectuez la mise à jour sans l'image
                    string query = "UPDATE productvoitures SET articlev = @article, quantitev = @quantite, prixev = @prix WHERE idv = @id";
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
    }
}
