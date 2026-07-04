using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace CMS.Backend.Services
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string htmlMessage);
    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string htmlMessage)
        {
            var host = _config["SmtpSettings:Host"] ?? "smtp.gmail.com";
            var portString = _config["SmtpSettings:Port"] ?? "587";
            int port = int.TryParse(portString, out int p) ? p : 587;
            var username = _config["SmtpSettings:Username"];
            var password = _config["SmtpSettings:Password"]; // Mật khẩu ứng dụng của Gmail
            var displayName = _config["SmtpSettings:DisplayName"] ?? "DiepCMS Fashion";

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                // Nếu chưa cấu hình, tạm thời bỏ qua gửi mail để không làm gián đoạn đồ án
                Console.WriteLine("Cảnh báo: Chưa cấu hình SmtpSettings trong appsettings.json. Bỏ qua việc gửi email.");
                return;
            }

            var message = new MailMessage();
            message.From = new MailAddress(username, displayName);
            message.To.Add(new MailAddress(toEmail));
            message.Subject = subject;
            message.Body = htmlMessage;
            message.IsBodyHtml = true;

            using var client = new SmtpClient(host, port);
            client.Credentials = new NetworkCredential(username, password);
            client.EnableSsl = true;

            await client.SendMailAsync(message);
        }
    }
}
