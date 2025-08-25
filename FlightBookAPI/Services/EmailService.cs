
using System.Net;
using System.Net.Mail;

namespace FlightBookAPI.Services
{
    public class EmailService:IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string email, string subject, string body)
        {
           var fromEmail= "**********@gmail.com"; // Sender's Gmail address
           var fromPassword = "**********";// App password 
            var smtpclient = new SmtpClient()
            {
                Host = "smtp.gmail.com",
                Port = 587,
                UseDefaultCredentials = false,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                Credentials = new NetworkCredential(fromEmail, fromPassword),
                EnableSsl = true
            };

            var mailmessage = new MailMessage
            {
                From = new MailAddress("**********@gmail.com"),  // Sender Email here
                Subject = subject,
                Body = body,
                IsBodyHtml = true,
            };

            mailmessage.To.Add(email);
            await smtpclient.SendMailAsync(mailmessage);
        }
    }
}
