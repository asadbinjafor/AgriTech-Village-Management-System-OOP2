using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AgriTech_Village.Model
{
    public class User
    {
        private string userId;
        private string name;
        private string gender;
        private int age;
        private DateTime joinDate;
        private decimal salary;
        

        public User() { }

        public User(string userId, string name, string gender, int age, decimal salary)
        {
            this.UserId = userId;
            this.Name = name;
            this.Gender = gender;
            this.Age = age;
            this.JoinDate = DateTime.Now;
            this.Salary = salary;
         
        }

        public string UserId { get => userId; set => userId = value; }
        public string Name { get => name; set => name = value; }
        public string Gender { get => gender; set => gender = value; }
        public int Age { get => age; set => age = value; }
      
        public DateTime JoinDate { get => joinDate; set => joinDate = value; }
        public decimal Salary { get => salary; set => salary = value; }
       
    }
} 