using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Microsoft.Data.SqlClient;

namespace AgriTech_Village.Model
{
    public class Logins
    {
        SqlDbDataAccess sda = new SqlDbDataAccess();

        public void AddLogin(Login login)
        {
            SqlCommand cmd = sda.GetQuery("INSERT INTO Login (UserId, Password, Role, SecurityAns) VALUES (@userId, @password, @role, @securityAns);");
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@userId", login.UserId);
            cmd.Parameters.AddWithValue("@password", login.Password);
            cmd.Parameters.AddWithValue("@role", login.Role);
            cmd.Parameters.AddWithValue("@securityAns", login.SecurityAns);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public void DeleteLogin(string userId)
        {
            SqlCommand cmd = sda.GetQuery("DELETE FROM Login WHERE userId=@userId");
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.AddWithValue("@userId", userId);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }
       

        public void UpdateLogin(Login login)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Login SET password=@password, role=@role, securityAns=@securityAns WHERE userId=@userId");
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@userId", login.UserId);
            cmd.Parameters.AddWithValue("@password", login.Password);
            cmd.Parameters.AddWithValue("@role", login.Role);
            cmd.Parameters.AddWithValue("@securityAns", login.SecurityAns);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }
        public Login SearchLogin(string userId, string password)
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Login WHERE userId=@userId AND password=@password");
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.Parameters.AddWithValue("@password", password);

            List<Login> loginList = GetData(cmd);

            if (loginList.Count > 0)
            {
                return loginList[0];
            }
            else
            {
                return null;
            }
        }

        public void UpdateLastLogin(string userId)
        {
            SqlCommand cmd = sda.GetQuery("UPDATE Login SET LastLogin=@lastLogin WHERE userId=@userId");
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.AddWithValue("@userId", userId);
            cmd.Parameters.AddWithValue("@lastLogin", DateTime.Now);

            cmd.Connection.Open();
            cmd.ExecuteNonQuery();
            cmd.Connection.Close();
        }

        public bool UpdatePassword(string userId, string newPassword)
        {
            try
            {
                SqlCommand cmd = sda.GetQuery("UPDATE Login SET Password=@password WHERE UserId=@userId");
                cmd.CommandType = CommandType.Text;

                cmd.Parameters.AddWithValue("@userId", userId);
                cmd.Parameters.AddWithValue("@password", newPassword);

                cmd.Connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                cmd.Connection.Close();

                return rowsAffected > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        

        public List<Login> GetAllLogin()
        {
            SqlCommand cmd = sda.GetQuery("SELECT * FROM Login");
            cmd.CommandType = CommandType.Text;
            return GetData(cmd);
        }

        public List<Login> GetData(SqlCommand cmd)
        {
            cmd.Connection.Open();
            SqlDataReader sdr = cmd.ExecuteReader();

            List<Login> loginList = new List<Login>();

            using (sdr)
            {
                while (sdr.Read())
                {
                    Login l = new Login();
                    l.UserId = sdr.GetString(0);
                    l.Password = sdr.GetString(1);
                    l.Role = sdr.GetInt32(2);
                    l.SecurityAns = sdr.IsDBNull(3) ? "" : sdr.GetString(3);

                    loginList.Add(l);
                }

                sdr.Close();
            }

            cmd.Connection.Close();
            return loginList;
        }
    }
}
