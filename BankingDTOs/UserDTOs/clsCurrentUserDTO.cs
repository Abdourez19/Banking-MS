// Ignore Spelling: cls

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingDTOs.UserDTOs
{
    public class clsCurrentUserDTO
    {
        public int? UserID { get; set; }
        public string FirstName { get; set; }
        public  string MiddleName { get; set; }
        public  string LastName { get; set; }
        public  string Username { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int Permissions { get; set; }
        public DateTime? LoginTime { get; set; }


        public clsCurrentUserDTO()
        {
            this.UserID = null;
            this.FirstName  = "";
            this.MiddleName  = "";
            this.LastName  = "";
            this.Username  = "";
            this.Email  = "";
            this.PhoneNumber  = "";
            this.Permissions  = 0;
            this.LoginTime  = null;

        }
        //public override string ToString()
        //{
        //    return $"    ==>   [{UserID}] - [{FirstName}] - [{MiddleName}] - [{LastName}] - " +
        //                      $"[{Username}] - [{PhoneNumber}] - [{Email}] - [{Permissions}] - [{LoginTime.ToString()}]";
        //}
    }
}
