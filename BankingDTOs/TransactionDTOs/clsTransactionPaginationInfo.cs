// Ignore Spelling: cls

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingDTOs.TransactionDTOs
{
    public class clsTransactionPaginationInfo
    {
        public string ClientName { get; set; }
        public string OperatorUsername { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionType { get; set; }
        public int PageNumber { get; set; }
        public int RowsPerPage { get; set; }

        public clsTransactionPaginationInfo()
        {
            this.ClientName = "";
            this.OperatorUsername = "";
            this.TransactionDate = "";
            this.TransactionType = "";
            PageNumber = 1;
            RowsPerPage = 10;
        }
    }
}
