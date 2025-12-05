using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using System.Globalization;

namespace restaurantelie30170
{
    internal class dbpayer
    {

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

        internal static void addp(vente dt)
        {
            string sql = "INSERT INTO payment (command_idp,emailp,produitp,prixp,quantitep,datep,totale) VALUES (@command_idpe, @emailpe, @produitpe, @prixpe, @quantitepe, @datepe, @totalee)";
            MySqlConnection con = GetConnection();
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add("@command_idpe", MySqlDbType.Double).Value = Convert.ToDouble(dt.v1);
            cmd.Parameters.Add("@emailpe", MySqlDbType.VarChar).Value = dt.v2;
            cmd.Parameters.Add("@produitpe", MySqlDbType.VarChar).Value = dt.v3;
            cmd.Parameters.Add("@prixpe", MySqlDbType.Double).Value = Convert.ToDouble(dt.v4, CultureInfo.InvariantCulture);
            cmd.Parameters.Add("@quantitepe", MySqlDbType.Double).Value = Convert.ToDouble(dt.v5);
            cmd.Parameters.Add("@datepe", MySqlDbType.DateTime).Value = DateTime.Parse(dt.v6);
            cmd.Parameters.Add("@totalee", MySqlDbType.Double).Value = Convert.ToDouble(dt.v7, CultureInfo.InvariantCulture);

            try
            {
                cmd.ExecuteNonQuery();
                MessageBox.Show("add Successfully", "information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (MySqlException ex)
            {
                MessageBox.Show("Failed to insert\n" + ex.Message, "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }

        }
    }
}