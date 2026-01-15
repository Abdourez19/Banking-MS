namespace Banking_MS.Transactions
{
    partial class frmDeposit
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblDeposit_Withdraw_FormTitle = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAccountNumber = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.ontxtPhone = new Banking_MS.Global.OnlyNumbersTextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.txtFirstName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gbDeposit_Withdraw_AmountTitle = new System.Windows.Forms.GroupBox();
            this.ontxtAmount = new Banking_MS.Global.OnlyNumbersTextBox();
            this.ontxtAmountPrecision = new Banking_MS.Global.OnlyNumbersTextBox();
            this.lblPoint = new System.Windows.Forms.Label();
            this.btnDeposit_Withdraw = new System.Windows.Forms.Button();
            this.label8 = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.ctrlClientCard1 = new Banking_MS.Global.ctrlClientCard();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.gbDeposit_Withdraw_AmountTitle.SuspendLayout();
            this.SuspendLayout();
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel1.Controls.Add(this.lblDeposit_Withdraw_FormTitle);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(610, 54);
            this.panel1.TabIndex = 3;
            // 
            // lblDeposit_Withdraw_FormTitle
            // 
            this.lblDeposit_Withdraw_FormTitle.AutoSize = true;
            this.lblDeposit_Withdraw_FormTitle.Font = new System.Drawing.Font("Segoe UI", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDeposit_Withdraw_FormTitle.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblDeposit_Withdraw_FormTitle.Location = new System.Drawing.Point(240, 1);
            this.lblDeposit_Withdraw_FormTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDeposit_Withdraw_FormTitle.Name = "lblDeposit_Withdraw_FormTitle";
            this.lblDeposit_Withdraw_FormTitle.Size = new System.Drawing.Size(136, 45);
            this.lblDeposit_Withdraw_FormTitle.TabIndex = 6;
            this.lblDeposit_Withdraw_FormTitle.Text = "Deposit";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtAccountNumber);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.ontxtPhone);
            this.groupBox1.Controls.Add(this.btnSearch);
            this.groupBox1.Controls.Add(this.txtFirstName);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(3, 57);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(610, 154);
            this.groupBox1.TabIndex = 4;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Find Client:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(78, 134);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(395, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Note*: use FirstName - Phone or FirstName - Account Number to Find Client";
            // 
            // txtAccountNumber
            // 
            this.txtAccountNumber.Location = new System.Drawing.Point(427, 52);
            this.txtAccountNumber.Name = "txtAccountNumber";
            this.txtAccountNumber.Size = new System.Drawing.Size(140, 25);
            this.txtAccountNumber.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(427, 32);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(116, 17);
            this.label4.TabIndex = 7;
            this.label4.Text = "Account Number:";
            // 
            // ontxtPhone
            // 
            this.ontxtPhone.Location = new System.Drawing.Point(229, 52);
            this.ontxtPhone.Name = "ontxtPhone";
            this.ontxtPhone.Size = new System.Drawing.Size(140, 25);
            this.ontxtPhone.TabIndex = 5;
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(101)))), ((int)(((byte)(114)))));
            this.btnSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearch.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearch.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSearch.Image = global::Banking_MS.Properties.Resources.search;
            this.btnSearch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSearch.Location = new System.Drawing.Point(229, 83);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(139, 29);
            this.btnSearch.TabIndex = 4;
            this.btnSearch.Text = "Search Client";
            this.btnSearch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click_1);
            // 
            // txtFirstName
            // 
            this.txtFirstName.Location = new System.Drawing.Point(31, 52);
            this.txtFirstName.Name = "txtFirstName";
            this.txtFirstName.Size = new System.Drawing.Size(140, 25);
            this.txtFirstName.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(229, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Phone:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(28, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "FirstName:";
            // 
            // gbDeposit_Withdraw_AmountTitle
            // 
            this.gbDeposit_Withdraw_AmountTitle.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gbDeposit_Withdraw_AmountTitle.Controls.Add(this.ontxtAmount);
            this.gbDeposit_Withdraw_AmountTitle.Controls.Add(this.ontxtAmountPrecision);
            this.gbDeposit_Withdraw_AmountTitle.Controls.Add(this.lblPoint);
            this.gbDeposit_Withdraw_AmountTitle.Controls.Add(this.btnDeposit_Withdraw);
            this.gbDeposit_Withdraw_AmountTitle.Controls.Add(this.label8);
            this.gbDeposit_Withdraw_AmountTitle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gbDeposit_Withdraw_AmountTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbDeposit_Withdraw_AmountTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbDeposit_Withdraw_AmountTitle.Location = new System.Drawing.Point(3, 356);
            this.gbDeposit_Withdraw_AmountTitle.Name = "gbDeposit_Withdraw_AmountTitle";
            this.gbDeposit_Withdraw_AmountTitle.Size = new System.Drawing.Size(610, 69);
            this.gbDeposit_Withdraw_AmountTitle.TabIndex = 9;
            this.gbDeposit_Withdraw_AmountTitle.TabStop = false;
            this.gbDeposit_Withdraw_AmountTitle.Text = "Deposit";
            // 
            // ontxtAmount
            // 
            this.ontxtAmount.Location = new System.Drawing.Point(201, 26);
            this.ontxtAmount.Multiline = true;
            this.ontxtAmount.Name = "ontxtAmount";
            this.ontxtAmount.Size = new System.Drawing.Size(161, 28);
            this.ontxtAmount.TabIndex = 5;
            this.ontxtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ontxtAmount.TextChanged += new System.EventHandler(this.ontxtAmount_TextChanged);
            // 
            // ontxtAmountPrecision
            // 
            this.ontxtAmountPrecision.Location = new System.Drawing.Point(372, 26);
            this.ontxtAmountPrecision.Multiline = true;
            this.ontxtAmountPrecision.Name = "ontxtAmountPrecision";
            this.ontxtAmountPrecision.Size = new System.Drawing.Size(46, 28);
            this.ontxtAmountPrecision.TabIndex = 8;
            this.ontxtAmountPrecision.Text = "00";
            this.ontxtAmountPrecision.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblPoint
            // 
            this.lblPoint.AutoSize = true;
            this.lblPoint.Font = new System.Drawing.Font("Segoe UI Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPoint.Location = new System.Drawing.Point(361, 31);
            this.lblPoint.Name = "lblPoint";
            this.lblPoint.Size = new System.Drawing.Size(14, 20);
            this.lblPoint.TabIndex = 9;
            this.lblPoint.Text = ".";
            // 
            // btnDeposit_Withdraw
            // 
            this.btnDeposit_Withdraw.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(150)))), ((int)(((byte)(111)))));
            this.btnDeposit_Withdraw.Enabled = false;
            this.btnDeposit_Withdraw.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeposit_Withdraw.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDeposit_Withdraw.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnDeposit_Withdraw.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDeposit_Withdraw.Location = new System.Drawing.Point(508, 26);
            this.btnDeposit_Withdraw.Name = "btnDeposit_Withdraw";
            this.btnDeposit_Withdraw.Size = new System.Drawing.Size(71, 28);
            this.btnDeposit_Withdraw.TabIndex = 4;
            this.btnDeposit_Withdraw.Text = "Deposit";
            this.btnDeposit_Withdraw.UseVisualStyleBackColor = false;
            this.btnDeposit_Withdraw.Click += new System.EventHandler(this.btnDeposit_Withdraw_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(29, 32);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(63, 17);
            this.label8.TabIndex = 0;
            this.label8.Text = "Amount:";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnClose.Image = global::Banking_MS.Properties.Resources.btnClose;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(500, 433);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(82, 34);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "Close";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // ctrlClientCard1
            // 
            this.ctrlClientCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(66)))));
            this.ctrlClientCard1.Dock = System.Windows.Forms.DockStyle.Top;
            this.ctrlClientCard1.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctrlClientCard1.Location = new System.Drawing.Point(3, 211);
            this.ctrlClientCard1.Name = "ctrlClientCard1";
            this.ctrlClientCard1.Padding = new System.Windows.Forms.Padding(4);
            this.ctrlClientCard1.Size = new System.Drawing.Size(610, 145);
            this.ctrlClientCard1.TabIndex = 5;
            // 
            // frmDeposit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(120)))), ((int)(((byte)(80)))));
            this.ClientSize = new System.Drawing.Size(616, 473);
            this.Controls.Add(this.gbDeposit_Withdraw_AmountTitle);
            this.Controls.Add(this.ctrlClientCard1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnClose);
            this.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Location = new System.Drawing.Point(520, 150);
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "frmDeposit";
            this.Padding = new System.Windows.Forms.Padding(3);
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "frmDeposit_Withdraw";
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.gbDeposit_Withdraw_AmountTitle.ResumeLayout(false);
            this.gbDeposit_Withdraw_AmountTitle.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private Global.ctrlClientCard ctrlClientCard1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtAccountNumber;
        private System.Windows.Forms.Label label4;
        private Global.OnlyNumbersTextBox ontxtPhone;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.TextBox txtFirstName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblDeposit_Withdraw_FormTitle;
        private System.Windows.Forms.GroupBox gbDeposit_Withdraw_AmountTitle;
        private System.Windows.Forms.Button btnDeposit_Withdraw;
        private System.Windows.Forms.Label label8;
        private Global.OnlyNumbersTextBox ontxtAmount;
        private System.Windows.Forms.Label label3;
        private Global.OnlyNumbersTextBox ontxtAmountPrecision;
        private System.Windows.Forms.Label lblPoint;
    }
}