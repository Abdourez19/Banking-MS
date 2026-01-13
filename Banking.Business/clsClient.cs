// Ignore Spelling: cls

using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;
using Banking_DataAccess;
using BankingDTOs;
using BankingDTOs.ClientDTOs;


namespace Banking_Business 
{
    public class clsClient
    {

        //private enum enMode { AddNew, Update};
        //private enMode _Mode = enMode.AddNew;
        //private clsAddUpdateClientDTO _Client = new clsAddUpdateClientDTO();



        public static async Task<List<clsAllClientsListDTO>> GetAllClientsAsync()
        {
            return await clsClientData.GetAllClientsAsync();
        }
        public static clsOneClientDTO GetClientById(int clientID)
        {
            return  clsClientData.GetClientById(clientID);
        }
        public static async Task<clsOneClientDTO>GetClientByAccountNumberAndFirstNameAsync(string accountNumber, string FirstName)
        {
            return await clsClientData.GetClientByAccountNumberAndFirstNameAsync(accountNumber, FirstName);
        }
        public static async Task<clsOneClientDTO> GetClientByFirstNameAndPhoneAsync(string firstName, string phone)
        {

            clsOneClientDTO Client = await clsClientData.GetClientByFirstNameAndPhoneAsync(firstName, phone);

            return Client is null ? null : Client;
        }
        public static bool IsExistsAsync(int clientID)
        {
            return  clsClientData.IsClientExists(clientID);
        }
        public static async Task<bool> AddNewClientAsync (clsAddNewClientDTO client)
        {
            return await clsClientData.AddNewClientAsync(client);
        }
        public static async Task<bool> UpdateClientAsync(clsOneClientDTO client)
        {
            return await clsClientData.UpdateClientAsync(client);
        }
        public static async Task<bool> DeleteClientAsync(int clientID)
        {
            return await clsClientData.DeleteClientAsync(clientID);
        }
        public static bool IsEmailExists(string email)
        {
            return clsClientData.IsEmailExists(email);
        }

        //Dashboard Operations
        public static int GetClientsCount()
        {
            return  clsClientData.GetClientsCount();
        }
        public static async Task<decimal> GetTodayIncomesAsync()
        {
            return await clsClientData.GetTodayIncomesAsync();
        }
        public static async Task<decimal> GetTodayExpensesAsync() 
        {
            return await clsClientData.GetTodayExpensesAsync();
        }


        //Clients List using Paging
        public static List<clsAllClientsListDTO> GetAllClientWithPagination(int rowsPerPage, int pageNumber,
                        int? clientId = null, string firstName = "", string lastName = "", string email = "", string phone = "",
                        string accountNumber = "")
        {
            return  clsClientData.GetAllClientWithPaging(rowsPerPage, pageNumber,
                        clientId ,  firstName ,  email ,  phone ,
                         accountNumber );
        }


    }
}
