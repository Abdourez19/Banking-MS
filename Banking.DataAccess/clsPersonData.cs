// Ignore Spelling: cls

using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BankingDTOs.PersonDTOs;

namespace Banking.DataAccess
{
    public class clsPersonData
    {
        public static async Task<clsLoadPersonInfoDTO> GetPersonInfoAsync(int personID)
        {
            clsLoadPersonInfoDTO Person = null;
            try
            {
                using (SqlConnection connection = new SqlConnection (clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_LoadPersonInfo", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@PersonID", personID));

                    await connection.OpenAsync();
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            Person = new clsLoadPersonInfoDTO();
                            Person.PersonID = (int)reader["PersonID"];
                            Person.FirstName = (string)reader["FirstName"];
                            Person.MiddleName = reader["MiddleName"] as string ?? string.Empty;
                            Person.LastName = (string)reader["LastName"];
                            Person.Email = (string)reader["Email"];
                            Person.Phone = (string)reader["Number"];
                            Person.DateOfBirth = (DateTime)reader["DateOfBirth"];
                        }
                        
                    }
                }
                
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                         $"[Error Source: clsPersonData] - [Method: GetPersonInfoAsync].");
                //Log to EventViwer
            }
            return Person;
        }
        public static async Task<bool> IsPersonExistsAsync  (int personID)
        {
            bool IsExists = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_LoadPersonInfo", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@PersonID", personID));

                    await connection.OpenAsync();

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                            IsExists = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                         $"[Error Source: clsPersonData] - [Method: IsPersonExistsAsync].");
                //Log to EventViwer
            }


            return IsExists;
        }

        public static bool IsEmailExists(string email)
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
                                         $"[Error Source: clsPersonData] - [Method: IsEmailExists].");
                //Log to EventViwer later
            }
            return IsExists;
        }

    }
}
