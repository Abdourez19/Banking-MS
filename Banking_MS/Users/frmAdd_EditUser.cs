// Ignore Spelling: frm

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Banking.Business;
using Banking_MS.Global;
using BankingDTOs.UserDTOs;

namespace Banking_MS.Users
{
    public partial class frmAdd_EditUser : Form
    {

        enum enMode { AddNew, Update };
        enMode _Mode = enMode.AddNew;
        int _Permissions = 1;
        clsAddNewUserDTO _UserToAdd;
        clsOneUserByIdDTO _UserToUpdate;
        private int _UserID;



        //delegate 
        public delegate void UserAddedSuccessfully();
        public event UserAddedSuccessfully OnUserAdded;
        private void RaiseEvent ()
        {
            OnUserAdded?.Invoke();
        }

        public frmAdd_EditUser()
        {
            InitializeComponent();
        }

        public frmAdd_EditUser(int userID)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _UserID = userID;
            //OpenFormAsUpdate();
        }
        private async void frmAdd_EditUser_Load(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update)
                await OpenFormAsUpdate();
            else
                return;
        }

        private async Task OpenFormAsUpdate()
        {
            lblAddEditUserFormTitle.Text = "Update User";
            lblOldPassword.Text = "Old Password:";
            txtNewPassord.Visible = true;
            lblNewPassword.Visible = true;

            _UserToUpdate =  await clsUser.GetUserByID(_UserID);

            if (_UserToUpdate == null)
            {
                MessageBox.Show($"No User Found With ID[{_UserID}], Please Check The ID and Try Again", "ERROR",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            txtFirstName.Text = _UserToUpdate.FirstName;
            txtMiddleName.Text = _UserToUpdate.MiddleName;
            txtLastName.Text = _UserToUpdate.LastName;
            txtEmail.Text = _UserToUpdate.Email;
            ontxtPhone.Text = _UserToUpdate.PhoneNumber;

            dtpDateOfPicker.Value = _UserToUpdate.DateOfBirth;

            txtUsername.Text = _UserToUpdate.Username;
            txtSalary.Text = _UserToUpdate.Salary.ToString();

            if (_UserToUpdate.Permissions == -1)
            {
                cbDashboard.Checked = true;
                cbManageClients.Checked = true;
                cbManageUsers.Checked = true;
                cbManageTransactions.Checked = true;
                cbTransactionsHistory.Checked = true;
                return;
            }
            
            if ((_UserToUpdate.Permissions & Convert.ToInt32(cbDashboard.Tag)) == Convert.ToInt32(cbDashboard.Tag))
                cbDashboard.Checked = true;

            if ((_UserToUpdate.Permissions & Convert.ToInt32(cbManageClients.Tag)) == Convert.ToInt32(cbManageClients.Tag))
                cbManageClients.Checked = true;

            if ((_UserToUpdate.Permissions & Convert.ToInt32(cbManageUsers.Tag)) == Convert.ToInt32(cbManageUsers.Tag))
                cbManageUsers.Checked = true;

            if ((_UserToUpdate.Permissions & Convert.ToInt32(cbManageTransactions.Tag)) == Convert.ToInt32(cbManageTransactions.Tag))
                cbManageTransactions.Checked = true;

            if ((_UserToUpdate.Permissions & Convert.ToInt32(cbTransactionsHistory.Tag)) == Convert.ToInt32(cbTransactionsHistory.Tag))
                cbTransactionsHistory.Checked = true;


        }





        private void CreateUserToAdd()
        {
            _UserToAdd = new clsAddNewUserDTO();

            _UserToAdd.FirstName = txtFirstName.Text;
            _UserToAdd.MiddleName = txtMiddleName.Text;
            _UserToAdd.LastName = txtLastName.Text;
            _UserToAdd.Email = txtEmail.Text;
            _UserToAdd.PhoneNumber = ontxtPhone.Text;
            _UserToAdd.DateOfBirth = dtpDateOfPicker.Value;

            _UserToAdd.Username = txtUsername.Text;

            _UserToAdd.Password = clsUtile.ComputeHash(txtPassword.Text);

            if (decimal.TryParse(txtSalary.Text.ToString(), out decimal salary))
                _UserToAdd.Salary = salary;

            _UserToAdd.Permissions = _Permissions;

        }
        private async Task UpdateUserInfo()
        {
            _UserToUpdate = await clsUser.GetUserByID(_UserID);
            _UserToUpdate.FirstName = txtFirstName.Text;
            _UserToUpdate.MiddleName = txtMiddleName.Text;
            _UserToUpdate.LastName = txtLastName.Text;
            _UserToUpdate.PhoneNumber = ontxtPhone.Text;
            _UserToUpdate.DateOfBirth = dtpDateOfPicker.Value;



            _UserToUpdate.Username = txtUsername.Text;
            _UserToUpdate.Salary = Convert.ToDecimal(txtSalary.Text);
            _UserToUpdate.Permissions = _Permissions;


        }
        private async Task<bool> SaveNewUser()
        {
            if (!await clsUser.AddNewUserAsync(_UserToAdd))
                return false;

            MessageBox.Show($"User Added Successfully With Id [{_UserToAdd.UserID}]", "SUCCESS",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }




        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private async void btnSave_Click(object sender, EventArgs e)
        {
            switch (_Mode)
            {
                case enMode.AddNew:

                    if (!this.ValidateChildren())
                    {
                        MessageBox.Show("You missed some required Fields..! ", "Warning",
                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }


                    CreateUserToAdd();

                    if (!IsValidEmail(txtEmail.Text))
                    {
                        MessageBox.Show("Email Format Not Valid", "Warning", MessageBoxButtons.OK,
                                    MessageBoxIcon.Hand);
                        return;
                    }

                    if (!clsPerson.IsEmailExists(txtEmail.Text))
                        _UserToAdd.Email = txtEmail.Text;

                    else
                    {
                        MessageBox.Show("Email Already Taken", "Warning", MessageBoxButtons.OK,
                                        MessageBoxIcon.Hand);
                        return;
                    }

                    if (txtPassword.Text != txtNewPassord.Text)
                    {
                        MessageBox.Show("Password Confirmation Doesn't Match..!", "Warning",
                                        MessageBoxButtons.OK, MessageBoxIcon.Hand);
                        return;
                    }
                    if (await SaveNewUser())
                    {
                        RaiseEvent();
                        this.Close();
                    }
                    else
                        MessageBox.Show("Something went wrong while trying to add user!\n" +
                            "Try again with another username.", "ERROR",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;




                    //update
                case enMode.Update:
                    if (!this.ValidateChildren())
                    {
                        MessageBox.Show("You missed some required Fields..! ", "Warning",
                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                        return;
                    }

                    await UpdateUserInfo();

                    if (_UserToUpdate.Email != txtEmail.Text)
                    {
                        if (!IsValidEmail(txtEmail.Text))
                        {
                            MessageBox.Show("Email Format Not Valid", "Warning", MessageBoxButtons.OK,
                                        MessageBoxIcon.Hand);
                            return;
                        }

                        if (!clsPerson.IsEmailExists(txtEmail.Text))
                            _UserToUpdate.Email = txtEmail.Text;
                        else
                        {
                            MessageBox.Show("Email Is Already Taken, Choose An Other One..! ", "Warning",
                            MessageBoxButtons.OK, MessageBoxIcon.Stop);
                            return;
                        }
                    }
                    else
                        _UserToUpdate.Email = txtEmail.Text;


                    if (_UserToUpdate.Password == clsUtile.ComputeHash(txtPassword.Text)
                            && !string.IsNullOrEmpty(txtNewPassord.Text))
                        _UserToUpdate.Password = clsUtile.ComputeHash(txtNewPassord.Text);
                    else
                    {
                        MessageBox.Show("Old Password Doesn't match Your password..!", "Warning",
                                            MessageBoxButtons.OK, MessageBoxIcon.Hand);
                        return;
                    }



                    if (await clsUser.UpdateUserAsync(_UserToUpdate))
                    {
                        MessageBox.Show("User Updated Successfully..", "DONE",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                        RaiseEvent();
                        this.Close();
                    }
                    else
                        MessageBox.Show("Something Went Wrong While Trying To Add User! ", "ERROR",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);

                    return;
            }

        }

        private void cbPermissions_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox checkbox = (CheckBox)sender;

            int.TryParse(checkbox.Tag.ToString(), out int value);

            if (checkbox.Checked)
                _Permissions += value;
            else
                _Permissions -= value;
        }
        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            // Pattern breakdown:
            // ^[^@\s]+   -> Start with characters that are NOT @ or whitespace
            // @          -> Must have an @ symbol
            // [^@\s]+    -> Followed by characters that are NOT @ or whitespace
            // \.         -> Must have a dot
            // [^@\s]+$   -> End with characters that are NOT @ or whitespace
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";

            return Regex.IsMatch(email, pattern, RegexOptions.IgnoreCase);
        }


        private void txtRequired_Validating(object sender, CancelEventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                errorProvider.SetError(textBox, "Required Field");
                e.Cancel = true;
            }
            else
            {
                errorProvider.SetError(textBox, null);
                e.Cancel = false;
            }
        }
        private void txtEmailValidation_Validating(object sender, CancelEventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (string.IsNullOrWhiteSpace(textBox.Text))
            {
                errorProvider.SetError(textBox, "Required Field");
                e.Cancel = true;
            }
 
            else
            {
                errorProvider.SetError(textBox, null);
                e.Cancel = false;
            }
        }
        private void txtNonNumericInput_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetter(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                // If it's not a letter , mark it as "handled" 
                // so the TextBox ignores it.
                e.Handled = true;
            }
        }
        private void txtNum_Letters_Only_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                // If it's not a letter , mark it as "handled" 
                // so the TextBox ignores it.
                e.Handled = true;
            }
        }
        private void txtNumericInputOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                // If it's not a number , mark it as "handled" 
                // so the TextBox ignores it.
                if (txtSalary.Text.Contains(","))
                    txtSalary.Text.Replace(",", ".");
                e.Handled = true;
            }
        }
        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (!IsValidEmail(txtEmail.Text))
            {
                errorProvider.SetError(textBox, "Invalid Email Format");
            }
            else
                errorProvider.SetError(textBox, null);
        }
        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsWhiteSpace(e.KeyChar))
                e.Handled = true;
        }

        
    }
}
