using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriTech_Village.Model
{
    public class Admin
    {
        private string adminId;
        private string name;
        private string gender;
        private int age;

        public Admin() { }
        public Admin(string adminId, string name, string gender, int age)
        {
            this.AdminId = adminId;
            this.Name = name;
            this.Gender = gender;
            this.Age = age;
        }

        public string AdminId { get => adminId; set => adminId = value; }
        public string Name { get => name; set => name = value; }
        public string Gender { get => gender; set => gender = value; }
        public int Age { get => age; set => age = value; }
    }
}
