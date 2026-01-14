// Ignore Spelling: cls

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using BankingDTOs;
using BankingDTOs.UserDTOs;

namespace Banking.DataAccess
{
    public class clsUserData
    {
        
        public static async Task<List<clsAllUsersDTO>> GetUsersList()
        {
            List<clsAllUsersDTO> UsersList = new List<clsAllUsersDTO>();

            try
            {
                using (SqlConnection connection = new SqlConnection (clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_GetAllUsers", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    await connection.OpenAsync();
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            clsAllUsersDTO user = new clsAllUsersDTO();
                            user.UserID = (int)reader["UserID"];
                            user.FullName = (string)reader["FullName"];
                            user.Username = (string)reader["Username"];
                            user.Email = (string)reader["Email"];
                            user.Number = (string)reader["Number"];
                            user.Permissions = (int)reader["Permissions"];
                            user.DateOfBirth = (DateTime)reader["DateOfBirth"];
                            UsersList.Add(user);
                        }
                    }
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                         $"[Error Source: clsUserData] - [Method: GetUsersList].");
                //Log to EventViwer later
            }
            return UsersList;
        }
        public static async Task<bool> IsUserExists(int userID)
        {
            
            bool IsExists = false;
            string Query = @"SELECT Found = 1 FROM Users WHERE UserID = @UserID";
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand(Query, connection))
                {
                    command.Parameters.Add(new SqlParameter("@UserID",userID));

                    await connection.OpenAsync();
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (reader.HasRows)
                            IsExists = true;
                    }
                    
                }
            }
            catch(Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                         $"[Error Source: clsUserData] - [Method: IsUserExists].");
                //Log to EventViwer later
            }
            return IsExists;
        }
        public static async Task<clsOneUserByIdDTO> GetUserByIdAsync(int userID)
        {
            clsOneUserByIdDTO User = null;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_GetUserById", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@UserID", userID));
                    await connection.OpenAsync();


                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            User = new clsOneUserByIdDTO();
                            User.UserID = (int)reader["UserID"];
                            User.PersonID = (int)reader["PersonID"];
                            User.FirstName = (string)reader["FirstName"];
                            User.MiddleName = reader["MiddleName"] as string ?? "";
                            User.LastName = (string)reader["LastName"];
                            User.Username = (string)reader["Username"];
                            User.Email = (string)reader["Email"];
                            User.PhoneNumber = (string)reader["Number"];
                            User.Salary = Convert.ToDecimal(reader["Salary"]);
                            User.Permissions = Convert.ToInt32(reader["Permissions"]);
                            User.CreateAt = Convert.ToDateTime(reader["CreatedAt"]);
                            User.DateOfBirth = Convert.ToDateTime(reader["DateOfBirth"]);
                            User.Password = (string)reader["Password"];
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                         $"[Error Source: clsUserData] - [Method: GetUserByIdAsync].");
                //Log to EventViwer later
            }
            return User;
        }
        public static async Task<clsCurrentUserDTO> FindUserByUsernamePasswordAsync(string username, string password)
        {
            clsCurrentUserDTO User = null;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_GetUserByUsernameAndPassword", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@Username", username));
                    command.Parameters.Add(new SqlParameter("@Password", password));

                    await connection.OpenAsync();

                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            User = new clsCurrentUserDTO();
                            User.UserID = (int)reader["UserID"];
                            User.FirstName = (string)reader["FirstName"];
                            User.MiddleName = reader["MiddleName"] as string ?? "";
                            User.LastName = (string)reader["LastName"];
                            User.Username = (string)reader["Username"];
                            User.Email = (string)reader["Email"];
                            User.PhoneNumber = (string)reader["Number"];
                            User.Permissions = (int)reader["Permissions"];
                            User.LoginTime = DateTime.Now;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                            $"[Error Source: clsUserData] - [Method: FindUserByUsernamePasswordAsync].");
                //Log to EventViwer later
            }
            return User;
        }
        public static async Task<bool> AddNewUserAsync(clsAddNewUserDTO user)
        {

            // check for username existence

            bool IsAdded = false;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_AddNewUser", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    var OutPutIdPrama = new SqlParameter
                    {
                        Direction = ParameterDirection.Output,
                        ParameterName = "@NewUserID",
                        SqlDbType = SqlDbType.Int
                    };
                    command.Parameters.Add(OutPutIdPrama);

                    command.Parameters.Add(new SqlParameter("@FirstName", user.FirstName));
                    command.Parameters.Add(new SqlParameter("@MiddleName", string.IsNullOrEmpty(user.MiddleName)? 
                                                                                    user.MiddleName : (object)DBNull.Value));

                    command.Parameters.Add(new SqlParameter("@LastName", user.LastName));
                    command.Parameters.Add(new SqlParameter("@Email", user.Email));
                    command.Parameters.Add(new SqlParameter("@DateOfBirth", user.DateOfBirth));

                    command.Parameters.Add(new SqlParameter("@PhoneNumber", user.PhoneNumber));

                    command.Parameters.Add(new SqlParameter("@Username", user.Username));
                    command.Parameters.Add(new SqlParameter("@Password", user.Password));
                    command.Parameters.Add(new SqlParameter("@Permissions", user.Permissions));
                    command.Parameters.Add(new SqlParameter("@Salary", Convert.ToDecimal(user.Salary)));


                    await connection.OpenAsync();

                    await command.ExecuteNonQueryAsync();

                    if (OutPutIdPrama.Value != DBNull.Value)
                    {
                        user.UserID = (int)OutPutIdPrama.Value;
                        IsAdded = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                            $"[Error Source: clsUserData] - [Method: AddNewUserAsync].");
                //Log to EventViwer later
            }
            return IsAdded;
        }
        public static async Task<bool> LoadUserToUpdateAsync (clsUpdateUserDTO user)
        {
            bool IsLoaded = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_LoadUserInfoToUpdate", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@UserID", user.UserID)); 

                    await connection.OpenAsync();
                    using (SqlDataReader reader = await command.ExecuteReaderAsync())
                    {
                        if (await reader.ReadAsync())
                        {
                            user.UserID = (int)reader["UserID"];
                            user.FirstName = (string)reader["FirstName"];
                            user.MiddleName = reader["MiddleName"] as string ?? "";
                            user.LastName = (string)reader["LastName"];
                            user.Email = (string)reader["Email"];
                            user.PhoneNumber = (string)reader["Number"];
                            user.DateOfBirth = (DateTime)reader["DateOfBirth"];
                            user.Username = (string)reader["Username"];
                            user.Password = (string)reader["Password"]; 
                            user.Permissions = (int)reader["Permissions"];
                            user.Salary = Convert.ToDecimal(reader["Salary"]);
                            IsLoaded = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                        $"[Error Source: clsUserData] - [Method: LoadUserToUpdateAsync].");
                //Log to EventViwer later
            }
            return IsLoaded;
        }
        public static async Task<bool> UpdateUserAsync(clsOneUserByIdDTO user)
        {
            bool IsUpdated = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_UpdateUserInfo", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@UserID", user.UserID));
                    command.Parameters.Add(new SqlParameter("@FirstName", user.FirstName));
                    command.Parameters.Add(new SqlParameter("@MiddleName", string.IsNullOrEmpty(user.MiddleName)?
                                                                               (object)DBNull.Value : user.MiddleName));

                    command.Parameters.Add(new SqlParameter("@LastName", user.LastName));
                    command.Parameters.Add(new SqlParameter("@Email", user.Email));
                    command.Parameters.Add(new SqlParameter("@PhoneNumber", user.PhoneNumber));
                    command.Parameters.Add(new SqlParameter("@DateOfBirth", user.DateOfBirth));
                    command.Parameters.Add(new SqlParameter("@Username", user.Username));
                    command.Parameters.Add(new SqlParameter("@Password", user.Password));
                    command.Parameters.Add(new SqlParameter("@Permissions", user.Permissions));
                    command.Parameters.Add(new SqlParameter("@Salary", user.Salary));

                    await connection.OpenAsync();

                    int Result = await command.ExecuteNonQueryAsync();
                    IsUpdated = Result > 0;

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                        $"[Error Source: clsUserData] - [Method: UpdateUserAsync].");
                //Log to EventViwer later
            }
            return IsUpdated;
        }
        public static async Task<bool> DeleteUserAsync (int UserID)
        {
            bool IsDeleted = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_DeleteUser", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.Add(new SqlParameter("@UserID", UserID));

                    await connection.OpenAsync();

                    int Result = await command.ExecuteNonQueryAsync();

                    IsDeleted = Result > 0;

                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                        $"[Error Source: clsUserData] - [Method: DeleteUserAsync].");
                //Log to EventViwer later
            }

            return IsDeleted;
        }


        public static List<clsAllUsersDTO> GetAllClientWithPaging(int rowsPerPage, int pageNumber,
                        int? UserID = null, string FullName = "", string email = "", string phone = "",
                        string Username = "", int permissions = 0)
        {
            List<clsAllUsersDTO> UsersList = new List<clsAllUsersDTO>();

            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_GetAllUsersWithPaging", connection))
                {
                    command.Parameters.Add(new SqlParameter("@UserID", UserID is null ? (object)DBNull.Value : UserID));
                    command.Parameters.Add(new SqlParameter("@firstName", string.IsNullOrEmpty(FullName) ? (object)DBNull.Value : FullName));
                    command.Parameters.Add(new SqlParameter("@Phone", string.IsNullOrEmpty(phone) ? (object)DBNull.Value : phone));
                    command.Parameters.Add(new SqlParameter("@Email", string.IsNullOrEmpty(email) ? (object)DBNull.Value : email));
                    command.Parameters.Add(new SqlParameter("@Username", string.IsNullOrEmpty(Username) ? (object)DBNull.Value : Username));

                    connection.Open();
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@PageNumber", pageNumber));
                    command.Parameters.Add(new SqlParameter("@RowsPerPage", rowsPerPage));

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            clsAllUsersDTO User = new clsAllUsersDTO();

                            User.UserID = (int)reader["UserID"];
                            User.FullName = (string)reader["FullName"];
                            User.Username = (string)reader["Username"];
                            User.Salary = Convert.ToDecimal(reader["Salary"]);
                            User.Email = (string)reader["Email"];
                            User.Number = (string)reader["Phone"];
                            User.DateOfBirth = (DateTime)reader["DateOfBirth"];
                            User.Permissions = Convert.ToInt32( reader["Permissions"]);
                            User.CreatedAt = (DateTime)reader["CreatedAT"];

                            UsersList.Add(User);
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                         $"[Error Source: clsUserData] - [Method: GetAllUsersWithPaging].");
                //Log to EventViwer
            }

            return UsersList;
        }

        public static int GetUsersCount()
        {
            int UsersNumber = 0;
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                using (SqlCommand command = new SqlCommand("SP_GetTotalUsersNumber", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    connection.Open();

                    object Result = command.ExecuteScalar();
                    if (Result != null && int.TryParse(Result.ToString(), out int count))
                    {
                        UsersNumber = count;
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}\n" +
                                       $"[Error Source: clsUserData] - [Method: GetUsersCount].");
                //Log to EventViwer later
            }

            return UsersNumber;
        }





    }
}
