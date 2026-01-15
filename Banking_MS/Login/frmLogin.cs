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
using Banking_MS.Global;
using BankingDTOs.UserDTOs;

namespace Banking_MS.Login
{
    public partial class frmLogin : Form
    {
        frmLogin _FrmLogin = null;
        private string Username = "";
        private string Password = "";
        enum enConnectionMode { Typing, Registry}
        private enConnectionMode _Mode = enConnectionMode.Typing;

        public frmLogin()
        {
            InitializeComponent();
            _FrmLogin = this;
        }

        

        private async Task _LoadCurrentUserData()
        {
            switch (_Mode)
            {
                case enConnectionMode.Typing:
                    Username = txtUsername.Text.Trim();
                    Password = clsUtile.ComputeHash(txtPassword.Text.Trim());

                    break;

                case enConnectionMode.Registry:
                    if (Username != txtUsername.Text)
                    {
                        Username = txtUsername.Text.Trim();
                        txtPassword.Text = string.Empty;
                        Password = "";
                        _Mode = enConnectionMode.Typing;
                    }

                    break;
            }


            clsCurrentUserDTO _CurrentUser = null;
            _CurrentUser = await clsUser.FindUserByUsernamePassword(Username, Password);

            if (_CurrentUser == null)
            {
                lblIncorrectCredentials.Visible = true;
                return;
            }

            if (cbRememberMe.Checked)
            {
                clsUtile.SaveCredentialsToRegistry(Username, Password);
                _Mode = enConnectionMode.Registry;
            }
            else
            { 
                clsUtile.DeleteCredentials();
                _Mode = enConnectionMode.Typing;
            }

            clsUtile.CurrentUser = _CurrentUser;
            lblIncorrectCredentials.Visible = false;

            frmMain frm = new frmMain(_FrmLogin);
            this.Hide();
            frm.ShowDialog();
        }
        private async void btnLogin_Click(object sender, EventArgs e)
        {
            await _LoadCurrentUserData();
        }
        private void frmLogin_Load(object sender, EventArgs e)
        {
            if (clsUtile.GetStoredCredential(ref Username, ref Password))
            {
                _Mode = enConnectionMode.Registry;
                txtUsername.Text = Username;
                txtPassword.Text = "*******";
            }
            else
            {
                _Mode = enConnectionMode.Typing;
                txtUsername.Text = string.Empty;
                txtPassword.Text = string.Empty;
                return;
            }
        }
        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            TextBox txtbox = (TextBox)sender;

            if (txtbox.Text == string.Empty)
                errorProvider1.SetError(txtbox, "Required Field");
            else
                errorProvider1.SetError(txtbox, null);
        }
    }
}
