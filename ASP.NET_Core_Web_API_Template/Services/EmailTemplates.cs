namespace ASP.NET_Core_Web_API.Services
{
    public static class EmailTemplates
    {
        private static string GetEmailTemplate(string title, string content)
        {
            string logoBase64 = "";
            try
            {
                var possiblePaths = new[]
                {
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Services", "Logo.png"),
                    Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logo.png"),
                    Path.Combine(Directory.GetCurrentDirectory(), "Services", "Logo.png"),
                    Path.Combine(Directory.GetCurrentDirectory(), "Logo.png")
                };

                foreach (var path in possiblePaths)
                {
                    if (File.Exists(path))
                    {
                        logoBase64 = Convert.ToBase64String(File.ReadAllBytes(path));
                        break;
                    }
                }
            }
            catch (Exception)
            {
                logoBase64 = "";
            }

            var logoHtml = !string.IsNullOrEmpty(logoBase64)
                ? $@"<img src='data:image/png;base64,{logoBase64}' alt=' Logo' class='logo'>"
                : "";

            return $@"
            <!DOCTYPE html>
            <html>
            <head>
                <meta charset='UTF-8'>
                <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                <title>{title}</title>
                <style>
                    body {{
                        font-family: Arial, sans-serif;
                        line-height: 1.6;
                        color: #333;
                        max-width: 600px;
                        margin: 0 auto;
                        padding: 20px;
                    }}
                    .header {{
                        text-align: center;
                        margin-bottom: 30px;
                    }}
                    .logo {{
                        max-width: 200px;
                        height: auto;
                        margin-bottom: 20px;
                    }}
                    .title {{
                        color: #2c3e50;
                        font-size: 24px;
                        margin-bottom: 20px;
                    }}
                    .content {{
                        background: #ffffff;
                        padding: 20px;
                        border-radius: 5px;
                        box-shadow: 0 2px 5px rgba(0,0,0,0.1);
                    }}
                    .button {{
                        display: inline-block;
                        padding: 10px 20px;
                        background-color: #3498db;
                        color: #ffffff;
                        text-decoration: none;
                        border-radius: 5px;
                        margin: 10px 0;
                    }}
                    .button:hover {{
                        background-color: #2980b9;
                    }}
                    .important-note {{
                        background-color: #fff3cd;
                        border-left: 4px solid #ffc107;
                        padding: 10px;
                        margin: 10px 0;
                    }}
                    ul {{
                        padding-left: 20px;
                    }}
                    li {{
                        margin-bottom: 5px;
                    }}
                </style>
            </head>
            <body>
                <div class='header'>
                    {logoHtml}
                    <h1 class='title'>{title}</h1>
                </div>
                <div class='content'>
                    {content}
                </div>
            </body>
            </html>";
        }

        public static class Templates
        {
            public static string InitialPasswordChange(string otp) => GetEmailTemplate(
                "Initial Password Change Required",
                $@"<p>Your account requires an initial password change. Please use the following OTP code to complete the process:</p>
                   <div class='code'>{otp}</div>
                   <p>This code will expire in 30 minutes.</p>"
            );

            public static string AccountCreated(string username, string password) => GetEmailTemplate(
                "Welcome to [Company Name]!",
                $@"<p>Your account has been created successfully.</p>
                   <h3>Your Login Credentials:</h3>
                   <p><strong>Username:</strong> {username}</p>
                   <p><strong>Password:</strong> {password}</p>
                   <p>For security reasons, please change your password after your first login.</p>
                   <br>
                   <p>Best regards,</p>
                   <p>AIS Team</p>"
            );

            public static string EmailVerification(string otp, bool isNewVerification) => GetEmailTemplate(
                isNewVerification ? "Email Verification Required" : "New OTP Code - Email Verification",
                $@"<p>Please use the following OTP code to verify your email address:</p>
                   <div class='code'>{otp}</div>
                   <p>This code will expire in 15 minutes.</p>"
            );

            public static string PasswordReset(string resetLink) => GetEmailTemplate(
                "Password Reset Request",
                $@"<p>A password reset has been requested for your account.</p>
                   <p>Click the button below to reset your password:</p>
                   <p><a href='{resetLink}' class='button'>Reset Password</a></p>
                   <p>This link will expire in 24 hours.</p>
                   <p>If you did not request this password reset, please ignore this email.</p>
                   <p>If the button above doesn't work, copy and paste this link into your browser:</p>
                   <p style='word-break: break-all;'>{resetLink}</p>"
            );

            public static string PasswordChanged() => GetEmailTemplate(
                "Password Changed Successfully",
                @"<p>Your password has been changed successfully.</p>
                  <p>If you did not make this change, please contact support immediately.</p>"
            );

            public static string QrLoginOtp(string otp) => GetEmailTemplate(
                "QR Login OTP",
                $@"<p>Your one-time password for QR login is:</p>
                   <div class='code'>{otp}</div>
                   <p>This OTP will expire in 15 minutes.</p>
                   <p>If you did not request this OTP, please ignore this email.</p>"
            );

            public static string InitialPasswordChangeConfirmation() => GetEmailTemplate(
                "Password Changed Successfully",
                @"<p>Your initial password has been changed successfully and your account is now active.</p>
                  <p>You can now log in with your new password.</p>
                  <p>If you did not make this change, please contact support immediately.</p>"
            );

            public static string UsernameChanged(string firstName, string oldUsername, string newUsername) => GetEmailTemplate(
                "Username Changed",
                $@"<p>Dear Parent of {firstName},</p>
                   <p>Your username has been changed from <strong>{oldUsername}</strong> to <strong>{newUsername}</strong> due to your name update.</p>
                   <p>Please use your new username for future logins. Your password remains unchanged.</p>
                   <br>
                   <p>Best regards,</p>
                   <p>AIS Team</p>"
            );
        }
    }
}
