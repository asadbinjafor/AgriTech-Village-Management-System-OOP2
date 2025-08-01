using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AgriTech_Village.Model;

namespace AgriTech_Village.Controller
{
    public class LoginController
    {
        Logins lgs = new Logins();
        public void AddLogin(Login login)
        {
            lgs.AddLogin(login);
        }
        public void UpdateLogin(Login login)
        {
            lgs.UpdateLogin(login);
        }
        public void DeleteLogin(string userId)
        {
            lgs.DeleteLogin(userId);
        }
        public Login SearchLogin(string userId, string password)
        {
            Login login = lgs.SearchLogin(userId, password);
            return login;
        }

        public List<Login> GetAllLogins()
        {
            List<Login> logins = lgs.GetAllLogin();
            return logins;
        }

        public bool ValidateLogin(string userId, string password)
        {
            Login login = lgs.SearchLogin(userId, password);
            if (login != null)
            {
                lgs.UpdateLastLogin(userId);
                return true;
            }
            return false;
        }

        public int GetUserRole(string userId)
        {
            List<Login> allLogins = lgs.GetAllLogin();
            Login userLogin = allLogins.FirstOrDefault(l => l.UserId == userId);
            return userLogin?.Role ?? 0;
        }

        public string GetUserRoleString(int role)
        {
            switch (role)
            {
                case 1: return "Admin";
                case 2: return "Manager";
                case 3: return "Farmer";
                default: return "Unknown";
            }
        }

        public Login GetLoginByUserId(string userId)
        {
            List<Login> allLogins = lgs.GetAllLogin();
            return allLogins.FirstOrDefault(l => l.UserId == userId);
        }

        public bool UpdatePassword(string userId, string newPassword)
        {
            return lgs.UpdatePassword(userId, newPassword);
        }

    }
}
