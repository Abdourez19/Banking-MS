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
        public frmLogin()
        {
            InitializeComponent();
        }


        private async Task _LoadCurrentUserData()
        {
            string Username = txtUsername.Text.Trim();
            string Password = clsUtile.ComputeHash(txtPassword.Text.Trim());

            clsCurrentUserDTO _CurrentUser = new clsCurrentUserDTO();
            _CurrentUser = await clsUser.FindUserByUsernamePassword(Username, Password);

            if (_CurrentUser == null)
            {
                lblIncorrectCredentials.Visible = true;
                return;
            }

            clsUtile.CurrentUser = _CurrentUser;
            lblIncorrectCredentials.Visible = false;

            frmMain frm = new frmMain();
            this.Hide();
            frm.ShowDialog();
        }

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            await _LoadCurrentUserData();
        }
    }
}
