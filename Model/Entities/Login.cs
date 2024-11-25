using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Login
    {
        public int ID { get; set; }

        public string Username { get; set; }

        public string Password { get; set; }

        public int Access { get; set; }

        public int LocationID { get; set; }

        public DateTime? LastLoggedIn { get; set; }
    }
}