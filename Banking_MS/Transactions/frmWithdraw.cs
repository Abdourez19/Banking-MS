// Ignore Spelling: frm

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Banking.Business;
using Banking_Business;
using Banking_MS.Global;
using BankingDTOs;
using BankingDTOs.TransactionDTOs;

namespace Banking_MS.Transactions
{
    public partial class frmWithdraw : Form
    {
        private clsOneClientDTO _Client = null;
        private decimal Amount = 0m;

        public frmWithdraw()
        {
            InitializeComponent();
        }

        private bool _CheckSearchBoxes()
        {
            if ((string.IsNullOrEmpty(txtFirstName.Text) || string.IsNullOrEmpty(ontxtPhone.Text)) &&
                                    (string.IsNullOrEmpty(txtAccountNumber.Text) || string.IsNullOrEmpty(txtFirstName.Text)))
            {
                errorProvider1.SetError(txtFirstName, "Use Phone Number and firstName Or Account Number and FirstName To Find Client!");
                errorProvider1.SetError(ontxtPhone, "Use Phone Number and firstName Or Account Number and FirstName To Find Client!");
                errorProvider1.SetError(txtAccountNumber, "Use Phone Number and firstName Or Account Number and FirstName To Find Client!");
                return false;
            }
            else
            {
                errorProvider1.SetError(txtFirstName, null);
                errorProvider1.SetError(ontxtPhone, null);
                errorProvider1.SetError(txtAccountNumber, null);
                return true;
            }
        }
        private async Task<clsOneClientDTO> _LoadClientInfo()
        {
            if (!string.IsNullOrEmpty(txtFirstName.Text) && !string.IsNullOrEmpty(ontxtPhone.Text))
            {
                return _Client = await clsClient.GetClientByFirstNameAndPhoneAsync(txtFirstName.Text, ontxtPhone.Text);
            }
            else if (!string.IsNullOrEmpty(txtAccountNumber.Text) && !string.IsNullOrEmpty(txtFirstName.Text))
            {
                return _Client = await clsClient.GetClientByAccountNumberAndFirstNameAsync(txtAccountNumber.Text, txtFirstName.Text);
            }
            return null;
        }
        private void _ResetForm()
        {
            _Client = null;
            Amount = 0m;
            ctrlClientCard1.ResetControl();
            txtAccountNumber.Text = "";
            txtFirstName.Text = "";
            ontxtPhone.Text = "";
            ontxtAmount.Text = "";
        }



        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private async void btnSearch_Click(object sender, EventArgs e)
        {
            if (!_CheckSearchBoxes())
                return;

            _Client = await _LoadClientInfo();

            if (_Client == null)
            {
                MessageBox.Show($"Client Not Found, Please Check Typed Info And Try Again!", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ctrlClientCard1.LoadClientInfo(_Client);
        }
        private void ontxtAmount_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(ontxtAmount.Text, out decimal amount))
                Amount = amount;

            if (Amount >= 10)
                btnWithdraw.Enabled = true;
            else
                btnWithdraw.Enabled = false;
        }
        private async void btnWithdraw_Click(object sender, EventArgs e)
        {
            try
            {
                clsDeposit_WithdrawAmountDTO DepositInfo = new clsDeposit_WithdrawAmountDTO
                (
                _Client.ClientID,
                clsUtile.CurrentUser.UserID,
                Amount
                );

                if (MessageBox.Show($"Are you Sure You want To Withdraw Amount [{Amount}] From [{_Client.AccountNumber}]," +
                    $" If \"OK\" This transaction Can't Be Cancelled!", "Warning",
                    MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
                    return;

                if (Amount< 10)
                {
                    MessageBox.Show($"Minimum Withdrawal Amount is 10", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (Amount > _Client.Balance)
                {
                    MessageBox.Show($"Amount Exceeded The Account Balance", "Info",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                if (await clsTransaction.WithdrawAmountAsync(DepositInfo))
                {
                    MessageBox.Show($"Amount [{Amount}] Withdrew Successfully From [{_Client.FirstName} {_Client.LastName}] " +
                        $"With Account Number [{_Client.AccountNumber}]", "SUCCESS",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    _ResetForm();

                    return;
                }

                MessageBox.Show($"Transaction Failed", "ERROR",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);


            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}");
            }
        }
    }
}
