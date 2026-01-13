// Ignore Spelling: frm

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Banking.Business;
using Banking_Business;
using BankingDTOs;
using BankingDTOs.ClientDTOs;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Banking_MS.Clients
{
    public partial class frmAdd_EditClient : Form
    {

        enum enMode { AddNew, Update }

        private enMode _Mode = enMode.AddNew;
        clsAddNewClientDTO _ClientToAdd;

        clsOneClientDTO _ClientToUpdate = null;
        int _ClientToUpdateID = -1;


        //delegate to refresh clients list after adding a ne client
        public delegate void ClientAdded();
        public event ClientAdded OnClientAdded;
        protected void RaiseEvent()
        {
            OnClientAdded?.Invoke();
        }

        //Constructors
        public frmAdd_EditClient()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
            this.Text = "ADD NEW CLIENT";
            txtFirstName.Focus();
            _ClientToAdd = new clsAddNewClientDTO();
        }
        public frmAdd_EditClient(int ClientID)
        {
            InitializeComponent();
            _Mode = enMode.Update;
            _ClientToUpdateID = ClientID;
            HandleClientLoadingInfo();
        }

        
        private void LoadClientInfo(int clientID)
        {
            if (!clsClient.IsExistsAsync(clientID))
            {
                MessageBox.Show($"There is no client with ID [{clientID}]..!!", "Warning",
                                    MessageBoxButtons.OK, MessageBoxIcon.Hand);

                return;
            }

            _ClientToUpdate = clsClient.GetClientById(clientID);

        }
        private void _OpenFormAsUpdate()
        {
            
            this.Text = "UPDATE CLIENT";
            lblAddEditClientFormTitle.Text = "Update Client";
            txtFirstName.Focus();
            txtAccountNumber.Enabled = false;
            txtBalance.Enabled = false;
            
        }
        private void _FillFormWithClientInfo()
        {
            if (_ClientToUpdate == null)
            {
                MessageBox.Show($"Please Select a Client To Update!!", "Warning",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            txtFirstName.Text = _ClientToUpdate.FirstName;
            txtMiddleName.Text = _ClientToUpdate.MiddleName;
            txtLastName.Text = _ClientToUpdate.LastName;
            txtEmail.Text = _ClientToUpdate.Email;
            ontxtPhone.Text = _ClientToUpdate.Phone;
            dtpDateOfPicker.Value = _ClientToUpdate.DateOfBirth;
            txtAccountNumber.Text = _ClientToUpdate.AccountNumber;

            rbVipFalse.Checked = _ClientToUpdate.IsVIP == false;
            rbVipTrue.Checked = _ClientToUpdate.IsVIP == true;
        }
        private void HandleClientLoadingInfo()
        {
            LoadClientInfo(_ClientToUpdateID);
            _OpenFormAsUpdate();
            _FillFormWithClientInfo();
        }


        //Add New Mode
        private void CreateNewClientToAdd()
        {
            _ClientToAdd.ClientID = -1;
            _ClientToAdd.FirstName = txtFirstName.Text;
            _ClientToAdd.MiddleName = txtMiddleName.Text;
            _ClientToAdd.LastName = txtLastName.Text;

            
            //Use the same check for phone later to avoid sending an existing number
            _ClientToAdd.Phone = ontxtPhone.Text;
            _ClientToAdd.DateOfBirth = dtpDateOfPicker.Value;
            _ClientToAdd.AccountNumber = txtAccountNumber.Text;
            _ClientToAdd.IsVIP = rbVipTrue.Checked ? true : false;
            _ClientToAdd.Balance = Convert.ToDecimal(txtBalance.Text);
            _ClientToAdd.Email = txtEmail.Text;

            if (! clsClient.IsEmailExists(_ClientToAdd.Email))
            {
                _ClientToAdd.Email = txtEmail.Text;
            }
            else
            {
                MessageBox.Show("Email Already Taken", "Warning", MessageBoxButtons.OK,
                                MessageBoxIcon.Hand);
                _ClientToAdd = new clsAddNewClientDTO();
                return;
            }

        }
        //Update Client Mode
        private void CreateClientToUpdate()
        {
            _ClientToUpdate = new clsOneClientDTO();
            _ClientToUpdate.ClientID = _ClientToUpdateID;
            _ClientToUpdate.FirstName = txtFirstName.Text;
            _ClientToUpdate.MiddleName = txtMiddleName.Text;
            _ClientToUpdate.LastName = txtLastName.Text;
            _ClientToUpdate.Phone = ontxtPhone.Text;
            _ClientToUpdate.DateOfBirth = dtpDateOfPicker.Value;
            _ClientToUpdate.AccountNumber = txtAccountNumber.Text;

            _ClientToUpdate.IsVIP = rbVipFalse.Checked == false ? false : true;
            
        }





        private async void btnSave_Click(object sender, EventArgs e)
        {
            switch (_Mode)
            {
                //Case when adding new client
                case enMode.AddNew:
                    if (!this.ValidateChildren())
                    {
                        MessageBox.Show("You Missed Some Required  Fields", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    CreateNewClientToAdd();
                    if (_ClientToAdd.ClientID is null)
                        return;


                    if (!IsValidEmail(txtEmail.Text))
                    {
                        MessageBox.Show("Email Format Not Valid", "Warning", MessageBoxButtons.OK,
                                    MessageBoxIcon.Hand);
                        return;
                    }


                    if (!clsPerson.IsEmailExists(txtEmail.Text))
                        _ClientToAdd.Email = txtEmail.Text;
                    else
                    {
                        MessageBox.Show("Email Already Taken", "Warning", MessageBoxButtons.OK,
                                        MessageBoxIcon.Hand);
                        return;
                    }




                    if (await clsClient.AddNewClientAsync(_ClientToAdd))
                    {
                        MessageBox.Show($"Client Added Successfully With ID [{_ClientToAdd.ClientID}]", "ADDED",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                        RaiseEvent();
                        this.Close();
                    }

                    else
                        MessageBox.Show($"Error, Unable To Add Client!", "ERROR",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;



                //Case when updating client
                case enMode.Update:
                    if(!this.ValidateChildren())
                    {
                        MessageBox.Show("You Missed Some Required Fields", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Hand);
                        return;
                    }

                    CreateClientToUpdate();



                    if (_ClientToUpdate.Email != txtEmail.Text)
                    {
                        if (!IsValidEmail(txtEmail.Text))
                        {
                            MessageBox.Show("Email Format Not Valid", "Warning", MessageBoxButtons.OK,
                                        MessageBoxIcon.Hand);
                            return;
                        }

                        if (!clsPerson.IsEmailExists(txtEmail.Text))
                        {
                            _ClientToUpdate.Email = txtEmail.Text;
                        }
                        else
                        {
                            MessageBox.Show("Email Is Already Taken, Choose An Other One..! ", "Warning",
                            MessageBoxButtons.OK, MessageBoxIcon.Stop);

                            return;
                        }
                    }
                    else
                        _ClientToUpdate.Email = txtEmail.Text;


                    if (! await clsClient.UpdateClientAsync(_ClientToUpdate))
                    {
                        MessageBox.Show($"Something Went Wrong While Updating The Client", "ERROR",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    MessageBox.Show($"Client Updated Successfully!", "UPDATED",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    RaiseEvent();
                    this.Close();
                    return;
                    
            }
            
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
                if (txtBalance.Text.Contains(","))
                    txtBalance.Text.Replace(",", ".");
                e.Handled = true;
            }
        }
        private void txtEmail_TextChanged(object sender, EventArgs e)
        {
            TextBox textBox = (TextBox)sender;
            if (! IsValidEmail(txtEmail.Text))
            {
                errorProvider.SetError(textBox, "Invalid Email Format");
                
            }
            else
                errorProvider.SetError(textBox, null);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
