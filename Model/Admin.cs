using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace FoodDeliverySystem.Model
{
    public class Admin
    {
        private string adminId;
        private string password;
        private string name;
        private string number;

        public Admin()
        {

        }

        public Admin(string adminId, string password, string name, string number)
        {
            this.AdminId = adminId;
            this.Password = password;
            this.Name = name;
            this.Number = number;
        }

        public string AdminId { get => adminId; set => adminId = value; }
        public string Password { get => password; set => password = value; }
        public string Name { get => name; set => name = value; }
        public string Number { get => number; set => number = value; }
    }
}
