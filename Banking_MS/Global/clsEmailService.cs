using System;
using System.Configuration;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

public static class clsEmailService
{
    // ⚠️ CONFIGURATION: Replace these with your real details
    // For Gmail, you usually need an "App Password," not your real login password.
    private static readonly string _smtpServer = "smtp.gmail.com";
    private static readonly int _port = 587; // 587 for TLS, 465 for SSL, 25 for unencrypted
    private static readonly string _senderEmail = "Abdouurrerwew@gmail.com"; // add your real email 
    private static readonly string _senderPassword = "divndmxznkalablv"; // app password generated from google account 
    private static readonly bool _enableSsl = true;

    /// <summary>
    /// Sends an email asynchronously with an optional attachment.
    /// </summary>
    public static async Task SendEmailAsync(string toEmail, string subject, string body, string attachmentPath = null)
    {
        try
        {
            using (MailMessage mail = new MailMessage())
            {
                mail.From = new MailAddress(_senderEmail);
                mail.To.Add(toEmail);
                mail.Subject = subject;
                mail.Body = body;
                mail.IsBodyHtml = false; // Set to true if you want to send HTML emails

                // Handle Attachment
                if (!string.IsNullOrEmpty(attachmentPath))
                {
                    mail.Attachments.Add(new Attachment(attachmentPath));
                }

                using (SmtpClient smtp = new SmtpClient(_smtpServer, _port))
                {
                    smtp.Credentials = new NetworkCredential(_senderEmail, _senderPassword);
                    smtp.EnableSsl = _enableSsl;

                    // Send asynchronously to avoid freezing the UI
                    await smtp.SendMailAsync(mail);
                }
            }
        }
        catch (Exception ex)
        {
            // Re-throw the exception so the Form can catch it and show the error message
            throw new Exception("Email sending failed: " + ex.Message);
        }
    }
}