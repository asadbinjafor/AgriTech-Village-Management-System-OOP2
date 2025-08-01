using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriTech_Village.Model
{
    public class Farmer
    {
        private string farmerId;
        private string name;
        private string gender;
        private int age;

        public Farmer(string farmerId, string name, string gender, int age)
        {
            this.FarmerId = farmerId;
            this.Name = name;
            this.Gender = gender;
            this.Age = age;
        }

        public string FarmerId { get => farmerId; set => farmerId = value; }
        public string Name { get => name; set => name = value; }
        public string Gender { get => gender; set => gender = value; }
        public int Age { get => age; set => age = value; }
    }
}
