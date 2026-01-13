// Ignore Spelling: frm

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Banking.Business;
using Banking_Business;
using Banking_MS.Global;
using BankingDTOs;
using BankingDTOs.TransactionDTOs;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Banking_MS.Transactions
{
    public partial class frmDeposit : Form
    {
        private clsOneClientDTO _Client = null;
        private decimal Amount = 0m;

        public frmDeposit()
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
        private void _ResetForm ()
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
        private void ontxtAmount_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(ontxtAmount.Text, out decimal amount))
                Amount = amount;

            if (Amount >= 10)
                btnDeposit_Withdraw.Enabled = true;
            else
                btnDeposit_Withdraw.Enabled = false;
        }       
        private async void btnSearch_Click_1(object sender, EventArgs e)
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
        private async void btnDeposit_Withdraw_Click(object sender, EventArgs e)
        {
            try
            {
                if (decimal.TryParse((ontxtAmount.Text + lblPoint.Text + ontxtAmountPrecision.Text), out decimal amount))
                    Amount = amount;

                clsDeposit_WithdrawAmountDTO DepositInfo = new clsDeposit_WithdrawAmountDTO
                (
                _Client.ClientID,
                clsUtile.CurrentUser.UserID,
                Amount
                );

                if (MessageBox.Show($"Are you Sure You want To Deposit Amount [{Amount}] to [{_Client.AccountNumber}]," +
                    $" If \"OK\" This transaction Can't Be Cancelled!", "Warning",
                    MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
                    return;



                if (await clsTransaction.DepositAmountAsync(DepositInfo))
                {
                    MessageBox.Show($"Amount [{Amount}] Deposited Successfully to [{_Client.FirstName} {_Client.LastName}] " +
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
