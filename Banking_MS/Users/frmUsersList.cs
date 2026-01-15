// Ignore Spelling: frm

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Banking.Business;
using Banking_Business;
using Banking_MS.Global;
using BankingDTOs;
using BankingDTOs.UserDTOs;

namespace Banking_MS.Users
{
    public partial class frmUsersList : Form
    {
        int _UsersCount;
        int _PageNumber = 1;
        int _RowsPerPage = 10;
        string FilterColumn = "";
        private List<clsAllUsersDTO> _UsersList;


        public frmUsersList()
        {
            InitializeComponent();
            cbRowsPerPage.SelectedIndex = 0;
            _ResetUsersList();
        }

        private void GetUsersCount()
        {
            _UsersCount = clsUser.GetUsersCount();
        }
        private void _ResetUsersList()
        {
            cbFilterBy.SelectedIndex = 0;

            //Total Clients Number
            GetUsersCount();
            lblTotalUsers.Text = $"{_UsersCount}";


            //Get Clients List Depending on pages and Rows per page
            if (int.TryParse(cbRowsPerPage.Text, out int RowsNumber))
                _RowsPerPage = RowsNumber;
            else
                _RowsPerPage = Convert.ToInt32((cbRowsPerPage.SelectedIndex = 1).ToString());

            _UsersList = clsUser.GetAllClientWithPaging(_RowsPerPage, _PageNumber);
            dgvUsersList.DataSource = _UsersList;

        }








        private void ComboBox_PreventTyping_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsPunctuation(e.KeyChar) || char.IsLetterOrDigit(e.KeyChar) ||
                        char.IsControl(e.KeyChar) || char.IsWhiteSpace(e.KeyChar))
                e.Handled = true;
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnRefreshList_Click(object sender, EventArgs e)
        {
            _ResetUsersList();
        }
        private void btnNextPage_Click(object sender, EventArgs e)
        {
            _PageNumber += 1;
            _ResetUsersList();
            if (dgvUsersList.Rows.Count < 1)
            {
                _PageNumber -= 1;
                _ResetUsersList();
            }
        }
        private void btnPreviousPage_Click(object sender, EventArgs e)
        {
            _PageNumber -= 1;

            if (_PageNumber <= 0)
                _PageNumber = 1; 

            _ResetUsersList();
            if (dgvUsersList.Rows.Count < 1)
            {
                _PageNumber += 1;
                _ResetUsersList();
            }
        }
        private void cbRowsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            _PageNumber = 1;
            _RowsPerPage = Convert.ToInt32(cbRowsPerPage.SelectedItem.ToString());
            _ResetUsersList();
        }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            btnSearch.Enabled = !string.IsNullOrEmpty(txtSearch.Text);
        }


        private void cbFilterBy_TextChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == string.Empty || cbFilterBy.Text == "None")
            {
                cbFilterBy.Text = "None";
                btnSearch.Enabled = false;
                txtSearch.Text = string.Empty;
                _ResetUsersList();
            }

            txtSearch.Enabled = (cbFilterBy.Text != "None");

            if (txtSearch.Enabled)
                txtSearch.Text = "";

            switch (cbFilterBy.Text)
            {
                case "UserID":
                    FilterColumn = "UserID";
                    break;
                case "FirstName":
                    FilterColumn = "FirstName";
                    break;
                case "Username":
                    FilterColumn = "Username";
                    break;
                case "Phone":
                    FilterColumn = "Phone";
                    break;
                case "Email":
                    FilterColumn = "Email";
                    break;
            }

        }
        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text == string.Empty)
                _ResetUsersList();

            else if (FilterColumn == "UserID" && !string.IsNullOrEmpty(txtSearch.Text))
            {
                if (int.TryParse(txtSearch.Text, out int ID))
                    _UsersList = clsUser.GetAllClientWithPaging(_RowsPerPage, _PageNumber, UserID: ID);

            }
            else if (FilterColumn == "FirstName" && !string.IsNullOrEmpty(txtSearch.Text))
                _UsersList = clsUser.GetAllClientWithPaging(_RowsPerPage, _PageNumber, FullName: txtSearch.Text.Trim());
            else if (FilterColumn == "Email" && !string.IsNullOrEmpty(txtSearch.Text))
                _UsersList = clsUser.GetAllClientWithPaging(_RowsPerPage, _PageNumber, email: txtSearch.Text.Trim());
            else if (FilterColumn == "Phone" && !string.IsNullOrEmpty(txtSearch.Text))
                _UsersList = clsUser.GetAllClientWithPaging(_RowsPerPage, _PageNumber, phone: txtSearch.Text.Trim());
            else if (FilterColumn == "Username" && !string.IsNullOrEmpty(txtSearch.Text))
                _UsersList = clsUser.GetAllClientWithPaging(_RowsPerPage, _PageNumber, Username: txtSearch.Text.Trim());

            dgvUsersList.DataSource = _UsersList;
            return;

        }
        private void cbFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsPunctuation(e.KeyChar) || char.IsLetterOrDigit(e.KeyChar) ||
                        char.IsControl(e.KeyChar) || char.IsWhiteSpace(e.KeyChar))
                e.Handled = true;
        }



        private void tsmiUserDetails_Click(object sender, EventArgs e)
        {
            if (dgvUsersList.CurrentRow == null)
            {
                MessageBox.Show($"There is no User Selected", "STOP",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (int.TryParse(dgvUsersList.CurrentRow.Cells["UserID"].Value.ToString(), out int UserID))
            {
                frmUserDetails frm = new frmUserDetails(UserID);
                frm.ShowDialog();
            }
            else
                return;
        }
        private void tsmiAddNewUser_Click(object sender, EventArgs e)
        {
            frmAdd_EditUser frm = new frmAdd_EditUser();
            frm.OnUserAdded += Frm_OnUserAddedOrUpdated;
            frm.ShowDialog();
        }
        private void Frm_OnUserAddedOrUpdated()
        {
            _ResetUsersList();
        }
        private void tsmiUpdateUser_Click(object sender, EventArgs e)
        {
            if (dgvUsersList.CurrentRow == null)
            {
                MessageBox.Show($"There is no User Selected", "STOP",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (int.TryParse(dgvUsersList.CurrentRow.Cells["UserID"].Value.ToString(), out int UserID))
            {
                frmAdd_EditUser frm = new frmAdd_EditUser(UserID);
                frm.OnUserAdded += Frm_OnUserAddedOrUpdated;
                frm.ShowDialog();
            }
        }
        private async void tsmiDeleteUser_Click(object sender, EventArgs e)
        {
            

            if (dgvUsersList.CurrentRow == null)
            {
                MessageBox.Show($"There is no User Selected", "STOP",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (int.TryParse(dgvUsersList.CurrentRow.Cells["UserID"].Value.ToString(), out int ID))
            {
                if (clsUtile.CurrentUser.UserID == ID)
                {
                    MessageBox.Show($"Current user can't be deleted!", "WARNING",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                if (MessageBox.Show($"Are You Sure You Want To Delete This User With ID [{ID}]", "CONFIRM",
                    MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
                {
                    return;
                }
                if(await clsUser.DeleteUserAsync(ID))
                {
                    MessageBox.Show($"User With ID [{ID}] Deleted Successfully..", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _ResetUsersList();
                    return;
                }
                MessageBox.Show($"Something went wrong While Trying to Delete This User..!", "Deleted",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show($"Please Select an User To Delete", "Warning",
                    MessageBoxButtons.OK);

        }
        private void tsmiSendEmail_Click(object sender, EventArgs e)
        {
            if (dgvUsersList.CurrentRow == null)
            {
                MessageBox.Show($"There is no User Selected", "STOP",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            MessageBox.Show("Sending Email Feature Will Be Added Soon", "ALERT",
               MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            frmAdd_EditUser frm = new frmAdd_EditUser();
            frm.OnUserAdded += Frm_OnUserAddedOrUpdated;
            frm.ShowDialog();
        }
    }
}
