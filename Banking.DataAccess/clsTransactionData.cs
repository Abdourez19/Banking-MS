// Ignore Spelling: cls

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using BankingDTOs.TransactionDTOs;
using System.Data;

namespace Banking.DataAccess
{
    public class clsTransactionData
    {
        public static async Task<bool> DepositAmountAsync(clsDeposit_WithdrawAmountDTO transactionInfo)
        {
            bool Deposited = false; 
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_DepositAmount", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@ClientID", transactionInfo.ClientID));
                    command.Parameters.Add(new SqlParameter("@UserID", transactionInfo.UserID));
                    command.Parameters.Add(new SqlParameter("@Amount", transactionInfo.Amount));

                    await connection.OpenAsync();

                    int AffectedRows = await command.ExecuteNonQueryAsync();

                    Deposited = AffectedRows > 0;

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                        $"[Error Source: clsTransactionData] - [Method: DepositAmountAsync].");
                //Log to EventViwer later
            }
            return Deposited;
            
        }
        public static async Task<bool> WithdrawAmountAsync(clsDeposit_WithdrawAmountDTO transactionInfo)
        {
            bool Withdrew = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_WithdrawAmount", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@ClientID", transactionInfo.ClientID));
                    command.Parameters.Add(new SqlParameter("@UserID", transactionInfo.UserID));
                    command.Parameters.Add(new SqlParameter("@Amount", transactionInfo.Amount));

                    await connection.OpenAsync();

                    int AffectedRows = await command.ExecuteNonQueryAsync();

                    Withdrew = AffectedRows > 0;

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                        $"[Error Source: clsTransactionData] - [Method: WithdrawAmountAsync].");
                //Log to EventViwer later
            }
            return Withdrew;

        }
        public static async Task<bool> MakePaymentAsync (clsPaymentInfoDTO paymentInfo)
        {
            bool IsPayed = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_MakePayment", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@SenderID", paymentInfo.SenderClientID));
                    command.Parameters.Add(new SqlParameter("@ReceiverID", paymentInfo.ReceiverClientID));
                    command.Parameters.Add(new SqlParameter("@UserID", paymentInfo.UserID));
                    command.Parameters.Add(new SqlParameter("@Amount", paymentInfo.Amount));


                    await connection.OpenAsync();
                    var AffectedRows = await command.ExecuteNonQueryAsync();

                    IsPayed = AffectedRows > 0;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                       $"[Error Source: clsTransactionData] - [Method: WithdrawAmountAsync].");
                //Log to EventViwer later
            }
            return IsPayed;
        }

        public static async Task<List<clsTransactionHistoryDTO>> GetTransactionsHistoryDetailsWithPaginationAsync(clsTransactionPaginationInfo paginationInfo)
        {
            List<clsTransactionHistoryDTO> TransactionHistoryList = new List<clsTransactionHistoryDTO>();
            clsTransactionHistoryDTO TransactionHistoryRecord;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_GetTransactionsHistoryDetailsWithPagination", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@ClientName", 
                                                   string.IsNullOrEmpty(paginationInfo.ClientName)? (object)DBNull.Value : paginationInfo.ClientName));
                    command.Parameters.Add(new SqlParameter("@OperatorUsername", 
                                                   string.IsNullOrEmpty(paginationInfo.OperatorUsername) ? (object)DBNull.Value : paginationInfo.OperatorUsername));
                    command.Parameters.Add(new SqlParameter("@TransactionDate",
                                                   string.IsNullOrEmpty(paginationInfo.TransactionDate) ? (object)DBNull.Value : paginationInfo.TransactionDate));
                    command.Parameters.Add(new SqlParameter("@TransactionType",
                                                   string.IsNullOrEmpty(paginationInfo.TransactionType) ? (object)DBNull.Value : paginationInfo.TransactionType));


                    command.Parameters.Add(new SqlParameter("@RowsPerPage", paginationInfo.RowsPerPage));
                    command.Parameters.Add(new SqlParameter("@PageNumber", paginationInfo.PageNumber));


                    await connection.OpenAsync();
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            
                            TransactionHistoryRecord = new clsTransactionHistoryDTO();
                            TransactionHistoryRecord.MovementID = (int)reader["MovementID"];
                            TransactionHistoryRecord.ClientName = (string)reader["ClientName"];
                            TransactionHistoryRecord.OperatorUsername = (string)reader["OperatorUsername"]; 
                            TransactionHistoryRecord.TransactionDate = (DateTime)reader["TransactionDate"];
                            TransactionHistoryRecord.TransactionType = (string)reader["TransactionType"];
                            TransactionHistoryRecord.Amount = (decimal)reader["Amount"];

                            TransactionHistoryList.Add(TransactionHistoryRecord);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                       $"[Error Source: clsTransactionData] - [Method: GetTransactionsHistoryDetailsWithPaginationAsync].");
                //Log to EventViwer later
            }

            return TransactionHistoryList;
        }

        public static async Task<int> GetTransactionsCountAsync()
        {
            int Result = 0;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_GetTransactionHistoryRecodsCount", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    await connection.OpenAsync();

                    using (SqlDataReader reader  = await command.ExecuteReaderAsync())
                        if (await reader.ReadAsync())
                            Result = (int)reader["Count"];
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                        $"[Error Source: clsTransactionData] - [Method: GetTransactionsCountAsync].");
                //Log to EventViwer later
            }

            return Result;
        }


    }


}
