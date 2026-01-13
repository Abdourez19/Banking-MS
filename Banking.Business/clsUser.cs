// Ignore Spelling: cls

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Banking.DataAccess;
using BankingDTOs.UserDTOs;

namespace Banking.Business
{
    public class clsUser
    {
        public static async Task<List<clsAllUsersDTO>> GetUsersList()
        {
            return await clsUserData.GetUsersList();
        }
        public static async Task<bool> IsUserExists(int userID)
        {
            return await clsUserData.IsUserExists(userID);
        }
        public static async Task<clsOneUserByIdDTO> GetUserByID(int userID)
        {
            return await clsUserData.GetUserByIdAsync(userID);
        }
        public static async Task<clsCurrentUserDTO> FindUserByUsernamePassword(string username, string password)
        {
            return await clsUserData.FindUserByUsernamePasswordAsync(username, password);
        }
        public static async Task<bool> AddNewUserAsync(clsAddNewUserDTO user)
        {
            return await clsUserData.AddNewUserAsync(user);
        }
        public static async Task<bool> LoadUserToUpdateAsync(clsUpdateUserDTO user)
        {
            return await clsUserData.LoadUserToUpdateAsync(user);
        }
        public static async Task<bool> UpdateUserAsync(clsOneUserByIdDTO user)
        {
            return await clsUserData.UpdateUserAsync(user);
        }
        public static async Task<bool> DeleteUserAsync(int userID)
        {
            return await clsUserData.DeleteUserAsync(userID);
        }



        public static int GetUsersCount()
        {
            return clsUserData.GetUsersCount();
        }
        public static List<clsAllUsersDTO> GetAllClientWithPaging (int rowsPerPage, int pageNumber,
                        int? UserID = null, string FullName = "", string email = "", string phone = "",
                        string Username = "", int permissions = 0)
        {
            return clsUserData.GetAllClientWithPaging(rowsPerPage, pageNumber,
                        UserID , FullName , email , phone,
                         Username , permissions);
        }



    }
}
