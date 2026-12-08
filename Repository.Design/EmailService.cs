//using MailKit;
//using MailKit.Net.Smtp;
//using MailKit.Security;
//using Microsoft.Extensions.Configuration;
//using MimeKit;

//namespace Employee.BusinessLogic
//{
//    public class EmailService : IEmailService
//    {
//        private readonly IConfiguration _configuration;

//        public EmailService(IConfiguration configuration)
//        {
//            _configuration = configuration;
//        }

//        public async Task SendEmailAsync(
//            string toEmail,
//            string subject,
//            string body)
//        {
//            var senderEmail =
//                _configuration["EmailSettings:SenderEmail"];

//            var senderName =
//                _configuration["EmailSettings:SenderName"];

//            var username =
//                _configuration["EmailSettings:Username"];

//            var password =
//                _configuration["EmailSettings:Password"];

//            var smtpServer =
//                _configuration["EmailSettings:SmtpServer"];

//            var port =
//                _configuration.GetValue<int>("EmailSettings:Port");

//            if (string.IsNullOrWhiteSpace(senderEmail) ||
//                string.IsNullOrWhiteSpace(username) ||
//                string.IsNullOrWhiteSpace(password) ||
//                string.IsNullOrWhiteSpace(smtpServer) ||
//                port <= 0)
//            {
//                throw new InvalidOperationException(
//                    "SMTP configuration is missing.");
//            }

//            var message = new MimeMessage();

//            message.From.Add(
//                new MailboxAddress(senderName, senderEmail));

//            message.To.Add(
//                MailboxAddress.Parse(toEmail));

//            message.Subject = subject;

//            message.Body = new TextPart("plain")
//            {
//                Text = body
//            };

//            using var smtp = new SmtpClient();

//            await smtp.ConnectAsync(
//                smtpServer,
//                port,
//                SecureSocketOptions.StartTls);

//            await smtp.AuthenticateAsync(
//                username,
//                password);

//            await smtp.SendAsync(message);

//            await smtp.DisconnectAsync(true);
//        }
//    }
//}



using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MimeKit;

namespace Employee.BusinessLogic
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(
            IConfiguration configuration,
            ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendEmailAsync(
            string toEmail,
            string subject,
            string body)
        {
            var senderEmail =
                _configuration["EmailSettings:SenderEmail"];

            var senderName =
                _configuration["EmailSettings:SenderName"];

            var username =
                _configuration["EmailSettings:Username"];

            var password =
                _configuration["EmailSettings:Password"]
                ?.Replace(" ", "");

            var smtpServer =
                _configuration["EmailSettings:SmtpServer"];

            var port =
                _configuration.GetValue<int>("EmailSettings:Port");

            if (string.IsNullOrWhiteSpace(senderEmail) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(smtpServer) ||
                port <= 0)
            {
                throw new InvalidOperationException(
                    "SMTP configuration is missing.");
            }

            var message = new MimeMessage();

            message.From.Add(
                new MailboxAddress(
                    senderName ?? "Employee Management System",
                    senderEmail));

            message.To.Add(
                MailboxAddress.Parse(toEmail));

            message.Subject = subject;

            message.Body = new TextPart("plain")
            {
                Text = body
            };

            using var smtp = new SmtpClient();

            smtp.Timeout = 30000;

            try
            {
                _logger.LogInformation(
                    "Connecting to SMTP server {Server}:{Port}",
                    smtpServer, port);

                await smtp.ConnectAsync(
                    smtpServer,
                    port,
                    SecureSocketOptions.StartTls);

                // 465
                //            await smtp.ConnectAsync(
                //smtpServer,
                //port,
                //SecureSocketOptions.SslOnConnect);

                _logger.LogInformation(
                    "SMTP connection successful.");

                //_logger.LogInformation(
                //    "Authenticating SMTP account {Username}",
                //    username);

                //await smtp.AuthenticateAsync(
                //    username,
                //    password);

                //8/12
                _logger.LogInformation(
    "Authenticating SMTP account {Username}",
    username);

                // Check configuration before authentication
                _logger.LogInformation(
                    "SMTP Username: {Username}", username);

                _logger.LogInformation(
                    "SMTP Password Length: {Length}",
                    password?.Length ?? 0);

                // Authenticate Gmail
                await smtp.AuthenticateAsync(
                    username,
                    password);

                _logger.LogInformation(
                    "SMTP authentication successful.");
                //8/12



                _logger.LogInformation(
                    "SMTP authentication successful.");

                await smtp.SendAsync(message);

                _logger.LogInformation(
                    "Email sent successfully to recipient.");

            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "SMTP email sending failed.");

                throw;
            }
            finally
            {
                if (smtp.IsConnected)
                {
                    await smtp.DisconnectAsync(true);
                }
            }
        }
    }
}

