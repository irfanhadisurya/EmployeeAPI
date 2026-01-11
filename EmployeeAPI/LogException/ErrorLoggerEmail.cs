namespace EmployeeAPI.LogException
{
    public class ErrorLoggerEmail
    {
        public static void SendExceptionalEmail(string errorMessage)
        {
            try
            {
                string toEmail = "me@email.local";
                string fromEmail = "support@email.local";
                string subject = "Error Log Notification";
                string body = $"An error has occurred:\n\n{errorMessage}";

                string smtpServer = "smtp.email.local";
                int smtpPort = 587; // Common port for TLS
                string smtpUser = "smtp_user";
                string smtpPass = "smtp_password";

                using (var client = new System.Net.Mail.SmtpClient(smtpServer, smtpPort))
                {
                    client.Credentials = new System.Net.NetworkCredential(smtpUser, smtpPass);
                    client.EnableSsl = true;
                    var mailMessage = new System.Net.Mail.MailMessage(fromEmail, toEmail, subject, body);
                    client.Send(mailMessage);
                }
            }
            catch (Exception ex)
            {
                Logger.SaveLog("Error in SendErrorLogEmail: " + ex.Message);
            }

        }
    }
}
