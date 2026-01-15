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
using BankingDTOs.UserDTOs;

namespace Banking_MS.Users
{
    public partial class frmUserDetails : Form
    {
        clsOneUserByIdDTO _User;
        int _UserID;
        public frmUserDetails(int userID)
        {
            InitializeComponent();
            _UserID = userID;
            
        }

        private void _FillUserInfo()
        {
            txtUsername.Text = _User.Username;
            txtSalary.Text = _User.Salary.ToString();
            txtJoined.Text = _User.CreateAt.ToShortDateString();
            txtPermissions.Text = _User.Permissions.ToString();
        }
        private async Task _LoadUserData(int userID)
        {
            _User = await clsUser.GetUserByID(_UserID);

            if (_User == null)
            {
                MessageBox.Show($"Client With ID [{userID}] Doesn't Exists..!", "Warning",
                                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            crtlPersonCard1.LoadPersonInfo(_User.PersonID);
            _FillUserInfo();
            return;
        }
        private async void frmUserDetails_Load(object sender, EventArgs e)
        {
            await _LoadUserData(_UserID);
        }
    }
}
