using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AgriTech_Village.Model
{
    public class Admins
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void AddAdmin(Admin admin)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO Admin (AdminId, Name, Gender, Age) VALUES (@adminId, @name, @gender, @age);");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@adminId", admin.AdminId);
            cmd.Parameters.AddWithValue("@name", admin.Name);
            cmd.Parameters.AddWithValue("@gender", admin.Gender);
            cmd.Parameters.AddWithValue("@age", admin.Age);
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }
    }
}
