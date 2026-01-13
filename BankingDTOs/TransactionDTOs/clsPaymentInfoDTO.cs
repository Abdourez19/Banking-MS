using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingDTOs.TransactionDTOs
{
    public class clsPaymentInfoDTO
    {
        public int? SenderClientID { get; set; }
        public int? ReceiverClientID { get; set; } 
        public int? UserID { get; set; }
        public decimal Amount { get; set; }
    }
}
