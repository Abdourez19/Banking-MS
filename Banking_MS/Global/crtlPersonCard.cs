// Ignore Spelling: crtl cls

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
using BankingDTOs.PersonDTOs;

namespace Banking_MS.Global
{
    public partial class crtlPersonCard : UserControl
    {
        public crtlPersonCard()
        {
            InitializeComponent();
        }
        private int _PersonID = -1;
        private clsLoadPersonInfoDTO _Person;
        public int PersonID
        {
            get { return _PersonID; }
        }
        public clsLoadPersonInfoDTO Peron
        {
            get { return _Person; }
        }
        private void _FillPersonInfoControl()
        {
            txtFirstName.Text = _Person.FirstName;
            txtMiddleName.Text = _Person.MiddleName;
            txtLastName.Text = _Person.LastName;
            txtEmail.Text = _Person.Email;
            ontxtPhone.Text = _Person.Phone;
            dtpDateOfPicker.Value = _Person.DateOfBirth;
            dtpDateOfPicker.Enabled = false;
        }
        public async void LoadPersonInfo (int personID)
        {
            
            _Person = await clsPerson.GetPersonInfoAsync(personID);
            //_PersonID = _Person.PersonID;
            if (_Person == null)
            {
                MessageBox.Show($"Person with ID {PersonID} Doesn't exist!", "Alert",
                                                    MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            _FillPersonInfoControl();
            
        }


        

       



       
    }
}
