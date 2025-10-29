using Auth.Applicaton.Services;
using Auth.Domain.Options;
using Auth.Domain.Results;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;

namespace Auth.Infrastructure.Services;
public sealed class EmailService(ILogger<EmailService> logger, IOptions<EmailOptions> options) : IEmailService
{


    // Şifre değiştirme onayı e-postası. Sadece e-posta adresi yeterlidir.
    public async Task<Result> SendPasswordChangedConfirmationAsync(string email)
    {
        var subject = "Şifreniz Başarıyla Güncellendi!";
        var body = GeneratePasswordChangedEmailBody();
        return await SendEmailAsync(email, subject, body);
    }

    // Şifre sıfırlama e-postası. E-posta adresi ve sıfırlama linki gereklidir.
    public async Task<Result> SendPasswordResetEmailAsync(string email, string resetLink)
    {
        var subject = "Şifre Yenileme Linki";
        var body = GeneratePasswordResetEmailBody(resetLink);
        return await SendEmailAsync(email, subject, body);
    }

    // Diğer metotlar da aynı mantıkla güncellenmiştir.
    public async Task<Result> SendSecurityAlertAsync(string email, string alertMessage)
    {
        var subject = "Güvenlik Uyarısı";
        var body = GenerateSecurityAlertEmailBody(alertMessage);
        return await SendEmailAsync(email, subject, body);
    }

    public async Task<Result> SendTwoFactorCodeAsync(string email, string code)
    {
        var subject = "İki-Faktörlü Kimlik Doğrulama Kodu";
        var body = GenerateTwoFactorCodeEmailBody(code);
        return await SendEmailAsync(email, subject, body);
    }

    public async Task<Result> SendWelcomeEmailAsync(string email, string firstName)
    {
        var subject = "Hesabınıza Hoş Geldiniz!";
        var body = GenerateWelcomeEmailBody(firstName);
        return await SendEmailAsync(email, subject, body);
    }

    // Hesap kilitlendiğinde bilgilendirme e-postası
    public async Task<Result> SendAccountLockedEmailAsync(string email, DateTime lockoutEnd)
    {
        var subject = "Hesabınız Geçici Olarak Kilitlendi";
        var body = GenerateAccountLockedEmailBody(lockoutEnd);
        return await SendEmailAsync(email, subject, body);
    }

    // Oturum sonlandırıldığında bilgilendirme e-postası
    public async Task<Result> SendSessionRevokedEmailAsync(string email, string reason, string deviceInfo)
    {
        var subject = "Oturumunuz Sonlandırıldı";
        var body = GenerateSessionRevokedEmailBody(reason, deviceInfo);
        return await SendEmailAsync(email, subject, body);
    }

    private async Task<Result> SendEmailAsync(string to, string subject, string body)
    {
        try
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(options.Value.FromName, options.Value.FromAddress));
            message.To.Add(new MailboxAddress("", to));
            message.Subject = subject;

            var bodybuilder = new BodyBuilder
            {
                HtmlBody = body
            };
            message.Body = bodybuilder.ToMessageBody();

            using var client = new SmtpClient();

            if (options.Value.UseSsl)
            {
                await client.ConnectAsync(options.Value.SmtpServer, options.Value.SmtpPort, SecureSocketOptions.StartTls);
            }
            else
            {
                await client.ConnectAsync(options.Value.SmtpServer, options.Value.SmtpPort, false);
            }

            if (!string.IsNullOrEmpty(options.Value.Username))
            {
                await client.AuthenticateAsync(options.Value.Username, options.Value.Password);
            }

            await client.SendAsync(message);
            await client.DisconnectAsync(true);

            logger.LogInformation("Email sent successfully to {Email} with subject: {Subject}", to, subject);
            return Result.Success("Email sent successfully");
        }
        catch (Exception ex)
        {

            logger.LogError(ex, "Failed to send email to {Email} with subject: {Subject}", to, subject);
            return Result.Failure($"Failed to send email: {ex.Message}");
        }
    }


    private string GeneratePasswordResetEmailBody(string resetLink)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f4f4f4; }}
        .container {{ max-width: 600px; margin: 0 auto; background: white; padding: 30px; border-radius: 10px; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ text-align: center; color: #333; margin-bottom: 30px; }}
        .button {{ display: inline-block; background: #007bff; color: white; padding: 12px 30px; text-decoration: none; border-radius: 5px; margin: 20px 0; }}
        .footer {{ text-align: center; color: #666; font-size: 14px; margin-top: 30px; }}
        .warning {{ background: #fff3cd; border-left: 4px solid #ffc107; padding: 15px; margin: 20px 0; }}
    </style>
</head>
<body>
    <div class='container'>
        <h2 class='header'>🔐 Password Reset Request</h2>
        <p>You have requested to reset your password. Click the button below to create a new password:</p>
        
        <div style='text-align: center;'>
            <a href='{resetLink}' class='button'>Reset Password</a>
        </div>
        
        <div class='warning'>
            <strong>⚠️ Security Notice:</strong>
            <ul>
                <li>This link expires in <strong>15 minutes</strong></li>
                <li>If you didn't request this, please ignore this email</li>
                <li>Never share this link with anyone</li>
            </ul>
        </div>
        
        <div class='footer'>
            <p>If the button doesn't work, copy and paste this link:</p>
            <p style='word-break: break-all; color: #007bff;'>{resetLink}</p>
            <hr>
            <p>© 2024 Advanced Auth System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
    }

    private string GeneratePasswordChangedEmailBody()
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f4f4f4; }}
        .container {{ max-width: 600px; margin: 0 auto; background: white; padding: 30px; border-radius: 10px; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ text-align: center; color: #28a745; margin-bottom: 30px; }}
        .success {{ background: #d4edda; border-left: 4px solid #28a745; padding: 15px; margin: 20px 0; }}
        .footer {{ text-align: center; color: #666; font-size: 14px; margin-top: 30px; }}
    </style>
</head>
<body>
    <div class='container'>
        <h2 class='header'>✅ Password Changed Successfully</h2>
        
        <div class='success'>
            <p><strong>Your password has been successfully updated!</strong></p>
            <p>Time: {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC</p>
        </div>
        
        <p>If you didn't make this change, please contact our support team immediately and consider:</p>
        <ul>
            <li>Changing your password again</li>
            <li>Enabling two-factor authentication</li>
            <li>Reviewing your recent login activity</li>
        </ul>
        
        <div class='footer'>
            <p>© 2024 Advanced Auth System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
    }

    private string GenerateTwoFactorCodeEmailBody(string code)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f4f4f4; }}
        .container {{ max-width: 600px; margin: 0 auto; background: white; padding: 30px; border-radius: 10px; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ text-align: center; color: #333; margin-bottom: 30px; }}
        .code {{ font-size: 32px; font-weight: bold; text-align: center; background: #e9ecef; padding: 20px; border-radius: 10px; letter-spacing: 5px; margin: 20px 0; }}
        .footer {{ text-align: center; color: #666; font-size: 14px; margin-top: 30px; }}
    </style>
</head>
<body>
    <div class='container'>
        <h2 class='header'>🔐 Two-Factor Authentication Code</h2>
        <p>Your verification code is:</p>
        
        <div class='code'>{code}</div>
        
        <p style='text-align: center;'><strong>⏰ This code expires in 5 minutes</strong></p>
        
        <div class='footer'>
            <p>If you didn't request this code, please ignore this email and secure your account.</p>
            <p>© 2024 Advanced Auth System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
    }

    private string GenerateSecurityAlertEmailBody(string alertMessage)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f4f4f4; }}
        .container {{ max-width: 600px; margin: 0 auto; background: white; padding: 30px; border-radius: 10px; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ text-align: center; color: #dc3545; margin-bottom: 30px; }}
        .alert {{ background: #f8d7da; border-left: 4px solid #dc3545; padding: 15px; margin: 20px 0; }}
        .footer {{ text-align: center; color: #666; font-size: 14px; margin-top: 30px; }}
    </style>
</head>
<body>
    <div class='container'>
        <h2 class='header'>⚠️ Security Alert</h2>
        
        <div class='alert'>
            <p>{alertMessage}</p>
            <p><strong>Time:</strong> {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC</p>
        </div>
        
        <p><strong>Recommended actions:</strong></p>
        <ul>
            <li>Review your recent account activity</li>
            <li>Change your password if necessary</li>
            <li>Enable two-factor authentication</li>
            <li>Contact support if you suspect unauthorized access</li>
        </ul>
        
        <div class='footer'>
            <p>If this wasn't you, please secure your account immediately.</p>
            <p>© 2024 Advanced Auth System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
    }

    private string GenerateWelcomeEmailBody(string firstName)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f4f4f4; }}
        .container {{ max-width: 600px; margin: 0 auto; background: white; padding: 30px; border-radius: 10px; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ text-align: center; color: #28a745; margin-bottom: 30px; }}
        .feature {{ background: #f8f9fa; padding: 15px; margin: 10px 0; border-radius: 5px; }}
        .footer {{ text-align: center; color: #666; font-size: 14px; margin-top: 30px; }}
    </style>
</head>
<body>
    <div class='container'>
        <h2 class='header'>🎉 Welcome to Advanced Auth System, {firstName}!</h2>
        
        <p>Your account has been successfully created. Here's what you can do:</p>
        
        <div class='feature'>
            <h4>🔐 Security Features</h4>
            <ul>
                <li>Two-Factor Authentication</li>
                <li>Session Management</li>
                <li>Login History Tracking</li>
            </ul>
        </div>
        
        <div class='feature'>
            <h4>📁 File Management</h4>
            <ul>
                <li>Secure file uploads</li>
                <li>Automatic processing</li>
                <li>Thumbnail generation</li>
            </ul>
        </div>
        
        <div class='footer'>
            <p>Get started by logging into your account!</p>
            <p>© 2024 Advanced Auth System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
    }

    private string GenerateAccountLockedEmailBody(DateTime lockoutEnd)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f4f4f4; }}
        .container {{ max-width: 600px; margin: 0 auto; background: white; padding: 30px; border-radius: 10px; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ text-align: center; color: #ffc107; margin-bottom: 30px; }}
        .warning {{ background: #fff3cd; border-left: 4px solid #ffc107; padding: 15px; margin: 20px 0; }}
        .footer {{ text-align: center; color: #666; font-size: 14px; margin-top: 30px; }}
    </style>
</head>
<body>
    <div class='container'>
        <h2 class='header'>🔒 Account Temporarily Locked</h2>
        
        <div class='warning'>
            <p><strong>Your account has been temporarily locked due to multiple failed login attempts.</strong></p>
            <p><strong>Unlock time:</strong> {lockoutEnd:yyyy-MM-dd HH:mm} UTC</p>
            <p><strong>Remaining:</strong> Approximately {(lockoutEnd - DateTime.UtcNow).Minutes} minutes</p>
        </div>
        
        <p><strong>What happened?</strong></p>
        <p>We detected 5 consecutive failed login attempts, so we've temporarily locked your account for security.</p>
        
        <p><strong>What can you do?</strong></p>
        <ul>
            <li>Wait for the lockout period to expire</li>
            <li>Use the 'Forgot Password' feature if you can't remember your password</li>
            <li>Contact support if you suspect unauthorized access</li>
        </ul>
        
        <div class='footer'>
            <p>This is an automated security measure to protect your account.</p>
            <p>© 2024 Advanced Auth System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
    }

    private string GenerateSessionRevokedEmailBody(string reason, string deviceInfo)
    {
        return $@"
<!DOCTYPE html>
<html>
<head>
    <style>
        body {{ font-family: Arial, sans-serif; margin: 0; padding: 20px; background-color: #f4f4f4; }}
        .container {{ max-width: 600px; margin: 0 auto; background: white; padding: 30px; border-radius: 10px; box-shadow: 0 4px 6px rgba(0,0,0,0.1); }}
        .header {{ text-align: center; color: #17a2b8; margin-bottom: 30px; }}
        .info {{ background: #d1ecf1; border-left: 4px solid #17a2b8; padding: 15px; margin: 20px 0; }}
        .footer {{ text-align: center; color: #666; font-size: 14px; margin-top: 30px; }}
    </style>
</head>
<body>
    <div class='container'>
        <h2 class='header'>🚪 Session Terminated</h2>
        
        <div class='info'>
            <p><strong>One of your sessions has been terminated.</strong></p>
            <p><strong>Device:</strong> {deviceInfo}</p>
            <p><strong>Reason:</strong> {reason}</p>
            <p><strong>Time:</strong> {DateTime.UtcNow:yyyy-MM-dd HH:mm} UTC</p>
        </div>
        
        <p>If this action was unexpected, please:</p>
        <ul>
            <li>Change your password immediately</li>
            <li>Review your login history</li>
            <li>Enable two-factor authentication</li>
            <li>Contact support if needed</li>
        </ul>
        
        <div class='footer'>
            <p>Your account security is our priority.</p>
            <p>© 2024 Advanced Auth System. All rights reserved.</p>
        </div>
    </div>
</body>
</html>";
    }
}

