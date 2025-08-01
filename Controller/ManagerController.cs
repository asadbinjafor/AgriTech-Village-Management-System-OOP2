using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AgriTech_Village.Model;
namespace AgriTech_Village.Controller
{
    public class ManagerController
    {
        Managers man = new Managers();
        public void AddManager(Manager manager)
        {
            man.AddManager(manager);
        }
    }
}
