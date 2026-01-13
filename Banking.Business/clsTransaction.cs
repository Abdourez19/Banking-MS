// Ignore Spelling: cls

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Banking.DataAccess;
using BankingDTOs.TransactionDTOs;

namespace Banking.Business
{
    public class clsTransaction
    {
        public static async Task<bool> DepositAmountAsync (clsDeposit_WithdrawAmountDTO transactionInfo)
        {
            return await clsTransactionData.DepositAmountAsync(transactionInfo);
        }
        public static async Task<bool> WithdrawAmountAsync(clsDeposit_WithdrawAmountDTO transactionInfo)
        {
            return await clsTransactionData.WithdrawAmountAsync(transactionInfo);
        }
        public static async Task<bool> MakePaymentAsync(clsPaymentInfoDTO paymentInfo)
        {

            return await clsTransactionData.MakePaymentAsync(paymentInfo);
        }
        public static async Task <List<clsTransactionHistoryDTO>> GetTransactionsHistoryDetailsWithPaginationAsync(clsTransactionPaginationInfo paginationInfo)
        {
            return await clsTransactionData.GetTransactionsHistoryDetailsWithPaginationAsync(paginationInfo);
        }

        public static async Task<int> GetTransactionsCountAsync()
        {
            return await clsTransactionData.GetTransactionsCountAsync();
        }



    }
}
