using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using SocialNetwork.Infraestructure.Entities;
using SocialNetwork.Infraestructure.Interface;
using SocialNetwork.Infraestructure.Response;
using SocialNetwork.Infraestructure.Settings;

namespace SocialNetwork.Infraestructure.Service
{
    public class EmailService : IEmailService
    {
        public MailSetting MailSettings { get; set; }

        public EmailService(IOptions<MailSetting> options) => MailSettings = options.Value;

        public async Task<NotificationResponse> SendEmailAsync(EmailRequest emailRequest)
        {
            NotificationResponse response = new NotificationResponse();
            try
            {
                var email = EmailMessage(emailRequest);

                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(MailSettings.SmtpHost, MailSettings.SmtpPort, SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(MailSettings.SmtpUser, MailSettings.SmtpPass);
                await smtp.SendAsync(email);
                smtp.Disconnect(true);
            }
            catch (Exception ex)
            {
                response.Messages = $"Ha ocurrido un error enviando el mail.{ex.Message}";
            }
            return response;
        }

        public MimeMessage EmailMessage(EmailRequest emailRequest)
        {
            var email = new MimeMessage
            {
                Sender = MailboxAddress.Parse(emailRequest.From ?? MailSettings.EmailFrom),
                Subject = emailRequest.Subject
            };
            email.To.Add(MailboxAddress.Parse(emailRequest.To));
            email.Body = new BodyBuilder { HtmlBody = emailRequest.Body }.ToMessageBody();

            return email;
        }
    }
}
