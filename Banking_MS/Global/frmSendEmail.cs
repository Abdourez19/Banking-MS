// Ignore Spelling: frm

using System;
using System.Drawing;
using System.Windows.Forms;

public partial class frmSendEmail : Form
{
    // Properties to accept data from outside
    public string ReceiverEmail { get; set; }
    public string SenderEmail { get; set; }
    private string _selectedFilePath = null;

    // UI Controls
    private Label lblFromHeader;
    private Label lblFromValue;
    private Label lblToHeader;
    private Label lblToValue;
    private Label lblSubject;
    private TextBox txtSubject;
    private TextBox txtBody;
    private Button btnSend;
    private Button btnClose;
    private LinkLabel lnkAttach; // Best Practice: Easy way to add files
    private Label lblAttachmentStatus;
    private StatusStrip statusStrip1;
    private ToolStripStatusLabel lblStatusMessage;
    private Panel pnlHeader; // Visual separation

    public frmSendEmail(string senderEmail, string receiverEmail)
    {
        this.SenderEmail = senderEmail;
        this.ReceiverEmail = receiverEmail;

        InitializeCustomComponents();
    }

    private void InitializeCustomComponents()
    {
        // --- 1. Form Settings ---
        this.Text = "Compose Email";
        this.Size = new Size(600, 550);
        this.StartPosition = FormStartPosition.CenterParent;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.BackColor = Color.White; // Light Theme Core
        this.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular); // Modern Font

        // --- 2. Header Panel (From/To) ---
        pnlHeader = new Panel();
        pnlHeader.Dock = DockStyle.Top;
        pnlHeader.Height = 100;
        pnlHeader.BackColor = Color.FromArgb(245, 247, 250); // Very light gray for contrast
        pnlHeader.Padding = new Padding(20);

        // From Label
        lblFromHeader = new Label { Text = "From:", Location = new Point(20, 20), AutoSize = true, ForeColor = Color.Gray };
        lblFromValue = new Label { Text = SenderEmail, Location = new Point(80, 20), AutoSize = true, Font = new Font("Segoe UI", 10, FontStyle.Bold) };

        // To Label
        lblToHeader = new Label { Text = "To:", Location = new Point(20, 50), AutoSize = true, ForeColor = Color.Gray };
        lblToValue = new Label { Text = ReceiverEmail, Location = new Point(80, 50), AutoSize = true, ForeColor = Color.FromArgb(0, 120, 215) }; // Standard Link Blue

        pnlHeader.Controls.AddRange(new Control[] { lblFromHeader, lblFromValue, lblToHeader, lblToValue });

        // --- 3. Subject Section ---
        lblSubject = new Label { Text = "Subject", Location = new Point(20, 120), AutoSize = true, ForeColor = Color.DimGray };
        txtSubject = new TextBox();
        txtSubject.Location = new Point(20, 145);
        txtSubject.Size = new Size(540, 30); // Full Width
        txtSubject.BorderStyle = BorderStyle.FixedSingle;
        txtSubject.BackColor = Color.WhiteSmoke;

        // --- 4. Body Section ---
        txtBody = new TextBox();
        txtBody.Location = new Point(20, 190);
        txtBody.Size = new Size(540, 250);
        txtBody.Multiline = true;
        txtBody.ScrollBars = ScrollBars.Vertical;
        txtBody.BorderStyle = BorderStyle.FixedSingle;
        txtBody.BackColor = Color.White;

        // --- 5. Attachment Feature (Best Practice) ---
        lnkAttach = new LinkLabel();
        lnkAttach.Text = "📎 Attach File";
        lnkAttach.Location = new Point(20, 455);
        lnkAttach.AutoSize = true;
        lnkAttach.LinkColor = Color.FromArgb(0, 120, 215);
        lnkAttach.LinkClicked += LnkAttach_LinkClicked;

        lblAttachmentStatus = new Label { Text = "No file attached", Location = new Point(110, 455), AutoSize = true, ForeColor = Color.Gray, Font = new Font("Segoe UI", 9, FontStyle.Italic) };

        // --- 6. Buttons ---
        btnSend = new Button();
        btnSend.Text = "Send Email";
        btnSend.Location = new Point(340, 450);
        btnSend.Size = new Size(100, 35);
        btnSend.FlatStyle = FlatStyle.Flat;
        btnSend.BackColor = Color.FromArgb(0, 120, 215); // Microsoft Blue
        btnSend.ForeColor = Color.White;
        btnSend.FlatAppearance.BorderSize = 0;
        btnSend.Cursor = Cursors.Hand;
        btnSend.Click += BtnSend_Click;

        btnClose = new Button();
        btnClose.Text = "Cancel";
        btnClose.Location = new Point(460, 450);
        btnClose.Size = new Size(100, 35);
        btnClose.FlatStyle = FlatStyle.Flat;
        btnClose.BackColor = Color.White;
        btnClose.ForeColor = Color.DimGray;
        btnClose.FlatAppearance.BorderColor = Color.Silver;
        btnClose.Cursor = Cursors.Hand;
        btnClose.Click += (s, e) => this.Close();

        // --- 7. Status Bar (Best Practice) ---
        statusStrip1 = new StatusStrip();
        lblStatusMessage = new ToolStripStatusLabel { Text = "Ready" };
        statusStrip1.Items.Add(lblStatusMessage);

        // --- Add Controls to Form ---
        this.Controls.Add(pnlHeader);
        this.Controls.Add(lblSubject);
        this.Controls.Add(txtSubject);
        this.Controls.Add(txtBody);
        this.Controls.Add(lnkAttach);
        this.Controls.Add(lblAttachmentStatus);
        this.Controls.Add(btnSend);
        this.Controls.Add(btnClose);
        this.Controls.Add(statusStrip1);
    }


    private void LnkAttach_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {

        using (OpenFileDialog ofd = new OpenFileDialog())
        {
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                _selectedFilePath = ofd.FileName; // Save the full path
                lblAttachmentStatus.Text = System.IO.Path.GetFileName(ofd.FileName); // Show just the name
                lblStatusMessage.Text = "File Attached.";
            }
        }
    }
    private async void BtnSend_Click(object sender, EventArgs e)
    {
        // 1. Validation
        if (string.IsNullOrWhiteSpace(txtSubject.Text))
        {
            MessageBox.Show("Please add a subject.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrWhiteSpace(txtBody.Text))
        {
            MessageBox.Show("Please add a message body.", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // 2. Disable UI (Prevent double-clicking)
        btnSend.Enabled = false;
        btnSend.Text = "Sending...";
        lblStatusMessage.Text = "Connecting to server...";
        Cursor = Cursors.WaitCursor;

        try
        {
            // 3. Get Attachment Path (if any)
            // We need to store the path from the LinkLabel click event into a class variable
            // (See 'Note on Attachment' below)
            string fileToSend = _selectedFilePath;

            // 4. Send Email
            await clsEmailService.SendEmailAsync(ReceiverEmail, txtSubject.Text.Trim(), txtBody.Text.Trim(), fileToSend);

            // 5. Success
            lblStatusMessage.Text = "Email Sent Successfully.";
            MessageBox.Show($"Email successfully sent to {ReceiverEmail}!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
        catch (Exception ex)
        {
            // 6. Error Handling
            lblStatusMessage.Text = "Sending Failed.";
            MessageBox.Show($"Error: {ex.Message}", "Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            // 7. Re-enable UI (in case of error)
            btnSend.Enabled = true;
            btnSend.Text = "Send Email";
            Cursor = Cursors.Default;
        }
    }
    private void InitializeComponent()
    {
            this.SuspendLayout();
            // 
            // frmSendEmail
            // 
            this.ClientSize = new System.Drawing.Size(279, 246);
            this.Name = "frmSendEmail";
            this.ResumeLayout(false);

    }
}