// Ignore Spelling: Util cls

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using BankingDTOs.UserDTOs;
using Microsoft.Win32;

namespace Banking_MS.Global
{

    public class clsUtile
    {

        public static clsCurrentUserDTO CurrentUser = null;

        public static string ComputeHash(string password)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] PwHashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));

                return BitConverter.ToString(PwHashBytes).Replace("-", "").ToLower();
            }

        }

        public static void SaveCredentialsToRegistry(string username, string password)
        {
            // Path: HKEY_CURRENT_USER\Software\MyBankingMS
            string registryPath = @"Software\MyBankingMS";

            try
            {
                // CreateSubKey will open the key if it exists, or create it if it doesn't
                using (RegistryKey key = Registry.CurrentUser.CreateSubKey(registryPath))
                {
                    if (key != null)
                    {
                        // Save the data
                        key.SetValue("Username", username);
                        key.SetValue("Password", password);
                    }
                }
            }
            catch (Exception ex)
            {
                // Handle permission errors (though HKCU usually has permissions)
                System.Windows.Forms.MessageBox.Show($"Error saving to registry: {ex.Message}");
            }
        }
        public static bool GetStoredCredential(ref string username, ref string password)
        {
            username = string.Empty;
            password = string.Empty;

            string registryPath = @"Software\MyBankingMS"; 

            try
            {
                // Open the key in Read-Only mode (writable: false)
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(registryPath))
                {
                    // If key doesn't exist, return false
                    if (key == null) 
                        return false;

                    object storedUser = key.GetValue("Username");
                    object storedPass = key.GetValue("Password");

                    // Check if values actually exist before converting
                    if (storedUser != null && storedPass != null)
                    {
                        username = storedUser.ToString();
                        password = storedPass.ToString();
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the error if needed
                Console.WriteLine($"Registry Read Error: {ex.Message}");
            }

            return false;
        }
        public static void DeleteCredentials()
        {
            string registryPath = @"Software\MyBankingMS";

            try
            {
                // Open the key with 'true' to allow writing (deletion requires write access)
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(registryPath, true))
                {
                    if (key != null)
                    {
                        // Delete the specific values
                        // The 'false' parameter means: "Do not crash if this value is missing"
                        key.DeleteValue("Username", throwOnMissingValue: false);
                        key.DeleteValue("Password", throwOnMissingValue: false);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log the error if needed
                Console.WriteLine($"Registry Delete Error: {ex.Message}");
            }
        }
    }
}
