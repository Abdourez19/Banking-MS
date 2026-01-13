// Ignore Spelling: cls

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace BankingDTOs.UserDTOs
{
    public class clsAddNewUserDTO
    {
        //Person Info
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }

        //Phone Info
        public string PhoneNumber { get; set; }


        //User Info
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public int Permissions { get; set; }
        public decimal Salary { get; set; }
    }
}
