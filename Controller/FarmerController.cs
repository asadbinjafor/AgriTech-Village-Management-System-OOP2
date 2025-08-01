using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AgriTech_Village.Model;

namespace AgriTech_Village.Controller
{
    public class FarmerController
    {
        Farmers far = new Farmers();
        public void AddFarmer(Farmer farmer)
        {
            far.AddFarmer(farmer);
        }
    }
}
