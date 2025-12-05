using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace restaurantelie30170
{
    internal class dbachate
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


    }

    internal static void addv(achate a)
        {

            string sql = "INSERT INTO achats (nom,produita,prixa,quantita,daty,totaly,prixachat,benefice)VALUES(@codecli,@produita,@prixa,@quantita,@daty,@totaly,@prixachat,@benefice)";
            MySqlConnection con = GetConnection();
            MySqlCommand cmd = new MySqlCommand(sql, con);
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add("@codecli", MySqlDbType.VarChar).Value = a.v1;
            cmd.Parameters.Add("@produita", MySqlDbType.VarChar).Value = a.v2;
            cmd.Parameters.Add("@prixa", MySqlDbType.VarChar).Value = Convert.ToInt32(a.v3);
            cmd.Parameters.Add("@quantita", MySqlDbType.Int32).Value = Convert.ToInt32(a.v4);
            cmd.Parameters.Add("@daty", MySqlDbType.Datetime).Value = DateTime.Parse(a.v5);
            cmd.Parameters.Add("@totaly", MySqlDbType.Double).Value = Convert.ToDouble(a.v6);
            cmd.Parameters.Add("@prixachat", MySqlDbType.Double).Value = Convert.ToDouble(a.v7);
            cmd.Parameters.Add("@benefice", MySqlDbType.Double).Value = Convert.ToDouble(a.v8);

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
    }
  }

