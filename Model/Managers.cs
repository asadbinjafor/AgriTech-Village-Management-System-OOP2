using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AgriTech_Village.Model
{
    public class Managers
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void AddManager(Manager manager)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO Manager (ManagerId, Name, Gender, Age) VALUES (@managerId, @name, @gender, @age);");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@managerId", manager.ManagerId);
            cmd.Parameters.AddWithValue("@name", manager.Name);
            cmd.Parameters.AddWithValue("@gender", manager.Gender);
            cmd.Parameters.AddWithValue("@age", manager.Age);
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }
    }
}
