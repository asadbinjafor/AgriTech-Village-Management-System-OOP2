using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;
namespace AgriTech_Village.Model
{
    public class Farmers
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void AddFarmer(Farmer farmer)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO Farmer (FarmerId, Name, Gender, Age) VALUES (@farmerId, @name, @gender, @age);");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@farmerId", farmer.FarmerId);
            cmd.Parameters.AddWithValue("@name", farmer.Name);
            cmd.Parameters.AddWithValue("@gender", farmer.Gender);
            cmd.Parameters.AddWithValue("@age", farmer.Age);
            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }
    }
}
