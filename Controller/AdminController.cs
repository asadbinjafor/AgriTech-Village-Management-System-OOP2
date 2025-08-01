using AgriTech_Village.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriTech_Village.Controller
{
    public class AdminController
    {
        Admins ad = new Admins();
        public void AddAdmin(Admin admin)
        {
            ad.AddAdmin(admin);
        }
    }
}
