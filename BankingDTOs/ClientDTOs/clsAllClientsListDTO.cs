// Ignore Spelling: cls

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingDTOs
{
    public class clsAllClientsListDTO
    {
        public int ClientID { get; set; }
        public string FullName { get; set; }
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }

        public string Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Phone { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsVIP { get; set; }

        //public override string ToString()
        //{
        //    return $"[{ClientID}] - [{FullName}] - [{AccountNumber}] - [{Balance}] - [{Email}] -" +
        //        $" [{DateOfBirth.ToShortDateString()}] - [{Phone}] - [{CreatedAt}] - [{IsVIP}]";
        //}

    }
}



