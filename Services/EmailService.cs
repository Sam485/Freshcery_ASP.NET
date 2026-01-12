using System.Net.Mail;
using System.Net;

namespace Freshcery.Services
{
    public class EmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendVerificationEmailAsync(string email, string verificationCode)
        {
            var emailSettings = _configuration.GetSection("EmailSettings");

            var mailMessage = new MailMessage
            {
                From = new MailAddress(emailSettings["FromAddress"]),
                Subject = "Your Verification Code",
                Body = $"Your verification code is: {verificationCode}",
                IsBodyHtml = false
            };
            mailMessage.To.Add(email);

            using var smtpClient = new SmtpClient(emailSettings["SmtpServer"])
            {
                Port = int.Parse(emailSettings["SmtpPort"]),
                Credentials = new NetworkCredential(
                    emailSettings["SmtpUsername"],
                    emailSettings["SmtpPassword"]),
                EnableSsl = bool.Parse(emailSettings["EnableSsl"])
            };

            await smtpClient.SendMailAsync(mailMessage);
        }
        public async Task SentFeedBackEmailAsync(string name, string email,string message)
        {
            var emailSettings = _configuration.GetSection("EmailSettings");

            var mailMessage = new MailMessage
            {
                From = new MailAddress(emailSettings["FromAddress"]),
                Subject = $"Customer: {name} FeedBack With Email: {email}",
                Body = $"Customer Problem: {message}",
                IsBodyHtml = false
            };
            mailMessage.To.Add(email);

            using var smtpClient = new SmtpClient(emailSettings["SmtpServer"])
            {
                Port = int.Parse(emailSettings["SmtpPort"]),
                Credentials = new NetworkCredential(
                    emailSettings["SmtpUsername"],
                    emailSettings["SmtpPassword"]),
                EnableSsl = bool.Parse(emailSettings["EnableSsl"])
            };

            await smtpClient.SendMailAsync(mailMessage);
        }
    }
}
