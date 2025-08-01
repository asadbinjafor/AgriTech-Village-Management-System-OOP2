using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriTech_Village.Model
{
    public class Login
    {
        private string userId;
        private string password;
        private int role;
        private string securityAns;

        public string UserId { get => userId; set => userId = value; }
        public string Password { get => password; set => password = value; }
        public int Role { get => role; set => role = value; }
        public string SecurityAns { get => securityAns; set => securityAns = value; }

        public Login()
        {
        }
        public Login(string userId, string password, int role, string securityAns)
        {
            this.userId = userId;
            this.password = password;
            this.role = role;
            this.securityAns = securityAns;
        }
    }
}
