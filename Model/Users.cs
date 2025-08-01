using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AgriTech_Village.Model
{
    public class Users
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void AddUser(User user)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO Users (UserId, Name, Gender, Age,JoinDate, Salary) VALUES (@userId, @name, @gender, @age, @joinDate, @salary);");
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@userId", user.UserId);
            cmd.Parameters.AddWithValue("@name", user.Name);
            cmd.Parameters.AddWithValue("@gender", user.Gender ?? "");
            cmd.Parameters.AddWithValue("@age", user.Age);
            cmd.Parameters.AddWithValue("@joinDate", user.JoinDate);
            cmd.Parameters.AddWithValue("@salary", user.Salary);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void UpdateUser(User user)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Users SET Name=@name, Gender=@gender, Age=@age, Salary=@salary WHERE UserId=@userId");
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@userId", user.UserId);
            cmd.Parameters.AddWithValue("@name", user.Name);
            cmd.Parameters.AddWithValue("@gender", user.Gender ?? "");
            cmd.Parameters.AddWithValue("@age", user.Age);
            cmd.Parameters.AddWithValue("@salary", user.Salary);
            

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        

        public User GetUserById(string userId)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Users WHERE UserId=@userId");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@userId", userId);

            List<User> userList = GetData(cmd);
            return userList.Count > 0 ? userList[0] : null;
        }

        public List<User> GetAllUsers()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Users ");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<User> GetUsersByRole(int role)
        {
            SqlCommand cmd = sda.GetQuery("SELECT u.* FROM Users u INNER JOIN Login l ON u.userId = l.userId WHERE l.Role=@role");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@role", role);
            return GetData(cmd);
        }
        public void DeleteUser(string userId)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM Users WHERE UserId=@userId");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@userId", userId);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        

        private List<User> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader sdr = cmd.ExecuteReader();

            List<User> userList = new List<User>();

            using (sdr)
            {
                while (sdr.Read())
                {
                    User u = new User();
                    u.UserId = sdr.GetString(0);
                    u.Name = sdr.GetString(1);
                    u.Gender = sdr.IsDBNull(2) ? "" : sdr.GetString(2);
                    u.Age = sdr.IsDBNull(3) ? 0 : sdr.GetInt32(3);
                    u.JoinDate = sdr.GetDateTime(7);
                    u.Salary = sdr.GetDecimal(8);
                   

                    userList.Add(u);
                }
                sdr.Close();
            }

            cmd.Connection.Close();
            return userList;
        }
    }
} 