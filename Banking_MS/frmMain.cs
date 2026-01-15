// Ignore Spelling: frm

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Banking_Business;
using Banking_MS.Clients;
using Banking_MS.Dashboard;
using Banking_MS.Global;
using Banking_MS.Login;
using Banking_MS.Transactions;
using Banking_MS.Users;
using BankingDTOs;
using BankingDTOs.UserDTOs;

namespace Banking_MS
{
    public partial class frmMain : Form
    {
        private readonly Color _ActiveButtonBackColor  = Color.FromArgb(224, 224, 224);
        private readonly Color _ACtiveButtonForeColor = Color.FromArgb(55, 150, 111);
        private bool _IsPanelExpanded = false;
        private frmLogin _FrmLogin = null;


        public frmMain(frmLogin frm)
        {
            InitializeComponent();
            _FrmLogin = frm;
            lblUsername.Text = clsUtile.CurrentUser.Username;
        }


        private bool _IsPermissionGranted(int Permissions, Button button)
        {
            int.TryParse(button.Tag.ToString(), out int permission);

            if ((clsUtile.CurrentUser.Permissions == -1 ) ||
               ((clsUtile.CurrentUser.Permissions & permission) == permission))
                return true;

            else
            {
                MessageBox.Show("You don't have access to this menu, Please contact you Admin!", "Access Denied",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return false;
            }
            
        }
        private void _ButtonExpansionMotion(Panel panel)
        {
            while (_IsPanelExpanded == false)
            {
                panel.Height += 7;
                if (panel.Height == panel.MaximumSize.Height)
                {
                    _IsPanelExpanded = true;
                    tmExtandButton.Stop();
                    return;
                }
            }
            while (_IsPanelExpanded)
            {
                panel.Height -= 7;
                if (panel.Height == panel.MinimumSize.Height)
                {
                    _IsPanelExpanded = false;
                    tmExtandButton.Stop();
                    return;
                }
            }
        }
        private void tmExtandButton_Tick(object sender, EventArgs e)
        {
            tmExtandButton.Start();
        }
        private void _HandleSubMenuButtonsColor (Button button)
        {
            _ResetButtonColor();
            button.BackColor = Color.FromArgb(3, 218, 197);
            button.ForeColor = Color.FromArgb(33, 33, 33);
            
        }



        private void _ResetButtonColor()
        {

            btnDashboard.BackColor = _ActiveButtonBackColor;
            btnDashboard.ForeColor = _ACtiveButtonForeColor;

            btnClients.BackColor = _ActiveButtonBackColor;
            btnClients.ForeColor = _ACtiveButtonForeColor;

            btnUsers.BackColor = _ActiveButtonBackColor;
            btnUsers.ForeColor = _ACtiveButtonForeColor;

            btnTransactions.BackColor = _ActiveButtonBackColor;
            btnTransactions.ForeColor = _ACtiveButtonForeColor;

            btnTransactionsHistory.BackColor = _ActiveButtonBackColor;
            btnTransactionsHistory.ForeColor = _ACtiveButtonForeColor;

            //Clients
            btnClientsList.BackColor = Color.White;
            btnClientsList.ForeColor = _ACtiveButtonForeColor;

            btnAddClient.BackColor = Color.White;
            btnAddClient.ForeColor = _ACtiveButtonForeColor;

            //Users_ActiveButtonBackColor
            btnUsersList.BackColor = Color.White;
            btnUsersList.ForeColor = _ACtiveButtonForeColor;

            btnAddUser.BackColor = Color.White;
            btnAddUser.ForeColor = _ACtiveButtonForeColor;


            //Transactions
            btnDeposit.BackColor = Color.White;
            btnDeposit.ForeColor = _ACtiveButtonForeColor;

            btnWithdraw.BackColor = Color.White;
            btnWithdraw.ForeColor = _ACtiveButtonForeColor;

            btnTransfer.BackColor = Color.White;
            btnTransfer.ForeColor = _ACtiveButtonForeColor;

        }
        //close all panels, reset buttons color to white, set _IsButtonExpanded = false
        private void _ResetButtonsSizeAndColor()
        {
            pnlClients.Size = pnlClients.MinimumSize;
            pnlUsers.Size = pnlUsers.MinimumSize;
            pnlTransactions.Size = pnlTransactions.MinimumSize;

            _IsPanelExpanded = false;

            _ResetButtonColor(); 
        }
        private void _HandleMenuButtonExpansion_Color(Button button)
        {
            _ResetButtonsSizeAndColor();

            button.BackColor = Color.FromArgb(55, 150, 111);
            button.ForeColor = Color.FloralWhite;

            if (button == btnDashboard)
                return;

            if (button == btnClients)
            {
                //pnlClients.Size = pnlClients.MaximumSize;
                _ButtonExpansionMotion(pnlClients);
                return;
            }

            if (button == btnUsers)
            {
                //pnlUsers.Size = pnlUsers.MaximumSize;
                _ButtonExpansionMotion(pnlUsers);
                return;
            }

            if (button == btnTransactions)
            {
                //pnlTransactions.Size = pnlTransactions.MaximumSize;
                _ButtonExpansionMotion(pnlTransactions);
                return;
            }

        }
       

        private void btnDashboard_Click(object sender, EventArgs e)
        {

            if (!_IsPermissionGranted(clsUtile.CurrentUser.Permissions, (Button)sender))
                return;

            _HandleMenuButtonExpansion_Color((Button)sender);
            lblWindowTitle.Text = btnDashboard.Text;
            frmDashboard dashboard = new frmDashboard();
            dashboard.ShowDialog();
        }
        private void btnClients_Click(object sender, EventArgs e)
        {
            if (!_IsPermissionGranted(clsUtile.CurrentUser.Permissions, (Button)sender))
                return;
            _HandleMenuButtonExpansion_Color((Button)sender);
            lblWindowTitle.Text = btnClients.Text;
        }
        private void btnUsers_Click(object sender, EventArgs e)
        {
            if (!_IsPermissionGranted(clsUtile.CurrentUser.Permissions, (Button)sender))
                return;
            _HandleMenuButtonExpansion_Color((Button)sender);
            lblWindowTitle.Text = btnUsers.Text;
        }
        private void btnTransactions_Click(object sender, EventArgs e)
        {
            if (!_IsPermissionGranted(clsUtile.CurrentUser.Permissions, (Button)sender))
                return;
            _HandleMenuButtonExpansion_Color((Button)sender);
            lblWindowTitle.Text =  btnTransactions.Text;
        }
        private void btnTransactionsHistory_Click_1(object sender, EventArgs e)
        {
            if (!_IsPermissionGranted(clsUtile.CurrentUser.Permissions, (Button)sender))
                return;
            _HandleMenuButtonExpansion_Color((Button)sender);
            frmTransactionHistory frm = new frmTransactionHistory();
            frm.ShowDialog();
        }


        // SUB-Menu Buttons
        private void btnClientsList_Click(object sender, EventArgs e)
        {
            _HandleSubMenuButtonsColor((Button)sender);
            frmClientsList frm = new frmClientsList();
            frm.ShowDialog();
        }
        private void btnAddClient_Click(object sender, EventArgs e)
        {
            _HandleSubMenuButtonsColor((Button)sender);
            frmAdd_EditClient frm = new frmAdd_EditClient();
            frm.ShowDialog();
        }
        private void btnUsersList_Click(object sender, EventArgs e)
        {
            _HandleSubMenuButtonsColor((Button)sender);
            frmUsersList frm = new frmUsersList();
            frm.ShowDialog();
        }
        private void btnAddUser_Click(object sender, EventArgs e)
        {
            _HandleSubMenuButtonsColor((Button)sender);
            frmAdd_EditUser frm = new frmAdd_EditUser();
            frm.ShowDialog();
        }
        private void btnDeposit_Click(object sender, EventArgs e)
        {
            _HandleSubMenuButtonsColor((Button)sender);
            frmDeposit frm = new frmDeposit();
            frm.ShowDialog();
        }
        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            _HandleSubMenuButtonsColor((Button)sender);
            frmWithdraw frm = new frmWithdraw();
            frm.ShowDialog();
        }
        private void btnTransfer_Click(object sender, EventArgs e)
        {
            _HandleSubMenuButtonsColor((Button)sender);
            frmTransfer frm = new frmTransfer();
            frm.ShowDialog();
        }
        private void btnTransactionsHistory_Click(object sender, EventArgs e)
        {
            _HandleSubMenuButtonsColor((Button)sender);
            frmTransactionHistory frm = new frmTransactionHistory();
            frm.ShowDialog();
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you Sure you want to Leave?", "Confirm",
                            MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                clsUtile.CurrentUser = null;
                _FrmLogin.Show();
                this.Close();
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you Sure you want to Leave?", "Confirm",
                            MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                clsUtile.CurrentUser = null;
                _FrmLogin.Show();
                this.Close();
            }
        }

        
    }
}
