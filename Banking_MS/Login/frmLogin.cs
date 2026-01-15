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

        public frmLogin()
        {
            InitializeComponent();
            _FrmLogin = this;
        }

        

        private async Task _LoadCurrentUserData()
        {
            Username = txtUsername.Text.Trim();

            if (Password.Length < 40)
                Password = clsUtile.ComputeHash(txtPassword.Text.Trim());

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
            }
            else
                clsUtile.DeleteCredentials();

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
                txtUsername.Text = Username;
                //txtPassword.Text = Password;

                txtPassword.Text = "*******";
            }
            else
                return;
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
