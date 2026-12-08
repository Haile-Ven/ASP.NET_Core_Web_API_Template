using System.Net;
using System.Net.Mail;

namespace ASP.NET_Core_Web_API.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string body);
        Task<(bool Success, string ErrorMessage)> TrySendEmailAsync(string toEmail, string subject, string body);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task<(bool Success, string ErrorMessage)> TrySendEmailAsync(string toEmail, string subject, string body)
        {
            if (string.IsNullOrEmpty(toEmail))
                return (false, "Email address cannot be null or empty");

            try
            {
                var smtpSettings = _configuration.GetSection("SmtpSettings");
                var server = smtpSettings["Server"];
                var port = int.Parse(smtpSettings["Port"]);
                var username = smtpSettings["Username"];
                var password = smtpSettings["Password"];
                var fromEmail = smtpSettings["FromEmail"];

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(toEmail);

                using var smtpClient = new SmtpClient(server, port)
                {
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(username, password)
                };

                await smtpClient.SendMailAsync(mailMessage);
                return (true, null);
            }
            catch (SmtpException smtpEx)
            {
                var errorMessage = $"SMTP Error sending email to {toEmail}: {smtpEx.Message}";
                if (smtpEx.InnerException != null)
                {
                    errorMessage += $"\nInner Exception: {smtpEx.InnerException.Message}";
                }
                return (false, errorMessage);
            }
            catch (FormatException formatEx)
            {
                return (false, $"Invalid email format for {toEmail}: {formatEx.Message}");
            }
            catch (Exception ex)
            {
                var errorMessage = $"Unexpected error sending email to {toEmail}: {ex.Message}";
                if (ex.InnerException != null)
                {
                    errorMessage += $"\nInner Exception: {ex.InnerException.Message}";
                }
                return (false, errorMessage);
            }
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            if (string.IsNullOrEmpty(toEmail))
                throw new ArgumentNullException(nameof(toEmail), "Email address cannot be null or empty");

            try
            {
                var smtpSettings = _configuration.GetSection("SmtpSettings");
                var server = smtpSettings["Server"];
                var port = int.Parse(smtpSettings["Port"]);
                var username = smtpSettings["Username"];
                var password = smtpSettings["Password"];
                var fromEmail = smtpSettings["FromEmail"];

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };
                mailMessage.To.Add(toEmail);

                using var smtpClient = new SmtpClient(server, port)
                {
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(username, password)
                };

                await smtpClient.SendMailAsync(mailMessage);
            }
            catch (SmtpException smtpEx)
            {
                var errorMessage = $"SMTP Error sending email to {toEmail}: {smtpEx.Message}";
                if (smtpEx.InnerException != null)
                {
                    errorMessage += $"\nInner Exception: {smtpEx.InnerException.Message}";
                }
                throw new SmtpException(errorMessage, smtpEx);
            }
            catch (FormatException formatEx)
            {
                throw new FormatException($"Invalid email format for {toEmail}: {formatEx.Message}", formatEx);
            }
            catch (Exception ex)
            {
                var errorMessage = $"Unexpected error sending email to {toEmail}: {ex.Message}";
                if (ex.InnerException != null)
                {
                    errorMessage += $"\nInner Exception: {ex.InnerException.Message}";
                }
                throw new Exception(errorMessage, ex);
            }
        }
    }
}
