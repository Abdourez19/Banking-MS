// Ignore Spelling: cls

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingDTOs.UserDTOs
{
    public class clsAllUsersDTO
    {
        public int? UserID { get; set; }
        public string FullName { get; set; } 
        public string Username { get; set; } 
        public string Email { get; set; } 
        public DateTime DateOfBirth { get; set; }
        public DateTime CreatedAt { get; set; } 
        public string Number { get; set; }
        public int Permissions { get; set; }

        public decimal Salary { get; set; } 

        //public override string ToString()
        //{
        //    return $"    ==>   [{UserID}] - [{FullName}] - [{Username}] - [{Email}] - " +
        //                        $"[{DateOfBirth.ToShortDateString()}] - [{Number}] - [{Permissions}] ";
        //}

    }
}
