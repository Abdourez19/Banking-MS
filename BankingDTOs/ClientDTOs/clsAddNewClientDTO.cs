// Ignore Spelling: cls

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingDTOs.ClientDTOs
{
    public class clsAddNewClientDTO
    {
        //Person Info
        public int? ClientID { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateTime? DateOfBirth { get; set; }

        //Phone Info
        public string Phone { get; set; }


        //Account Info
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public bool IsVIP { get; set; }


        


        public clsAddNewClientDTO()
        {
            this.ClientID = null;
            this.FirstName = "";
            this.MiddleName = "";
            this.LastName = "";
            this.Email = "";
            this.DateOfBirth = null;

            this.AccountNumber = "";
            this.Balance = 0.0m;
            this.IsVIP = false;

            this.Phone = "";
        }
        public clsAddNewClientDTO(string firstName, string middleName, string lastName, string email,
                                        DateTime dateOfBirth, bool isActive, string accountNumber, decimal balance,
                                        DateTime createdAt, bool isVIP, string phone)
        {
            
            this.FirstName = firstName;
            this.MiddleName = middleName;
            this.LastName = lastName;
            this.Email = email;
            this.DateOfBirth = dateOfBirth;

            this.AccountNumber = accountNumber;
            this.Balance = balance;
            this.IsVIP = isVIP;

            this.Phone = phone;
        }


    }
}
