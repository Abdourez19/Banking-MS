// Ignore Spelling: cls

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingDTOs.TransactionDTOs
{
    public class clsDeposit_WithdrawAmountDTO
    {
        public int? ClientID { get; set; }
        public int? UserID { get; set; }
        public decimal Amount { get; set; }

        public clsDeposit_WithdrawAmountDTO(int? clientID, int? userID, decimal amount)
        {
            this.ClientID = clientID;
            this.UserID = userID;
            this.Amount = amount;
        }
    }
}
