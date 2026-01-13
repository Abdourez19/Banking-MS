// Ignore Spelling: cls

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingDTOs
{ 
    public class clsOneClientDTO
    {
        public int? ClientID { get; set; }
        public int PersonID { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string AccountNumber { get; set; }

        public decimal Balance { get; set; }
        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public DateTime CreatedAt { get; set; } 
        public string Phone { get; set; }
        public bool IsVIP { get; set; }

        public clsOneClientDTO()
        {
            this.ClientID = null;
            this.ClientID = -1;
            this.FirstName = "";
            this.MiddleName = "";
            this.LastName = "";
            this.Email = "";
            this.DateOfBirth = DateTime.Now;

            this.AccountNumber = "";
            this.IsVIP = false;
            this.Balance = 0.0m;
            this.Phone = "";
        }

        //public override string ToString()
        //{
        //    return $"[{ClientID}] - [{FirstName}]- [{MiddleName}]- [{LastName}] - [{AccountNumber}] - [{Balance}] - [{Email}] -" +
        //        $" [{DateOfBirth.ToShortDateString()}] - [{Phone}] - [{CreatedAt}] - [{IsVIP}]";
        //}
    }
}

