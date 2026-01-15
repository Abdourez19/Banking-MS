// Ignore Spelling: frm

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Runtime.Versioning;
using System.Security.Policy;
using System.Security.Principal;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Banking_Business;
using Banking_MS.Global;
using BankingDTOs;


namespace Banking_MS.Clients
{
    public partial class frmClientsList : Form
    {
        int _ClientsCount;
        int _PageNumber = 1;
        int _RowsPerPage = 10;
        string FilterColumn = "";

        private List<clsAllClientsListDTO> _ClientsList;
        frmSendEmail _FrmSendEmail = null;
        
        public frmClientsList()
        {
            InitializeComponent();
            cbRowsPerPage.SelectedIndex = 0;
            _ResetClientsList();
        }

        private void GetClientsCount()
        {
            _ClientsCount = clsClient.GetClientsCount();
        }  
        private void _ResetClientsList ()
        {
            cbFilterBy.SelectedIndex = 0;

            //Total Clients Number
            GetClientsCount();
            lblTotalClients.Text = $"{_ClientsCount}";


            //Get Clients List Depending on pages and Rows per page
            if (int.TryParse(cbRowsPerPage.Text, out int RowsNumber))
                _RowsPerPage = RowsNumber;
            else
                _RowsPerPage = Convert.ToInt32((cbRowsPerPage.SelectedIndex = 1).ToString());

                _ClientsList = clsClient.GetAllClientWithPagination(_RowsPerPage, _PageNumber);
            dgvClientsList.DataSource = _ClientsList;

        } 
        private async Task DeleteClient(int ClientID)
        {
            if (await clsClient.DeleteClientAsync(ClientID))
            {
                MessageBox.Show($"The Client With ID [{ClientID}] Deleted Successfully", "DONE",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                _ResetClientsList();
            }
            else
            {
                MessageBox.Show($"The Client With ID [{ClientID}] Deleted Successfully", "DONE",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void btnClose_Click(object sender, EventArgs e)
        {

            this.Close();
        }
        private  void btnRefreshList_Click(object sender, EventArgs e)
        {
             _ResetClientsList();
        }
        private  void btnNextPage_Click(object sender, EventArgs e)
        {
            _PageNumber += 1;
             _ResetClientsList();
            if (dgvClientsList.Rows.Count < 1)
            {
                _PageNumber -= 1;
                _ResetClientsList();
            }
        }
        private  void btnPreviousPage_Click(object sender, EventArgs e)
        {
            _PageNumber -= 1;

            if (_PageNumber <= 0)
                _PageNumber = 1;
             _ResetClientsList();
            if (dgvClientsList.Rows.Count < 1)
            {
                _PageNumber += 1;
                 _ResetClientsList();
            }
        }
        private  void cbRowsPerPage_SelectedIndexChanged(object sender, EventArgs e)
        {
            _PageNumber = 1;
            _RowsPerPage = Convert.ToInt32(cbRowsPerPage.SelectedItem.ToString());
            _ResetClientsList();
        }
        private  void cbFilterBy_TextChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == string.Empty || cbFilterBy.Text == "None") 
            { 
                cbFilterBy.Text = "None";
                btnSearch.Enabled = false;
                txtSearch.Text = string.Empty;
                _ResetClientsList();
            }

            txtSearch.Enabled = (cbFilterBy.Text != "None");

            if (txtSearch.Enabled)
                txtSearch.Text = "";

            switch (cbFilterBy.Text)
            {
                case "ClientID":
                    FilterColumn = "ClientID";
                    break;
                case "FirstName":
                    FilterColumn = "FirstName";
                    break;
                case "AccountNumber":
                    FilterColumn = "AccountNumber";
                    break;
                case "Phone":
                    FilterColumn = "Phone";
                    break;
                case "Email":
                    FilterColumn = "Email";
                    break;
            }

        }
        private  void btnSearch_Click(object sender, EventArgs e)
        {
            if (txtSearch.Text == string.Empty)
                _ResetClientsList();
            else if (FilterColumn == "ClientID" && !string.IsNullOrEmpty(txtSearch.Text))
            {
                if (int.TryParse(txtSearch.Text, out int ID))
                    _ClientsList =  clsClient.GetAllClientWithPagination(_RowsPerPage, _PageNumber, clientId: ID);

            }
            else if (FilterColumn == "FirstName" && !string.IsNullOrEmpty(txtSearch.Text))
                _ClientsList =  clsClient.GetAllClientWithPagination(_RowsPerPage, _PageNumber, firstName: txtSearch.Text.Trim());
            else if (FilterColumn == "Email" && !string.IsNullOrEmpty(txtSearch.Text))
                _ClientsList =  clsClient.GetAllClientWithPagination(_RowsPerPage, _PageNumber, email: txtSearch.Text.Trim());
            else if (FilterColumn == "Phone" && !string.IsNullOrEmpty(txtSearch.Text))
                _ClientsList =  clsClient.GetAllClientWithPagination(_RowsPerPage, _PageNumber, phone: txtSearch.Text.Trim());
            else if (FilterColumn == "AccountNumber" && !string.IsNullOrEmpty(txtSearch.Text))
                _ClientsList =  clsClient.GetAllClientWithPagination(_RowsPerPage, _PageNumber, accountNumber: txtSearch.Text.Trim());

            dgvClientsList.DataSource = _ClientsList;
            return;
        
    }
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            btnSearch.Enabled = !string.IsNullOrEmpty(txtSearch.Text);
        }



        private void btnAddClient_Click(object sender, EventArgs e)
        {
            frmAdd_EditClient frm = new frmAdd_EditClient();
            frm.OnClientAdded += Frm_OnClientAdded;
            frm.ShowDialog();
        }


        private void ComboBox_PreventTyping_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsPunctuation(e.KeyChar) || char.IsLetterOrDigit(e.KeyChar) ||
                        char.IsControl(e.KeyChar) || char.IsWhiteSpace(e.KeyChar))
                e.Handled = true;
        }
        private async void tsmiDeleteClient_Click(object sender, EventArgs e)
        {
            int.TryParse(dgvClientsList.CurrentRow.Cells["ClientID"].Value.ToString(), out int ID);

            if (MessageBox.Show($"Are You Sure You Want to Delete The Client with ID [{ID}]", "Warning",
                                MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
                await DeleteClient(ID);

        }
        private void tsmiClientDetails_Click(object sender, EventArgs e)
        {

            if (int.TryParse(dgvClientsList.CurrentRow.Cells["ClientID"].Value.ToString(), out int ID))
            {
                frmClientDetails frm = new frmClientDetails(ID);
                frm.ShowDialog();
            }
            else
                return;
        }
        private void tsmiAddNewClient_Click(object sender, EventArgs e)
        {
            frmAdd_EditClient frm = new frmAdd_EditClient();
            frm.OnClientAdded += Frm_OnClientAdded;
            frm.ShowDialog();
        }
        private void tsmiUpdateClient_Click(object sender, EventArgs e)
        {
            if (int.TryParse(dgvClientsList.CurrentRow.Cells["ClientID"].Value.ToString(), out int clientID))
            {
                frmAdd_EditClient frm = new frmAdd_EditClient(clientID);
                frm.OnClientAdded += Frm_OnClientAdded;
                frm.ShowDialog();
            }

        }
        //delegate subscription
        private void Frm_OnClientAdded()
        {
            _ResetClientsList();
        }




        private void tsmiSendEmail_Click(object sender, EventArgs e)
        {
                       
            string SenderEmail = clsUtile.CurrentUser.Email;
            string Receiveremail = dgvClientsList.CurrentRow.Cells["Email"].Value.ToString();
            _FrmSendEmail = new frmSendEmail(SenderEmail, Receiveremail);
            _FrmSendEmail.Show();
            return;
        }
        
    }
}
