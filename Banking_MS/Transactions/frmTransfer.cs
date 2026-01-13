// Ignore Spelling: frm

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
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
using BankingDTOs.UserDTOs;

namespace Banking_MS.Transactions
{
    public partial class frmTransfer : Form
    {
        private clsOneClientDTO _Sender = null;
        private clsOneClientDTO _Recipient = null;  
        private decimal Amount = 0m;
        public frmTransfer()
        {
            InitializeComponent();
        }

        clsPaymentInfoDTO _TransferInfo;

        private bool _CheckSearchBoxes(TextBox firstname, TextBox accountnumber, OnlyNumbersTextBox phone) 
        {

            if ((string.IsNullOrEmpty(firstname.Text) || string.IsNullOrEmpty(phone.Text)) &&
                                    (string.IsNullOrEmpty(accountnumber.Text) || string.IsNullOrEmpty(firstname.Text)))
            {
                errorProvider1.SetError(firstname, "Use Phone Number and firstName Or Account Number and FirstName To Find Client!");
                errorProvider1.SetError(phone, "Use Phone Number and firstName Or Account Number and FirstName To Find Client!");
                errorProvider1.SetError(accountnumber, "Use Phone Number and firstName Or Account Number and FirstName To Find Client!");
                return false;
            }
            else
            {
                errorProvider1.SetError(firstname, null);
                errorProvider1.SetError(phone, null);
                errorProvider1.SetError(accountnumber, null);
                return true;
            }
             
        }
        private async Task<clsOneClientDTO> _LoadClientInfo(TextBox firstname,TextBox accountnumber, OnlyNumbersTextBox phone)
        {
            if (!string.IsNullOrEmpty(firstname.Text) && !string.IsNullOrEmpty(phone.Text))
            {
                return await clsClient.GetClientByFirstNameAndPhoneAsync(firstname.Text, phone.Text);
            }
            else if (!string.IsNullOrEmpty(accountnumber.Text) && !string.IsNullOrEmpty(firstname.Text))
            {
                return await clsClient.GetClientByAccountNumberAndFirstNameAsync(accountnumber.Text, firstname.Text);
            }
            return null;
        }
        private void _ResetForm()
        {
            _Sender = null;
            _Recipient = null;
            Amount = 0m;

            ctrlClientCardSender.ResetControl();
            ctrlClientCardRecipient.ResetControl();
            pnlTransferResult.BackColor = Color.FromArgb(74, 101, 114);

            txtSenderFirstName.Text = "";
            txtRecipientFirstName.Text = "";

            txtSenderAccountNumber.Text = "";
            txtRecipientAccountNumber.Text = "";

            ontxtAmount.Text = "";

            ontxtRecipientPhone.Text = "";
            ontxtSenderPhone.Text = "";
            ontxtAmountPrecision.Text = "00";
        }

        private async Task PerformTransfer()
        {
            _TransferInfo = new clsPaymentInfoDTO();

            _TransferInfo.SenderClientID = _Sender.ClientID;
            _TransferInfo.ReceiverClientID = _Recipient.ClientID;
            _TransferInfo.UserID = clsUtile.CurrentUser.UserID;

            _TransferInfo.Amount = Amount;

            if (MessageBox.Show($"Are you sure you want to transfer amount [{Amount}] to [{_Recipient.AccountNumber}]?",
                "CONFIRM", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
                return;

            if (!await clsTransaction.MakePaymentAsync(_TransferInfo))
            {
                MessageBox.Show($"Something Went Wrong While Trying To Transfer [{Amount:C}] To [{_Recipient.AccountNumber}].",
                    "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                pnlTransferResult.BackColor = Color.Red;
                return;
            }
            pnlTransferResult.BackColor = Color.FromArgb(55, 150, 111);
            MessageBox.Show($"Transferring [{Amount:C}] To [{_Recipient.AccountNumber}] Is Done Successfully.",
                    "SUCCESS", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }



        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private async void btnSearchSender_Click(object sender, EventArgs e)
        {
            if (!_CheckSearchBoxes(txtSenderFirstName, txtSenderAccountNumber, ontxtSenderPhone))
                return;

            _Sender = await _LoadClientInfo(txtSenderFirstName, txtSenderAccountNumber, ontxtSenderPhone);

            if (_Sender == null)
            {
                MessageBox.Show($"Client Not Found, Please Check Typed Info And Try Again!", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ctrlClientCardSender.LoadClientInfo(_Sender);
        }
        private async void ctbSearchRecipient_Click(object sender, EventArgs e)
        {
            if (!_CheckSearchBoxes(txtRecipientFirstName, txtRecipientAccountNumber, ontxtRecipientPhone))
                return;

            _Recipient = await _LoadClientInfo(txtRecipientFirstName, txtRecipientAccountNumber, ontxtRecipientPhone);

            if (_Recipient == null)
            {
                MessageBox.Show($"Client Not Found, Please Check Typed Info And Try Again!", "Not Found",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ctrlClientCardRecipient.LoadClientInfo(_Recipient);

            btnSend.Enabled = true;
        }
        private void ontxtAmount_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(ontxtAmount.Text , out decimal amount))
                Amount = amount;

            if (Amount >= 10)
            {
                pnlRecipient.Enabled = true;
            }
            else
                pnlRecipient.Enabled = false;
        }




        private async void btnSend_Click(object sender, EventArgs e)
        {
            if (_Sender.AccountNumber == _Recipient.AccountNumber)
            {
                MessageBox.Show("Transaction Declined: The source and destination accounts cannot be the same." +
                    " Please verify the beneficiary details and try again.", "Warning",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _ResetForm();
                return;
            }

            if (decimal.TryParse((ontxtAmount.Text + lblPoint.Text + ontxtAmountPrecision.Text), out decimal amount))
                Amount = amount;

            await PerformTransfer();

            _ResetForm();
        }

        
    }
}
