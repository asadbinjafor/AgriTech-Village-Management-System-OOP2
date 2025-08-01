using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AgriTech_Village.Model
{
    public class SqlDbDataAccess
    {
        private const string connectionString = @"Data Source=ASAD\SQLEXPRESS;Initial Catalog=torikul;Integrated Security=True;Encrypt=False;Trust Server Certificate=True";

        // private const string connectionString = @"Data Source=LAPTOP-L96K20QC\SQLEXPRESS;Initial Catalog=Torikul;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
       
        //  private const string connectionString = @"Data Source=DESKTOP-2MR1SF5\SQLEXPRESS;Initial Catalog=Agri_Vill;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
        public SqlCommand GetQuery(string query)
        {
            try
            {
                var connection = new SqlConnection(connectionString);
                SqlCommand cmd = new SqlCommand(query);
                cmd.Connection = connection;
                return cmd;
            }
            catch (Exception ex)
            {
                throw new Exception($"Database connection failed: {ex.Message}");
            }
        }

        public bool TestConnection()
        {
            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
