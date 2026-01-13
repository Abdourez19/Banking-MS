// Ignore Spelling: cls

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Banking.DataAccess;
using Banking_DataAccess;
using BankingDTOs.PersonDTOs;

namespace Banking.Business
{
    public class clsPerson
    {
        public static async Task<clsLoadPersonInfoDTO> GetPersonInfoAsync(int personID)
        {
            return await clsPersonData.GetPersonInfoAsync(personID);
        }
        public static async Task<bool> IsPersonExistsAsync(int personID)
        {
            return await clsPersonData.IsPersonExistsAsync(personID);
        }

        public static bool IsEmailExists(string email)
        {
            return clsPersonData.IsEmailExists(email);
        }

    }
}
