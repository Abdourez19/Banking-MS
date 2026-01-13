// Ignore Spelling: cls

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingDTOs.TransactionDTOs
{
    public class clsTransactionHistoryDTO
    {
        public int MovementID { get; set; }
        public string ClientName { get; set; }
        public string OperatorUsername {get;set;}
        public decimal Amount  {get;set;}
        public DateTime TransactionDate {get;set;}
        public string TransactionType { get;set; } 
    }
}
