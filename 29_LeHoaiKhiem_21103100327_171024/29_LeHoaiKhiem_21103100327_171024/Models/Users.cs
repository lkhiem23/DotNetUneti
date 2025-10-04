using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace _29_LeHoaiKhiem_21103100327_171024.Models
{
    public class Users
    {
         public int Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }

        public string Email { get; set; }
        public bool Gender { get; set; }

        public string Password { get; set; }
    }
}