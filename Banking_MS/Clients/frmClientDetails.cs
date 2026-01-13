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
using Banking_Business;
using Banking_MS.Global;
using BankingDTOs;

namespace Banking_MS.Clients
{
    public partial class frmClientDetails : Form
    {
        public frmClientDetails(int clientID)
        {
            InitializeComponent();
            LoadClientInfo(clientID);
        }

        private clsOneClientDTO _ClientDTO;
        public clsOneClientDTO Client
        {
            get { return _ClientDTO; }
        }


        public void LoadClientInfo(int clientID)
        {
            _ClientDTO =  clsClient.GetClientById(clientID);

            if (_ClientDTO == null)
            {
                MessageBox.Show($"Client With ID [{clientID}] Doesn't Exists..!", "Warning",
                                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            crtlPersonCard1.LoadPersonInfo(_ClientDTO.PersonID);
            _FillClientInfo();
            return;
        }

        private void _FillClientInfo()
        {
            txtAccountNumber.Text = _ClientDTO.AccountNumber;
            txtBalance.Text = _ClientDTO.Balance.ToString();
            txtJoinedDate.Text = _ClientDTO.CreatedAt.ToShortDateString();
            if (_ClientDTO.IsVIP)
            {
                rbVipTrue.Checked = true;
                rbVipFalse.Enabled = false;
            }
            else
            {
                rbVipFalse.Checked = true;
                rbVipTrue.Enabled = false;
            }
        }
    }
}
