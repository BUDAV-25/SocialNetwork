using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SocialNetwork.Infraestructure.Interface;
using SocialNetwork.Infraestructure.Service;
using SocialNetwork.Infraestructure.Settings;

namespace SocialNetwork.IOC.Dependencies.Infraestructure
{
    public static class EmailDependency
    {
        public static void EmailDependencyInjection(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<MailSetting>(configuration.GetSection("MailSettings"));
            services.AddTransient<IEmailService, EmailService>();
        }
    }
}
