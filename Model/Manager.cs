using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriTech_Village.Model
{
    public class Manager
    {
        private string managerId;
        private string name;
        private string gender;
        private int age;

        public Manager() { }
        public Manager(string managerId, string name, string gender, int age)
        {
            this.managerId = managerId;
            this.name = name;
            this.gender = gender;
            this.age = age;
        }

        public string ManagerId { get => managerId; set => managerId = value; }
        public string Name { get => name; set => name = value; }
        public string Gender { get => gender; set => gender = value; }
        public int Age { get => age; set => age = value; }
    }
}
