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

namespace Banking_MS.Dashboard
{
    public partial class frmDashboard : Form
    {
        int _ClientsCount;
        decimal _TodayIncomes;
        decimal _TodayExpenses;
        public frmDashboard()
        {
            InitializeComponent();
        }



        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private async void frmDashboard_Load(object sender, EventArgs e)
        {
            _ClientsCount =  clsClient.GetClientsCount();
            lblTotalClients.Text = _ClientsCount.ToString();

            _TodayIncomes = await clsClient.GetTodayIncomesAsync();
            lblIncome.Text = _TodayIncomes.ToString();

            _TodayExpenses = await clsClient.GetTodayExpensesAsync();
            lblExpenses.Text = _TodayExpenses.ToString();
        }

    }
}
