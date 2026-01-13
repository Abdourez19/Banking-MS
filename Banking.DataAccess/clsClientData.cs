

// Ignore Spelling: cls

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using Banking.DataAccess;
using BankingDTOs;
using BankingDTOs.ClientDTOs;

namespace Banking_DataAccess
{
    public class clsClientData
    {
        public static async Task<List<clsAllClientsListDTO>> GetAllClientsAsync()
        {
            List<clsAllClientsListDTO> ClientsList = new List<clsAllClientsListDTO>();
            
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("sp_GetAllClients", connection))
                {
                    await connection.OpenAsync();
                    command.CommandType = CommandType.StoredProcedure;

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            clsAllClientsListDTO Client = new clsAllClientsListDTO();

                            Client.ClientID = (int)reader["ClientID"];
                            Client.FullName = (string)reader["FullName"];
                            Client.AccountNumber = (string)reader["AccountNumber"];
                            Client.Balance = Convert.ToDecimal(reader["Balance"]);
                            Client.Email = (string)reader["Email"];
                            Client.Phone = (string)reader["Phone"];
                            Client.DateOfBirth = (DateTime)reader["DateOfBirth"];
                            Client.CreatedAt = (DateTime)reader["CreatedAT"];
                            Client.IsVIP = (bool)reader["IsVIP"];

                            ClientsList.Add(Client);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                         $"[Error Source: clsClientData] - [Method: GetAllClientsAsync].");
                //Log to EventViwer
            }
            
            return ClientsList;
        }
        public static clsOneClientDTO GetClientById(int ClientID)
        {
            clsOneClientDTO client = null;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_GetClientByID", connection))
                {
                    
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@ID", ClientID));
                    //SqlParameter param = new SqlParameter
                    //{
                    //    Value = ClientID,
                    //    ParameterName = "@ID"
                    //};
                    //command.Parameters.Add(param);
                     connection.Open();

                    using (SqlDataReader reader =  command.ExecuteReader())
                    {
                        if ( reader.Read())
                        {
                            client = new clsOneClientDTO();
                            client.ClientID = (int)reader["ClientID"];
                            client.PersonID = (int)reader["PersonID"];
                            client.FirstName = (string)reader["FirstName"];
                            client.MiddleName = reader["MiddleName"] as string ?? string.Empty;
                            client.LastName = (string)reader["LastName"];
                            client.AccountNumber = (string)reader["AccountNumber"];
                            client.Balance = Convert.ToDecimal(reader["Balance"]);
                            client.Email = (string)reader["Email"];
                            client.Phone = (string)reader["Phone"];
                            client.DateOfBirth = (DateTime)reader["DateOfBirth"];
                            client.CreatedAt = (DateTime)reader["CreatedAt"];
                            client.IsVIP = (bool)reader["IsVIP"];
                            return client;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                         $"[Error Source: clsClientData] - [Method: GetClientById].");
                //Log to EventViwer later
            }
            return client;
        }

        public static async Task<clsOneClientDTO> GetClientByAccountNumberAndFirstNameAsync(string accountNumber, string FirstName)
        {
            clsOneClientDTO client = null;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_GetClientByAccountNumberAndFirstName", connection))
                {
                    /////////stored procedure not implemented in DB
                    ///


                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@AccountNumber", accountNumber));
                    command.Parameters.Add(new SqlParameter("@FirstName", FirstName));

                    await connection.OpenAsync();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (await reader.ReadAsync())
                        {
                            client = new clsOneClientDTO();
                            client.ClientID = (int)reader["ClientID"];
                            client.FirstName = (string)reader["FirstName"];
                            client.MiddleName = reader["MiddleName"] != DBNull.Value ? (string)reader["MiddleName"] : "";
                            client.LastName = (string)reader["LastName"];
                            client.AccountNumber = (string)reader["AccountNumber"];
                            client.Balance = Convert.ToDecimal(reader["Balance"]);
                            client.Email = (string)reader["Email"];
                            client.Phone = (string)reader["Phone"];
                            client.DateOfBirth = (DateTime)reader["DateOfBirth"];
                            client.IsVIP = (bool)reader["IsVIP"];
                            return client;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                         $"[Error Source: clsClientData] - [Method: GetClientByAccountNumberAndFirstNameAsync].");
                //Log to EventViwer later
            }
            return client;
        }
        public static async Task<clsOneClientDTO> GetClientByFirstNameAndPhoneAsync(string firstName, string phone)
        {
            clsOneClientDTO client = null;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_GetClientByFirstNameAndPhone", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@FirstName", firstName));
                    command.Parameters.Add(new SqlParameter("@Phone", phone));

                    await connection.OpenAsync();

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            client = new clsOneClientDTO();
                            client.ClientID = (int)reader["ClientID"];
                            client.FirstName = (string)reader["FirstName"];
                            client.MiddleName = reader["MiddleName"] != DBNull.Value ? (string)reader["MiddleName"] : "";
                            client.LastName = (string)reader["LastName"];
                            client.AccountNumber = (string)reader["AccountNumber"];
                            client.Balance = Convert.ToDecimal(reader["Balance"]);
                            client.Email = (string)reader["Email"];
                            client.Phone = (string)reader["Phone"];
                            client.DateOfBirth = (DateTime)reader["DateOfBirth"];
                            client.IsVIP = (bool)reader["IsVIP"];
                            return client;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                         $"[Error Source: clsClientData] - [Method: GetClientByFirstNameAndPhoneAsync].");
                //Log to EventViwer later
            }
            return client;
        }     
        public static bool IsClientExists(int clientID)
        {
            bool IsExists = false;
            string Query = @"SELECT Found = 1 from Clients 
                               WHERE ClientID = @ClientID";
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand (Query, connection))
                {
                    command.Parameters.AddWithValue("@ClientID", clientID);
                     connection.Open();

                    using (SqlDataReader reader =  command.ExecuteReader())
                    {
                        if (reader.HasRows)
                            IsExists = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                         $"[Error Source: clsClientData] - [Method: IsClientExists].");
                //Log to EventViwer later
            }
            return IsExists;
        }
        public static async Task<bool> AddNewClientAsync(clsAddNewClientDTO client)
        {
            bool Added = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand ("SP_AddNewClient", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add( new SqlParameter("@FirstName", client.FirstName));
                    //if (client.MiddleName == "")
                    //    command.Parameters.AddWithValue("@MiddleName", DBNull.Value);
                    //else
                    //    command.Parameters.AddWithValue("@MiddleName", client.MiddleName);
                    command.Parameters.Add(new SqlParameter("@MiddleName", string.IsNullOrEmpty(client.MiddleName) ? 
                                                                                    (object)DBNull.Value : client.MiddleName));
                    command.Parameters.Add(new SqlParameter("@LastName", client.LastName));
                    command.Parameters.Add(new SqlParameter("@Email", client.Email));
                    command.Parameters.Add(new SqlParameter("@DateOfBirth", client.DateOfBirth));

                    command.Parameters.Add(new SqlParameter("@AccountNumber", client.AccountNumber));
                    command.Parameters.Add(new SqlParameter("@Balance", client.Balance));
                    command.Parameters.Add(new SqlParameter("@IsVIP", client.IsVIP));

                    command.Parameters.Add(new SqlParameter("@PhoneNumber", client.Phone));

                    SqlParameter outputIdParam = new SqlParameter
                    {
                        Direction = ParameterDirection.Output,
                        ParameterName = "@AddedClientID",
                        SqlDbType = SqlDbType.Int
                    };
                    command.Parameters.Add(outputIdParam);

                    await connection.OpenAsync();
                    await command.ExecuteNonQueryAsync();

                    if (outputIdParam.Value != DBNull.Value)
                    {
                        client.ClientID = (int)outputIdParam.Value;
                        Added = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                         $"[Error Source: clsClientData] - [Method: AddNewClientAsync].");
                //Log to EventViwer later
            }
            return Added;
        }
        public static async Task<bool> UpdateClientAsync (clsOneClientDTO client)
        {
            bool IsUpdated = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_UpdateClientInfo", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@ClientID", client.ClientID));
                    command.Parameters.Add(new SqlParameter("@FirstName", client.FirstName));
                    command.Parameters.Add(new SqlParameter("@MiddleName", client.MiddleName));
                    command.Parameters.Add(new SqlParameter("@LastName", client.LastName));
                    command.Parameters.Add(new SqlParameter("@Email", client.Email));
                    command.Parameters.Add(new SqlParameter("@DateOfBirth", client.DateOfBirth));
                    command.Parameters.Add(new SqlParameter("@PhoneNumber", client.Phone));
                    command.Parameters.Add(new SqlParameter("@IsVIP", client.IsVIP));


                    await connection.OpenAsync();
                    var RowsAffected = await command.ExecuteNonQueryAsync();

                    IsUpdated = RowsAffected > 0;
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                        $"[Error Source: clsClientData] - [Method: UpdateClientAsync].");
                //Log to EventViwer later
            }
            return IsUpdated;
        }
        public static async Task<bool> DeleteClientAsync(int clientID)
        {
            bool IsDeleted = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand ("SP_DeleteClient", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@ClientID", clientID));

                    await connection.OpenAsync();
                    int AffectedRows = await command.ExecuteNonQueryAsync();

                    IsDeleted = AffectedRows > 0;
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                        $"[Error Source: clsClientData] - [Method: DeleteClientAsync].");
                //Log to EventViwer later
            }
            return IsDeleted;
        }
        public static bool IsEmailExists (string email)
        {
            bool IsExists = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_IsEmailExists", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@Email", email));
                    connection.Open();

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                            IsExists = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                         $"[Error Source: clsClientData] - [Method: IsEmailExists].");
                //Log to EventViwer later
            }
            return IsExists;
        }


        public static int GetClientsCount()
        {
            int ClientsNumber = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_GetTotalClientsNumber", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    object Result = command.ExecuteScalar();
                    if (Result != null && int.TryParse(Result.ToString(), out int count))
                    {
                        ClientsNumber = count;
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                       $"[Error Source: clsClientData] - [Method: GetClientsCount].");
                //Log to EventViwer later
            }

            return ClientsNumber;
        }
        public static async Task<decimal> GetTodayIncomesAsync()
        {
            decimal Incomes = 0m;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_GetTodaysIncome", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    await connection.OpenAsync();

                    object Result = await command.ExecuteScalarAsync();
                    if (Result != null && decimal.TryParse(Result.ToString(), out decimal income))  
                    {
                        Incomes = income;
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                       $"[Error Source: clsClientData] - [Method: GetTodayIncomesAsync].");
                //Log to EventViwer later
            }
            return Incomes;
        }
        public static async Task<decimal> GetTodayExpensesAsync() 
        {
            decimal Expenses = 0m;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_GetTodaysExpenses", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    await connection.OpenAsync();

                    object Result = await command.ExecuteScalarAsync();
                    if (Result != null && decimal.TryParse(Result.ToString(), out decimal exp)) 
                    {
                        Expenses = exp;
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                       $"[Error Source: clsClientData] - [Method: GetTodayExpensesAsync].");
                //Log to EventViwer later
            }
            return Expenses;
        }
        public static List<clsAllClientsListDTO> GetAllClientWithPaging(int rowsPerPage, int pageNumber,
                        int? clientId = null, string firstName = "", string email = "", string phone = "",
                        string accountNumber = "")
        {
            List<clsAllClientsListDTO> ClientsList = new List<clsAllClientsListDTO>();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_GetAllClientsWithPaging", connection))
                {
                    command.Parameters.Add(new SqlParameter("@ClientID", clientId is null ? (object)DBNull.Value : clientId));
                    command.Parameters.Add(new SqlParameter("@firstName", string.IsNullOrEmpty(firstName) ? (object)DBNull.Value : firstName));
                    command.Parameters.Add(new SqlParameter("@Phone", string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone));
                    command.Parameters.Add(new SqlParameter("@Email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email));
                    command.Parameters.Add(new SqlParameter("@AccountNumber", string.IsNullOrEmpty(accountNumber) ? (object)DBNull.Value : accountNumber));
                    
                    connection.Open();
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@PageNumber", pageNumber));
                    command.Parameters.Add(new SqlParameter("@RowsPerPage", rowsPerPage));

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            clsAllClientsListDTO Client = new clsAllClientsListDTO();

                            Client.ClientID = (int)reader["ClientID"];
                            Client.FullName = (string)reader["FullName"];
                            Client.AccountNumber = (string)reader["AccountNumber"];
                            Client.Balance = Convert.ToDecimal(reader["Balance"]);
                            Client.Email = (string)reader["Email"];
                            Client.Phone = (string)reader["Phone"];
                            Client.DateOfBirth = (DateTime)reader["DateOfBirth"];
                            Client.CreatedAt = (DateTime)reader["CreatedAT"];
                            Client.IsVIP = (bool)reader["IsVIP"];

                            ClientsList.Add(Client);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                         $"[Error Source: clsClientData] - [Method: GetAllClientWithPaging].");
                //Log to EventViwer
            }

            return ClientsList;
        }


    }
}
