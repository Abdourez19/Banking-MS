// Ignore Spelling: ctrl

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Banking_Business;
using BankingDTOs;

namespace Banking_MS.Global
{
    public partial class ctrlClientCard : UserControl
    {
        int _ClientID;
        clsOneClientDTO _Client = null;
        public ctrlClientCard()
        {
            InitializeComponent();
        }

        public void LoadClientInfo(clsOneClientDTO client)
        {
            _Client = client;
            _FillClientInfo();
        }

        protected void _FillClientInfo()
        {
            txtName.Text = $"{_Client.FirstName} {_Client.MiddleName} {_Client.LastName}";
            txtAccountNumber.Text = _Client.AccountNumber;
            txtBalance.Text = _Client.Balance.ToString();
            txtEmail.Text = _Client.Email;
        }

        public void ResetControl()
        {
            _Client = null;
            txtName.Text = "";
            txtAccountNumber.Text = "";
            txtBalance.Text = "";
            txtEmail.Text = "";
        }
 
    }
}
