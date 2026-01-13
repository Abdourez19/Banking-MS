// Ignore Spelling: cls

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingDTOs.UserDTOs
{
    public class clsOneUserByIdDTO
    {
        public int UserID { get; set; }
        public int PersonID { get; set; } 
        public string FirstName { get; set; } 
        public string MiddleName { get; set; }  
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }  


        public string PhoneNumber { get; set; }

        public string Username { get; set; }
        public decimal Salary { get; set; }
        public DateTime CreateAt { get; set; }
        public int Permissions { get; set; }
        public string Password { get; set; }

        //public override string ToString()
        //{
        //    return $"    ==>   [{UserID}] - [{FirstName}] - [{MiddleName}] - [{LastName}] - " +
        //                      $"[{Username}] - [{PhoneNumber}] - [{Email}] - [{Salary}]";
        //} 
    }
}
