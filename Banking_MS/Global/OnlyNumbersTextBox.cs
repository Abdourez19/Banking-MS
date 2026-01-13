using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Banking_MS.Global
{
    public partial class OnlyNumbersTextBox : TextBox
    {
        public OnlyNumbersTextBox()
        {
            InitializeComponent();
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            base.OnKeyPress(e);

            // Check if the key is NOT a digit (0-9) AND NOT a control key (like Backspace)
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                // If it's not a number or backspace, mark it as "handled" 
                // so the TextBox ignores it.
                e.Handled = true;
            }
        }
    }
}
