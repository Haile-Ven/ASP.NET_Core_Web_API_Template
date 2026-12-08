using System.Text;

namespace ASP.NET_Core_Web_API.Services
{
    public class EmailHelper
    {
        private readonly IEmailService _emailService;
        private readonly string _importDocsPath;

        public EmailHelper(IEmailService emailService, ILogger<EmailHelper> logger)
        {
            _emailService = emailService;
            _importDocsPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ImportDocs");

            if (!Directory.Exists(_importDocsPath))
            {
                Directory.CreateDirectory(_importDocsPath);
            }
        }

        /// <summary>
        /// Attempts to send an email but continues execution even if it fails.
        /// If email sending fails, saves the email content to a text file in the ImportDocs folder.
        /// </summary>
        /// <param name="toEmail">Recipient's email address</param>
        /// <param name="subject">Email subject</param>
        /// <param name="body">Email body</param>
        /// <returns>A tuple containing success status, error message (if any), email body, and saved file name (if applicable)</returns>
        public async Task<(bool Success, string ErrorMessage, string EmailBody, string SavedFileName)> SendEmailSafely(string toEmail, string subject, string body)
        {
            try
            {
                await _emailService.SendEmailAsync(toEmail, subject, body);
                return (true, null, body, null);
            }
            catch (Exception ex)
            {
                string errorMessage = $"Failed to send email to {toEmail}: {ex.Message}";
                string savedFilePath = await SaveEmailToFile(toEmail, subject, body);
                string fileName = Path.GetFileName(savedFilePath);

                return (false, errorMessage, body, fileName);
            }
        }

        /// <summary>
        /// Saves email content to a html file in the ImportDocs folder
        /// </summary>
        /// <param name="toEmail">Recipient's email address</param>
        /// <param name="subject">Email subject</param>
        /// <param name="body">Email body</param>
        /// <returns>The path to the saved file</returns>
        private async Task<string> SaveEmailToFile(string toEmail, string subject, string body)
        {
            try
            {
                string sanitizedEmail = toEmail.Replace("@", "_at_").Replace(".", "_");
                string timestamp = DateTime.UtcNow.ToString("yyyyMMdd_HHmmss");
                string fileName = $"FailedEmail_{sanitizedEmail}_{timestamp}.html";
                string filePath = Path.Combine(_importDocsPath, fileName);

                StringBuilder emailContent = new StringBuilder();
                emailContent.AppendLine($"To: {toEmail}");
                emailContent.AppendLine($"Subject: {subject}");
                emailContent.AppendLine($"Date: {DateTime.UtcNow}");
                emailContent.AppendLine("------------------------------------");
                emailContent.AppendLine(body);

                await File.WriteAllTextAsync(filePath, emailContent.ToString());
                return filePath;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        /// <summary>
        /// Enhances an API response with email information when sending fails
        /// </summary>
        /// <typeparam name="T">Type of the response data</typeparam>
        /// <param name="data">The response data</param>
        /// <param name="emailResult">Result from the SendEmailSafely method</param>
        /// <returns>An object containing the data and email information if sending failed</returns>
        public object EnhanceResponseWithEmailInfo<T>(T data, (bool Success, string ErrorMessage, string EmailBody, string SavedFileName) emailResult)
        {
            if (emailResult.Success)
            {
                return data;
            }

            return new
            {
                Data = data,
                EmailInfo = new
                {
                    Warning = "Operation was successful but we couldn't send the email. The email content has been saved to a file.",
                    Error = emailResult.ErrorMessage,
                    emailResult.SavedFileName
                }
            };
        }

        /// <summary>
        /// Creates an ActionResult with email information
        /// </summary>
        /// <typeparam name="T">Type of the response data</typeparam>
        /// <param name="actionResult">Function to create the action result</param>
        /// <param name="data">The response data</param>
        /// <param name="emailResult">Result from the SendEmailSafely method</param>
        /// <returns>The action result</returns>
        public T CreateActionResultWithEmailInfo<T>(Func<object, T> actionResult, object data, (bool Success, string ErrorMessage, string EmailBody, string SavedFileName) emailResult)
        {
            var enhancedResponse = EnhanceResponseWithEmailInfo(data, emailResult);
            return actionResult(enhancedResponse);
        }
    }
}
