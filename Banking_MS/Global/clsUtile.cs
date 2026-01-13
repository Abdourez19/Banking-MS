// Ignore Spelling: Util cls

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using BankingDTOs.UserDTOs;

namespace Banking_MS.Global
{
    
    public class clsUtile
    {

        public static clsCurrentUserDTO CurrentUser = null;

        public static string ComputeHash(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] PwHashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));

                return BitConverter.ToString(PwHashBytes).Replace("-", "").ToLower();
            }

        }
    }
}
