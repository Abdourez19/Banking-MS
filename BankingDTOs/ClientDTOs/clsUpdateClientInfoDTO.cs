// Ignore Spelling: cls

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingDTOs.ClientDTOs
{
    public class clsUpdateClientInfoDTO
    {
        public int ClientID { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateTime? DateOfBirth { get; set; }

        public string PhoneNumber { get; set; }

        public clsUpdateClientInfoDTO()
        {
            this.ClientID = -1;
            this.FirstName = "";
            this.MiddleName = "";
            this.LastName = "";
            this.Email = "";
            this.DateOfBirth = null;
            this.PhoneNumber = "";
        }
        //public clsUpdateClientInfoDTO(int clientID, string firstName, string  middleName, string lastName,
        //                                    string email, string phoneNumber, DateTime dateOfBirth)
        //{
        //    this.ClientID = clientID;
        //    this.FirstName = firstName;
        //    this.MiddleName = middleName;
        //    this.LastName = lastName;
        //    this.Email = email;
        //    this.DateOfBirth = dateOfBirth;
        //    this.PhoneNumber = phoneNumber;
        //}

    }
}
