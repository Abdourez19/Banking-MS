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
using BankingDTOs.TransactionDTOs;
using BankingDTOs.UserDTOs;

namespace Banking_MS.Transactions
{
    public partial class frmTransactionHistory : Form
    {

        int _historyCount = 0;
        int _PageNumber = 1;
        int _RowsPerPage = 0;
        List<clsAllUsersDTO> _Userslist;

        List<clsTransactionHistoryDTO> TransactionHistory;

        public frmTransactionHistory()
        {
            InitializeComponent();
        }

        private async void frmTransactionHistory_Load(object sender, EventArgs e)
        {
            await _ResetTransactionHistory();
        }


        
        private async Task _FillUsersComboBox()
        {
            cbOperators.Items.Clear();

            _Userslist = await clsUser.GetUsersList();

            foreach (var user in _Userslist) 
                cbOperators.Items.Add(user.Username);

            dtpTransactionDate.MaxDate = DateTime.Now;
        }
        private async Task _ResetTransactionHistory()
        {

             await _FillUsersComboBox();

             if (int.TryParse(cbRowsPerPage.Text, out int RowsNumber)) 
                _RowsPerPage = RowsNumber;

            //Create Pagination Info
            clsTransactionPaginationInfo PaginationInfo = new clsTransactionPaginationInfo();
            PaginationInfo.ClientName = txtClientName.Text;
            PaginationInfo.OperatorUsername = cbOperators.Text;
            PaginationInfo.TransactionType = cbTransactionTypes.Text;
            PaginationInfo.PageNumber = Convert.ToInt32(_PageNumber);

            if (!dtpTransactionDate.Checked)
                PaginationInfo.TransactionDate = null;
            else
                PaginationInfo.TransactionDate = dtpTransactionDate.Value.ToShortDateString();

                PaginationInfo.RowsPerPage = Convert.ToInt32(_RowsPerPage);

            _historyCount = await clsTransaction.GetTransactionsCountAsync();
            lblTotalTransactionsNumber.Text = $"{_historyCount}";

            //Load Transaction History List
            TransactionHistory = await clsTransaction.GetTransactionsHistoryDetailsWithPaginationAsync(PaginationInfo);
            dgvTransactiosHistory.DataSource = TransactionHistory;


            if (TransactionHistory.Count <= 0)
                lblEmptyTransactionHistory.Visible = true;
            else
                lblEmptyTransactionHistory.Visible = false;

        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void ComboBox_PreventTyping_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsPunctuation(e.KeyChar) || char.IsLetterOrDigit(e.KeyChar) ||
                        char.IsWhiteSpace(e.KeyChar))
                e.Handled = true;
        }
        private void cbRecordsPerPage_PreventTyping_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsPunctuation(e.KeyChar) || char.IsLetterOrDigit(e.KeyChar) ||
                        char.IsControl(e.KeyChar) || char.IsWhiteSpace(e.KeyChar))
                e.Handled = true;
        }
        private void txtClientName_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsNumber(e.KeyChar) || char.IsSymbol(e.KeyChar) || char.IsPunctuation(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private async void btnFilter_Click(object sender, EventArgs e)
        {

            await _ResetTransactionHistory();
        }
        private async void btnNextPage_Click(object sender, EventArgs e)
        {
            _PageNumber += 1;
            await _ResetTransactionHistory();

            if (dgvTransactiosHistory.Rows.Count < 1)
            {
                _PageNumber -= 1;
                await _ResetTransactionHistory();
            }
        }
        private async void btnPreviousPage_Click(object sender, EventArgs e)
        {
            _PageNumber -= 1;

            if (_PageNumber <= 0)
                _PageNumber = 1;

            await _ResetTransactionHistory();

            if (dgvTransactiosHistory.Rows.Count < 1)
            {
                _PageNumber += 1;
                await _ResetTransactionHistory();
            }
        }
        private async void cbRowsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            _PageNumber = 1;
            await _ResetTransactionHistory();
        }
        private async void btnResetFilter_Click(object sender, EventArgs e)
        {
            txtClientName.Clear();
            cbOperators.Text = string.Empty;
            cbTransactionTypes.Text = string.Empty;
            _PageNumber = 1;
            dtpTransactionDate.Checked = false;
            await _ResetTransactionHistory();
        }

    }
}
