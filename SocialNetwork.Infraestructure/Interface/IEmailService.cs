using SocialNetwork.Infraestructure.Entities;
using SocialNetwork.Infraestructure.Response;
using SocialNetwork.Infraestructure.Settings;

namespace SocialNetwork.Infraestructure.Interface
{
    public interface IEmailService
    {
        public MailSetting MailSettings { get; }
        Task<NotificationResponse> SendEmailAsync(EmailRequest emailRequest);
    }
}
