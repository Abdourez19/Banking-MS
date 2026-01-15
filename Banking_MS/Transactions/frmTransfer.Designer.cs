namespace Banking_MS.Transactions
{
    partial class frmTransfer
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
            this.pnpSender = new System.Windows.Forms.Panel();
            this.gbDeposit_Withdraw_AmountTitle = new System.Windows.Forms.GroupBox();
            this.lblPoint = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSenderAccountNumber = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnSearchSender = new System.Windows.Forms.Button();
            this.txtSenderFirstName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblSender = new System.Windows.Forms.Label();
            this.btnClose = new System.Windows.Forms.Button();
            this.pnlRecipient = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtRecipientAccountNumber = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.ctbSearchRecipient = new System.Windows.Forms.Button();
            this.txtRecipientFirstName = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblRecipient = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.btnSend = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.pnlTransferResult = new System.Windows.Forms.Panel();
            this.ctrlClientCardRecipient = new Banking_MS.Global.ctrlClientCard();
            this.ontxtRecipientPhone = new Banking_MS.Global.OnlyNumbersTextBox();
            this.ontxtAmount = new Banking_MS.Global.OnlyNumbersTextBox();
            this.ontxtAmountPrecision = new Banking_MS.Global.OnlyNumbersTextBox();
            this.ctrlClientCardSender = new Banking_MS.Global.ctrlClientCard();
            this.ontxtSenderPhone = new Banking_MS.Global.OnlyNumbersTextBox();
            this.pnpSender.SuspendLayout();
            this.gbDeposit_Withdraw_AmountTitle.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.pnlRecipient.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnpSender
            // 
            this.pnpSender.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(150)))), ((int)(((byte)(111)))));
            this.pnpSender.Controls.Add(this.gbDeposit_Withdraw_AmountTitle);
            this.pnpSender.Controls.Add(this.ctrlClientCardSender);
            this.pnpSender.Controls.Add(this.groupBox1);
            this.pnpSender.Controls.Add(this.panel2);
            this.pnpSender.Location = new System.Drawing.Point(5, 94);
            this.pnpSender.Name = "pnpSender";
            this.pnpSender.Padding = new System.Windows.Forms.Padding(4);
            this.pnpSender.Size = new System.Drawing.Size(547, 432);
            this.pnpSender.TabIndex = 0;
            // 
            // gbDeposit_Withdraw_AmountTitle
            // 
            this.gbDeposit_Withdraw_AmountTitle.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.gbDeposit_Withdraw_AmountTitle.Controls.Add(this.ontxtAmount);
            this.gbDeposit_Withdraw_AmountTitle.Controls.Add(this.ontxtAmountPrecision);
            this.gbDeposit_Withdraw_AmountTitle.Controls.Add(this.lblPoint);
            this.gbDeposit_Withdraw_AmountTitle.Controls.Add(this.label8);
            this.gbDeposit_Withdraw_AmountTitle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.gbDeposit_Withdraw_AmountTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.gbDeposit_Withdraw_AmountTitle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gbDeposit_Withdraw_AmountTitle.Location = new System.Drawing.Point(4, 358);
            this.gbDeposit_Withdraw_AmountTitle.Name = "gbDeposit_Withdraw_AmountTitle";
            this.gbDeposit_Withdraw_AmountTitle.Size = new System.Drawing.Size(539, 69);
            this.gbDeposit_Withdraw_AmountTitle.TabIndex = 14;
            this.gbDeposit_Withdraw_AmountTitle.TabStop = false;
            this.gbDeposit_Withdraw_AmountTitle.Text = "Transfer";
            // 
            // lblPoint
            // 
            this.lblPoint.AutoSize = true;
            this.lblPoint.Font = new System.Drawing.Font("Segoe UI Black", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPoint.Location = new System.Drawing.Point(473, 28);
            this.lblPoint.Name = "lblPoint";
            this.lblPoint.Size = new System.Drawing.Size(14, 20);
            this.lblPoint.TabIndex = 7;
            this.lblPoint.Text = ".";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI Black", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(28, 34);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(63, 17);
            this.label8.TabIndex = 0;
            this.label8.Text = "Amount:";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtSenderAccountNumber);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.ontxtSenderPhone);
            this.groupBox1.Controls.Add(this.btnSearchSender);
            this.groupBox1.Controls.Add(this.txtSenderFirstName);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(4, 59);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(539, 154);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Find Client:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label3.Location = new System.Drawing.Point(83, 131);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(395, 13);
            this.label3.TabIndex = 10;
            this.label3.Text = "Note*: use FirstName - Phone or FirstName - Account Number to Find Client";
            // 
            // txtSenderAccountNumber
            // 
            this.txtSenderAccountNumber.Location = new System.Drawing.Point(389, 52);
            this.txtSenderAccountNumber.Name = "txtSenderAccountNumber";
            this.txtSenderAccountNumber.Size = new System.Drawing.Size(140, 25);
            this.txtSenderAccountNumber.TabIndex = 8;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(389, 32);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(116, 17);
            this.label4.TabIndex = 7;
            this.label4.Text = "Account Number:";
            // 
            // btnSearchSender
            // 
            this.btnSearchSender.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(101)))), ((int)(((byte)(114)))));
            this.btnSearchSender.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchSender.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchSender.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.btnSearchSender.Image = global::Banking_MS.Properties.Resources.search;
            this.btnSearchSender.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSearchSender.Location = new System.Drawing.Point(211, 83);
            this.btnSearchSender.Name = "btnSearchSender";
            this.btnSearchSender.Size = new System.Drawing.Size(139, 29);
            this.btnSearchSender.TabIndex = 4;
            this.btnSearchSender.Text = "Search Client";
            this.btnSearchSender.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSearchSender.UseVisualStyleBackColor = false;
            this.btnSearchSender.Click += new System.EventHandler(this.btnSearchSender_Click);
            // 
            // txtSenderFirstName
            // 
            this.txtSenderFirstName.Location = new System.Drawing.Point(31, 52);
            this.txtSenderFirstName.Name = "txtSenderFirstName";
            this.txtSenderFirstName.Size = new System.Drawing.Size(140, 25);
            this.txtSenderFirstName.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(210, 32);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(50, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Phone:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(31, 32);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "FirstName:";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel2.Controls.Add(this.lblSender);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(4, 4);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(539, 55);
            this.panel2.TabIndex = 11;
            // 
            // lblSender
            // 
            this.lblSender.AutoSize = true;
            this.lblSender.Font = new System.Drawing.Font("Segoe UI", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSender.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblSender.Location = new System.Drawing.Point(218, 1);
            this.lblSender.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSender.Name = "lblSender";
            this.lblSender.Size = new System.Drawing.Size(124, 45);
            this.lblSender.TabIndex = 6;
            this.lblSender.Text = "Sender";
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Red;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnClose.Image = global::Banking_MS.Properties.Resources.btnClose;
            this.btnClose.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClose.Location = new System.Drawing.Point(1030, 490);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(80, 34);
            this.btnClose.TabIndex = 10;
            this.btnClose.Text = "Close";
            this.btnClose.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // pnlRecipient
            // 
            this.pnlRecipient.BackColor = System.Drawing.Color.Maroon;
            this.pnlRecipient.Controls.Add(this.ctrlClientCardRecipient);
            this.pnlRecipient.Controls.Add(this.groupBox3);
            this.pnlRecipient.Controls.Add(this.panel4);
            this.pnlRecipient.Enabled = false;
            this.pnlRecipient.Location = new System.Drawing.Point(556, 94);
            this.pnlRecipient.Name = "pnlRecipient";
            this.pnlRecipient.Padding = new System.Windows.Forms.Padding(4);
            this.pnlRecipient.Size = new System.Drawing.Size(554, 362);
            this.pnlRecipient.TabIndex = 15;
            // 
            // groupBox3
            // 
            this.groupBox3.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.txtRecipientAccountNumber);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.ontxtRecipientPhone);
            this.groupBox3.Controls.Add(this.ctbSearchRecipient);
            this.groupBox3.Controls.Add(this.txtRecipientFirstName);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Cursor = System.Windows.Forms.Cursors.Hand;
            this.groupBox3.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox3.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(4, 59);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(546, 154);
            this.groupBox3.TabIndex = 12;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Find Client:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label6.Location = new System.Drawing.Point(71, 131);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(395, 13);
            this.label6.TabIndex = 10;
            this.label6.Text = "Note*: use FirstName - Phone or FirstName - Account Number to Find Client";
            // 
            // txtRecipientAccountNumber
            // 
            this.txtRecipientAccountNumber.Location = new System.Drawing.Point(373, 52);
            this.txtRecipientAccountNumber.Name = "txtRecipientAccountNumber";
            this.txtRecipientAccountNumber.Size = new System.Drawing.Size(140, 25);
            this.txtRecipientAccountNumber.TabIndex = 8;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(373, 32);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(116, 17);
            this.label7.TabIndex = 7;
            this.label7.Text = "Account Number:";
            // 
            // ctbSearchRecipient
            // 
            this.ctbSearchRecipient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(101)))), ((int)(((byte)(114)))));
            this.ctbSearchRecipient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ctbSearchRecipient.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctbSearchRecipient.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.ctbSearchRecipient.Image = global::Banking_MS.Properties.Resources.search;
            this.ctbSearchRecipient.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ctbSearchRecipient.Location = new System.Drawing.Point(199, 83);
            this.ctbSearchRecipient.Name = "ctbSearchRecipient";
            this.ctbSearchRecipient.Size = new System.Drawing.Size(139, 29);
            this.ctbSearchRecipient.TabIndex = 4;
            this.ctbSearchRecipient.Text = "Search Client";
            this.ctbSearchRecipient.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.ctbSearchRecipient.UseVisualStyleBackColor = false;
            this.ctbSearchRecipient.Click += new System.EventHandler(this.ctbSearchRecipient_Click);
            // 
            // txtRecipientFirstName
            // 
            this.txtRecipientFirstName.Location = new System.Drawing.Point(23, 52);
            this.txtRecipientFirstName.Name = "txtRecipientFirstName";
            this.txtRecipientFirstName.Size = new System.Drawing.Size(140, 25);
            this.txtRecipientFirstName.TabIndex = 2;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(198, 32);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(50, 17);
            this.label9.TabIndex = 1;
            this.label9.Text = "Phone:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(23, 32);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(73, 17);
            this.label10.TabIndex = 0;
            this.label10.Text = "FirstName:";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.panel4.Controls.Add(this.lblRecipient);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(4, 4);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(546, 55);
            this.panel4.TabIndex = 11;
            // 
            // lblRecipient
            // 
            this.lblRecipient.AutoSize = true;
            this.lblRecipient.Font = new System.Drawing.Font("Segoe UI", 24F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecipient.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.lblRecipient.Location = new System.Drawing.Point(189, 1);
            this.lblRecipient.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRecipient.Name = "lblRecipient";
            this.lblRecipient.Size = new System.Drawing.Size(158, 45);
            this.lblRecipient.TabIndex = 6;
            this.lblRecipient.Text = "Recipient";
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.label5);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel5.Location = new System.Drawing.Point(5, 5);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(1106, 86);
            this.panel5.TabIndex = 16;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 26.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label5.Location = new System.Drawing.Point(482, 19);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(153, 47);
            this.label5.TabIndex = 7;
            this.label5.Text = "Transfer";
            // 
            // btnSend
            // 
            this.btnSend.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(150)))), ((int)(((byte)(111)))));
            this.btnSend.Enabled = false;
            this.btnSend.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSend.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSend.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.btnSend.Image = global::Banking_MS.Properties.Resources.btnClose;
            this.btnSend.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSend.Location = new System.Drawing.Point(875, 490);
            this.btnSend.Name = "btnSend";
            this.btnSend.Size = new System.Drawing.Size(148, 34);
            this.btnSend.TabIndex = 17;
            this.btnSend.Text = "Send Amount";
            this.btnSend.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSend.UseVisualStyleBackColor = false;
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // pnlTransferResult
            // 
            this.pnlTransferResult.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(74)))), ((int)(((byte)(101)))), ((int)(((byte)(114)))));
            this.pnlTransferResult.Location = new System.Drawing.Point(556, 460);
            this.pnlTransferResult.Name = "pnlTransferResult";
            this.pnlTransferResult.Size = new System.Drawing.Size(554, 26);
            this.pnlTransferResult.TabIndex = 18;
            // 
            // ctrlClientCardRecipient
            // 
            this.ctrlClientCardRecipient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(66)))));
            this.ctrlClientCardRecipient.Dock = System.Windows.Forms.DockStyle.Top;
            this.ctrlClientCardRecipient.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctrlClientCardRecipient.Location = new System.Drawing.Point(4, 213);
            this.ctrlClientCardRecipient.Name = "ctrlClientCardRecipient";
            this.ctrlClientCardRecipient.Padding = new System.Windows.Forms.Padding(4);
            this.ctrlClientCardRecipient.Size = new System.Drawing.Size(546, 145);
            this.ctrlClientCardRecipient.TabIndex = 13;
            // 
            // ontxtRecipientPhone
            // 
            this.ontxtRecipientPhone.Location = new System.Drawing.Point(198, 52);
            this.ontxtRecipientPhone.Name = "ontxtRecipientPhone";
            this.ontxtRecipientPhone.Size = new System.Drawing.Size(140, 25);
            this.ontxtRecipientPhone.TabIndex = 5;
            // 
            // ontxtAmount
            // 
            this.ontxtAmount.Location = new System.Drawing.Point(269, 23);
            this.ontxtAmount.Multiline = true;
            this.ontxtAmount.Name = "ontxtAmount";
            this.ontxtAmount.Size = new System.Drawing.Size(206, 28);
            this.ontxtAmount.TabIndex = 5;
            this.ontxtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.ontxtAmount.TextChanged += new System.EventHandler(this.ontxtAmount_TextChanged);
            // 
            // ontxtAmountPrecision
            // 
            this.ontxtAmountPrecision.Location = new System.Drawing.Point(484, 23);
            this.ontxtAmountPrecision.Multiline = true;
            this.ontxtAmountPrecision.Name = "ontxtAmountPrecision";
            this.ontxtAmountPrecision.Size = new System.Drawing.Size(46, 28);
            this.ontxtAmountPrecision.TabIndex = 6;
            this.ontxtAmountPrecision.Text = "00";
            this.ontxtAmountPrecision.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // ctrlClientCardSender
            // 
            this.ctrlClientCardSender.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(48)))), ((int)(((byte)(66)))));
            this.ctrlClientCardSender.Dock = System.Windows.Forms.DockStyle.Top;
            this.ctrlClientCardSender.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctrlClientCardSender.Location = new System.Drawing.Point(4, 213);
            this.ctrlClientCardSender.Name = "ctrlClientCardSender";
            this.ctrlClientCardSender.Padding = new System.Windows.Forms.Padding(4);
            this.ctrlClientCardSender.Size = new System.Drawing.Size(539, 145);
            this.ctrlClientCardSender.TabIndex = 13;
            // 
            // ontxtSenderPhone
            // 
            this.ontxtSenderPhone.Location = new System.Drawing.Point(210, 52);
            this.ontxtSenderPhone.Name = "ontxtSenderPhone";
            this.ontxtSenderPhone.Size = new System.Drawing.Size(140, 25);
            this.ontxtSenderPhone.TabIndex = 5;
            // 
            // frmTransfer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(1116, 529);
            this.Controls.Add(this.pnlTransferResult);
            this.Controls.Add(this.btnSend);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.pnlRecipient);
            this.Controls.Add(this.pnpSender);
            this.Controls.Add(this.btnClose);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Location = new System.Drawing.Point(240, 120);
            this.Name = "frmTransfer";
            this.Padding = new System.Windows.Forms.Padding(5);
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "frmTransfer";
            this.pnpSender.ResumeLayout(false);
            this.gbDeposit_Withdraw_AmountTitle.ResumeLayout(false);
            this.gbDeposit_Withdraw_AmountTitle.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.pnlRecipient.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnpSender;
        private System.Windows.Forms.GroupBox gbDeposit_Withdraw_AmountTitle;
        private Global.OnlyNumbersTextBox ontxtAmount;
        private System.Windows.Forms.Label label8;
        private Global.ctrlClientCard ctrlClientCardSender;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSenderAccountNumber;
        private System.Windows.Forms.Label label4;
        private Global.OnlyNumbersTextBox ontxtSenderPhone;
        private System.Windows.Forms.Button btnSearchSender;
        private System.Windows.Forms.TextBox txtSenderFirstName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblSender;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel pnlRecipient;
        private Global.ctrlClientCard ctrlClientCardRecipient;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtRecipientAccountNumber;
        private System.Windows.Forms.Label label7;
        private Global.OnlyNumbersTextBox ontxtRecipientPhone;
        private System.Windows.Forms.Button ctbSearchRecipient;
        private System.Windows.Forms.TextBox txtRecipientFirstName;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lblRecipient;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private Global.OnlyNumbersTextBox ontxtAmountPrecision;
        private System.Windows.Forms.Label lblPoint;
        private System.Windows.Forms.Panel pnlTransferResult;
    }
}