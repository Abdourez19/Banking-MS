namespace Banking_MS
{
    partial class frmMain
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel7 = new System.Windows.Forms.Panel();
            this.btnTransactionsHistory = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.pnlTransactions = new System.Windows.Forms.Panel();
            this.btnTransfer = new System.Windows.Forms.Button();
            this.btnWithdraw = new System.Windows.Forms.Button();
            this.btnDeposit = new System.Windows.Forms.Button();
            this.btnTransactions = new System.Windows.Forms.Button();
            this.pnlUsers = new System.Windows.Forms.Panel();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.btnUsersList = new System.Windows.Forms.Button();
            this.btnUsers = new System.Windows.Forms.Button();
            this.pnlClients = new System.Windows.Forms.Panel();
            this.btnAddClient = new System.Windows.Forms.Button();
            this.btnClientsList = new System.Windows.Forms.Button();
            this.btnClients = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.panel4 = new System.Windows.Forms.Panel();
            this.panel6 = new System.Windows.Forms.Panel();
            this.panel8 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblUsername = new System.Windows.Forms.Label();
            this.panel5 = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.lblWindowTitle = new System.Windows.Forms.Label();
            this.tmExtandButton = new System.Windows.Forms.Timer(this.components);
            this.panel9 = new System.Windows.Forms.Panel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            this.panel7.SuspendLayout();
            this.pnlTransactions.SuspendLayout();
            this.pnlUsers.SuspendLayout();
            this.pnlClients.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.panel4.SuspendLayout();
            this.panel6.SuspendLayout();
            this.panel8.SuspendLayout();
            this.panel5.SuspendLayout();
            this.panel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.panel7);
            this.panel1.Controls.Add(this.btnLogout);
            this.panel1.Controls.Add(this.pnlTransactions);
            this.panel1.Controls.Add(this.pnlUsers);
            this.panel1.Controls.Add(this.pnlClients);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Margin = new System.Windows.Forms.Padding(5);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(3, 3, 6, 3);
            this.panel1.Size = new System.Drawing.Size(239, 641);
            this.panel1.TabIndex = 0;
            // 
            // panel7
            // 
            this.panel7.Controls.Add(this.btnTransactionsHistory);
            this.panel7.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel7.Location = new System.Drawing.Point(3, 389);
            this.panel7.MaximumSize = new System.Drawing.Size(230, 47);
            this.panel7.MinimumSize = new System.Drawing.Size(230, 47);
            this.panel7.Name = "panel7";
            this.panel7.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.panel7.Size = new System.Drawing.Size(230, 47);
            this.panel7.TabIndex = 2;
            // 
            // btnTransactionsHistory
            // 
            this.btnTransactionsHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnTransactionsHistory.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnTransactionsHistory.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnTransactionsHistory.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTransactionsHistory.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold);
            this.btnTransactionsHistory.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(150)))), ((int)(((byte)(111)))));
            this.btnTransactionsHistory.Location = new System.Drawing.Point(0, 0);
            this.btnTransactionsHistory.MaximumSize = new System.Drawing.Size(222, 47);
            this.btnTransactionsHistory.MinimumSize = new System.Drawing.Size(222, 47);
            this.btnTransactionsHistory.Name = "btnTransactionsHistory";
            this.btnTransactionsHistory.Size = new System.Drawing.Size(222, 47);
            this.btnTransactionsHistory.TabIndex = 0;
            this.btnTransactionsHistory.Tag = "16";
            this.btnTransactionsHistory.Text = "Transactions History";
            this.btnTransactionsHistory.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTransactionsHistory.UseVisualStyleBackColor = false;
            this.btnTransactionsHistory.Click += new System.EventHandler(this.btnTransactionsHistory_Click_1);
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnLogout.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnLogout.Image = global::Banking_MS.Properties.Resources.Logout;
            this.btnLogout.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.Location = new System.Drawing.Point(3, 600);
            this.btnLogout.MaximumSize = new System.Drawing.Size(222, 38);
            this.btnLogout.MinimumSize = new System.Drawing.Size(222, 38);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Padding = new System.Windows.Forms.Padding(3);
            this.btnLogout.Size = new System.Drawing.Size(222, 38);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Tag = "";
            this.btnLogout.Text = "          Logout";
            this.btnLogout.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // pnlTransactions
            // 
            this.pnlTransactions.BackColor = System.Drawing.Color.White;
            this.pnlTransactions.Controls.Add(this.btnTransfer);
            this.pnlTransactions.Controls.Add(this.btnWithdraw);
            this.pnlTransactions.Controls.Add(this.btnDeposit);
            this.pnlTransactions.Controls.Add(this.btnTransactions);
            this.pnlTransactions.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTransactions.Location = new System.Drawing.Point(3, 342);
            this.pnlTransactions.MaximumSize = new System.Drawing.Size(230, 149);
            this.pnlTransactions.MinimumSize = new System.Drawing.Size(222, 47);
            this.pnlTransactions.Name = "pnlTransactions";
            this.pnlTransactions.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlTransactions.Size = new System.Drawing.Size(230, 47);
            this.pnlTransactions.TabIndex = 3;
            // 
            // btnTransfer
            // 
            this.btnTransfer.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnTransfer.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnTransfer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTransfer.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold);
            this.btnTransfer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(150)))), ((int)(((byte)(111)))));
            this.btnTransfer.Location = new System.Drawing.Point(0, 107);
            this.btnTransfer.MaximumSize = new System.Drawing.Size(219, 30);
            this.btnTransfer.MinimumSize = new System.Drawing.Size(219, 30);
            this.btnTransfer.Name = "btnTransfer";
            this.btnTransfer.Size = new System.Drawing.Size(219, 30);
            this.btnTransfer.TabIndex = 4;
            this.btnTransfer.Tag = "128";
            this.btnTransfer.Text = "          Transfer";
            this.btnTransfer.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTransfer.UseVisualStyleBackColor = true;
            this.btnTransfer.Click += new System.EventHandler(this.btnTransfer_Click);
            // 
            // btnWithdraw
            // 
            this.btnWithdraw.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnWithdraw.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnWithdraw.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnWithdraw.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold);
            this.btnWithdraw.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(150)))), ((int)(((byte)(111)))));
            this.btnWithdraw.Location = new System.Drawing.Point(0, 77);
            this.btnWithdraw.MaximumSize = new System.Drawing.Size(219, 30);
            this.btnWithdraw.MinimumSize = new System.Drawing.Size(219, 30);
            this.btnWithdraw.Name = "btnWithdraw";
            this.btnWithdraw.Size = new System.Drawing.Size(219, 30);
            this.btnWithdraw.TabIndex = 3;
            this.btnWithdraw.Tag = "64";
            this.btnWithdraw.Text = "          Withdraw";
            this.btnWithdraw.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnWithdraw.UseVisualStyleBackColor = true;
            this.btnWithdraw.Click += new System.EventHandler(this.btnWithdraw_Click);
            // 
            // btnDeposit
            // 
            this.btnDeposit.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnDeposit.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnDeposit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeposit.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold);
            this.btnDeposit.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(150)))), ((int)(((byte)(111)))));
            this.btnDeposit.Location = new System.Drawing.Point(0, 47);
            this.btnDeposit.MaximumSize = new System.Drawing.Size(219, 30);
            this.btnDeposit.MinimumSize = new System.Drawing.Size(219, 30);
            this.btnDeposit.Name = "btnDeposit";
            this.btnDeposit.Size = new System.Drawing.Size(219, 30);
            this.btnDeposit.TabIndex = 2;
            this.btnDeposit.Tag = "32";
            this.btnDeposit.Text = "          Deposit";
            this.btnDeposit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDeposit.UseVisualStyleBackColor = true;
            this.btnDeposit.Click += new System.EventHandler(this.btnDeposit_Click);
            // 
            // btnTransactions
            // 
            this.btnTransactions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnTransactions.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnTransactions.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnTransactions.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTransactions.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold);
            this.btnTransactions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(150)))), ((int)(((byte)(111)))));
            this.btnTransactions.Location = new System.Drawing.Point(0, 0);
            this.btnTransactions.MaximumSize = new System.Drawing.Size(222, 47);
            this.btnTransactions.MinimumSize = new System.Drawing.Size(222, 47);
            this.btnTransactions.Name = "btnTransactions";
            this.btnTransactions.Size = new System.Drawing.Size(222, 47);
            this.btnTransactions.TabIndex = 1;
            this.btnTransactions.Tag = "8";
            this.btnTransactions.Text = "Transactions";
            this.btnTransactions.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnTransactions.UseVisualStyleBackColor = false;
            this.btnTransactions.Click += new System.EventHandler(this.btnTransactions_Click);
            // 
            // pnlUsers
            // 
            this.pnlUsers.BackColor = System.Drawing.Color.White;
            this.pnlUsers.Controls.Add(this.btnAddUser);
            this.pnlUsers.Controls.Add(this.btnUsersList);
            this.pnlUsers.Controls.Add(this.btnUsers);
            this.pnlUsers.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlUsers.Location = new System.Drawing.Point(3, 295);
            this.pnlUsers.MaximumSize = new System.Drawing.Size(230, 109);
            this.pnlUsers.MinimumSize = new System.Drawing.Size(230, 47);
            this.pnlUsers.Name = "pnlUsers";
            this.pnlUsers.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlUsers.Size = new System.Drawing.Size(230, 47);
            this.pnlUsers.TabIndex = 2;
            // 
            // btnAddUser
            // 
            this.btnAddUser.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAddUser.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnAddUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddUser.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(150)))), ((int)(((byte)(111)))));
            this.btnAddUser.Location = new System.Drawing.Point(0, 77);
            this.btnAddUser.MaximumSize = new System.Drawing.Size(219, 30);
            this.btnAddUser.MinimumSize = new System.Drawing.Size(219, 30);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(219, 30);
            this.btnAddUser.TabIndex = 3;
            this.btnAddUser.Tag = "";
            this.btnAddUser.Text = "          Add User";
            this.btnAddUser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddUser.UseVisualStyleBackColor = true;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // btnUsersList
            // 
            this.btnUsersList.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnUsersList.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnUsersList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsersList.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold);
            this.btnUsersList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(150)))), ((int)(((byte)(111)))));
            this.btnUsersList.Location = new System.Drawing.Point(0, 47);
            this.btnUsersList.MaximumSize = new System.Drawing.Size(219, 30);
            this.btnUsersList.MinimumSize = new System.Drawing.Size(219, 30);
            this.btnUsersList.Name = "btnUsersList";
            this.btnUsersList.Size = new System.Drawing.Size(219, 30);
            this.btnUsersList.TabIndex = 2;
            this.btnUsersList.Tag = "";
            this.btnUsersList.Text = "          Users List";
            this.btnUsersList.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUsersList.UseVisualStyleBackColor = true;
            this.btnUsersList.Click += new System.EventHandler(this.btnUsersList_Click);
            // 
            // btnUsers
            // 
            this.btnUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnUsers.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnUsers.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnUsers.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold);
            this.btnUsers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(150)))), ((int)(((byte)(111)))));
            this.btnUsers.Location = new System.Drawing.Point(0, 0);
            this.btnUsers.MaximumSize = new System.Drawing.Size(222, 47);
            this.btnUsers.MinimumSize = new System.Drawing.Size(222, 47);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(222, 47);
            this.btnUsers.TabIndex = 1;
            this.btnUsers.Tag = "4";
            this.btnUsers.Text = "Users";
            this.btnUsers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnUsers.UseVisualStyleBackColor = false;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // pnlClients
            // 
            this.pnlClients.BackColor = System.Drawing.Color.White;
            this.pnlClients.Controls.Add(this.btnAddClient);
            this.pnlClients.Controls.Add(this.btnClientsList);
            this.pnlClients.Controls.Add(this.btnClients);
            this.pnlClients.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlClients.Location = new System.Drawing.Point(3, 248);
            this.pnlClients.MaximumSize = new System.Drawing.Size(230, 109);
            this.pnlClients.MinimumSize = new System.Drawing.Size(230, 47);
            this.pnlClients.Name = "pnlClients";
            this.pnlClients.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.pnlClients.Size = new System.Drawing.Size(230, 47);
            this.pnlClients.TabIndex = 1;
            // 
            // btnAddClient
            // 
            this.btnAddClient.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnAddClient.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnAddClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddClient.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold);
            this.btnAddClient.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(150)))), ((int)(((byte)(111)))));
            this.btnAddClient.Location = new System.Drawing.Point(0, 77);
            this.btnAddClient.MaximumSize = new System.Drawing.Size(219, 30);
            this.btnAddClient.MinimumSize = new System.Drawing.Size(219, 30);
            this.btnAddClient.Name = "btnAddClient";
            this.btnAddClient.Size = new System.Drawing.Size(219, 30);
            this.btnAddClient.TabIndex = 3;
            this.btnAddClient.Tag = "";
            this.btnAddClient.Text = "          Add Client";
            this.btnAddClient.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddClient.UseVisualStyleBackColor = true;
            this.btnAddClient.Click += new System.EventHandler(this.btnAddClient_Click);
            // 
            // btnClientsList
            // 
            this.btnClientsList.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnClientsList.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClientsList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClientsList.Font = new System.Drawing.Font("Segoe UI Black", 10F, System.Drawing.FontStyle.Bold);
            this.btnClientsList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(150)))), ((int)(((byte)(111)))));
            this.btnClientsList.Location = new System.Drawing.Point(0, 47);
            this.btnClientsList.MaximumSize = new System.Drawing.Size(219, 30);
            this.btnClientsList.MinimumSize = new System.Drawing.Size(219, 30);
            this.btnClientsList.Name = "btnClientsList";
            this.btnClientsList.Size = new System.Drawing.Size(219, 30);
            this.btnClientsList.TabIndex = 2;
            this.btnClientsList.Tag = "";
            this.btnClientsList.Text = "          Clients List";
            this.btnClientsList.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClientsList.UseVisualStyleBackColor = true;
            this.btnClientsList.Click += new System.EventHandler(this.btnClientsList_Click);
            // 
            // btnClients
            // 
            this.btnClients.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnClients.Dock = System.Windows.Forms.DockStyle.Top;
            this.btnClients.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnClients.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClients.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold);
            this.btnClients.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(150)))), ((int)(((byte)(111)))));
            this.btnClients.Location = new System.Drawing.Point(0, 0);
            this.btnClients.MaximumSize = new System.Drawing.Size(222, 47);
            this.btnClients.MinimumSize = new System.Drawing.Size(222, 47);
            this.btnClients.Name = "btnClients";
            this.btnClients.Size = new System.Drawing.Size(222, 47);
            this.btnClients.TabIndex = 1;
            this.btnClients.Tag = "2";
            this.btnClients.Text = "Clients";
            this.btnClients.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClients.UseVisualStyleBackColor = false;
            this.btnClients.Click += new System.EventHandler(this.btnClients_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.btnDashboard);
            this.panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel3.Location = new System.Drawing.Point(3, 168);
            this.panel3.MaximumSize = new System.Drawing.Size(230, 80);
            this.panel3.MinimumSize = new System.Drawing.Size(230, 80);
            this.panel3.Name = "panel3";
            this.panel3.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
            this.panel3.Size = new System.Drawing.Size(230, 80);
            this.panel3.TabIndex = 1;
            // 
            // btnDashboard
            // 
            this.btnDashboard.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.btnDashboard.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnDashboard.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold);
            this.btnDashboard.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(150)))), ((int)(((byte)(111)))));
            this.btnDashboard.Location = new System.Drawing.Point(0, 33);
            this.btnDashboard.MaximumSize = new System.Drawing.Size(222, 47);
            this.btnDashboard.MinimumSize = new System.Drawing.Size(222, 47);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Size = new System.Drawing.Size(222, 47);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Tag = "1";
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = false;
            this.btnDashboard.Click += new System.EventHandler(this.btnDashboard_Click);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.pictureBox1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(230, 165);
            this.panel2.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Segoe UI Black", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(55)))), ((int)(((byte)(150)))), ((int)(((byte)(111)))));
            this.label1.Location = new System.Drawing.Point(58, 135);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 21);
            this.label1.TabIndex = 1;
            this.label1.Text = "Banking MS";
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.White;
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBox1.Image = global::Banking_MS.Properties.Resources.BankIcon;
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(230, 132);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // panel4
            // 
            this.panel4.Controls.Add(this.panel6);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel4.Location = new System.Drawing.Point(242, 3);
            this.panel4.Name = "panel4";
            this.panel4.Padding = new System.Windows.Forms.Padding(3);
            this.panel4.Size = new System.Drawing.Size(687, 85);
            this.panel4.TabIndex = 1;
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(20)))), ((int)(((byte)(150)))), ((int)(((byte)(111)))));
            this.panel6.Controls.Add(this.panel8);
            this.panel6.Controls.Add(this.panel5);
            this.panel6.Controls.Add(this.lblWindowTitle);
            this.panel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.panel6.Location = new System.Drawing.Point(3, 3);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(681, 79);
            this.panel6.TabIndex = 0;
            // 
            // panel8
            // 
            this.panel8.Controls.Add(this.label2);
            this.panel8.Controls.Add(this.lblUsername);
            this.panel8.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel8.ForeColor = System.Drawing.Color.Transparent;
            this.panel8.Location = new System.Drawing.Point(576, 29);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(105, 50);
            this.panel8.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Transparent;
            this.label2.Location = new System.Drawing.Point(8, 13);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(33, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "User:";
            // 
            // lblUsername
            // 
            this.lblUsername.AutoSize = true;
            this.lblUsername.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUsername.ForeColor = System.Drawing.Color.Transparent;
            this.lblUsername.Location = new System.Drawing.Point(42, 13);
            this.lblUsername.Name = "lblUsername";
            this.lblUsername.Size = new System.Drawing.Size(60, 15);
            this.lblUsername.TabIndex = 0;
            this.lblUsername.Text = "Username";
            // 
            // panel5
            // 
            this.panel5.Controls.Add(this.btnClose);
            this.panel5.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel5.Location = new System.Drawing.Point(0, 0);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(681, 29);
            this.panel5.TabIndex = 2;
            // 
            // btnClose
            // 
            this.btnClose.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnClose.Image = global::Banking_MS.Properties.Resources.btnClose;
            this.btnClose.Location = new System.Drawing.Point(656, 0);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(25, 29);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "button1";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblWindowTitle
            // 
            this.lblWindowTitle.AutoSize = true;
            this.lblWindowTitle.Font = new System.Drawing.Font("Segoe UI Black", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWindowTitle.Location = new System.Drawing.Point(22, 24);
            this.lblWindowTitle.Name = "lblWindowTitle";
            this.lblWindowTitle.Size = new System.Drawing.Size(0, 37);
            this.lblWindowTitle.TabIndex = 0;
            // 
            // tmExtandButton
            // 
            this.tmExtandButton.Interval = 20;
            this.tmExtandButton.Tick += new System.EventHandler(this.tmExtandButton_Tick);
            // 
            // panel9
            // 
            this.panel9.Controls.Add(this.pictureBox2);
            this.panel9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel9.Location = new System.Drawing.Point(242, 88);
            this.panel9.Name = "panel9";
            this.panel9.Size = new System.Drawing.Size(687, 556);
            this.panel9.TabIndex = 2;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox2.Image = global::Banking_MS.Properties.Resources.Home_Picture;
            this.pictureBox2.Location = new System.Drawing.Point(0, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Padding = new System.Windows.Forms.Padding(5);
            this.pictureBox2.Size = new System.Drawing.Size(687, 556);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 0;
            this.pictureBox2.TabStop = false;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(932, 647);
            this.Controls.Add(this.panel9);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.Name = "frmMain";
            this.Padding = new System.Windows.Forms.Padding(3);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Banking Main Menu";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel1.ResumeLayout(false);
            this.panel7.ResumeLayout(false);
            this.pnlTransactions.ResumeLayout(false);
            this.pnlUsers.ResumeLayout(false);
            this.pnlClients.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.panel4.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.panel6.PerformLayout();
            this.panel8.ResumeLayout(false);
            this.panel8.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel9.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Panel pnlClients;
        private System.Windows.Forms.Button btnClients;
        private System.Windows.Forms.Button btnAddClient;
        private System.Windows.Forms.Button btnClientsList;
        private System.Windows.Forms.Panel pnlUsers;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.Button btnUsersList;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.Panel pnlTransactions;
        private System.Windows.Forms.Button btnTransfer;
        private System.Windows.Forms.Button btnWithdraw;
        private System.Windows.Forms.Button btnDeposit;
        private System.Windows.Forms.Button btnTransactions;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Timer tmExtandButton;
        private System.Windows.Forms.Label lblWindowTitle;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Panel panel7;
        private System.Windows.Forms.Button btnTransactionsHistory;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}

