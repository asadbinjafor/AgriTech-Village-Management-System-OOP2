using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AgriTech_Village.Model;

namespace AgriTech_Village.Controller
{
    public class UserController
    {
        Users users = new Users();
        Logins logins = new Logins();

        public void AddUser(User user)
        {
            users.AddUser(user);
        }

        public void UpdateUser(User user)
        {
            users.UpdateUser(user);
        }

        public void DeleteUser(string userId)
        {
            users.DeleteUser(userId);
        }

        public User GetUserById(string userId)
        {
            return users.GetUserById(userId);
        }

        public List<User> GetAllUsers()
        {
            return users.GetAllUsers();
        }

        public List<User> GetUsersByRole(int role)
        {
            return users.GetUsersByRole(role);
        }

        public List<User> GetFarmers()
        {
            return users.GetUsersByRole(3);
        }

        public List<User> GetManagers()
        {
            return users.GetUsersByRole(2);
        }

        public List<User> GetAdmins()
        {
            return users.GetUsersByRole(1);
        }
        public void DeleteUserAndLogin(string userId)
        {
            logins.DeleteLogin(userId);
            users.DeleteUser(userId);
        }
    }
} 