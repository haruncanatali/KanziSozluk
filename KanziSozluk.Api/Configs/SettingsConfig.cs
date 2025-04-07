using FluentValidation;
using KanziSozluk.Api.Services.SignalR;
using KanziSozluk.Application.Common.Interfaces.SignalR;
using KanziSozluk.Application.Common.Managers;
using KanziSozluk.Application.Common.Models;
using System.Globalization;
using KanziSozluk.Application.Common.Interfaces;

namespace KanziSozluk.Api.Configs
{
    public static class SettingsConfig
    {
        public static IServiceCollection AddSettingsConfig(this IServiceCollection services, IConfiguration configuration)
        {
            var cultureInfo = new CultureInfo("tr-TR");
            System.Threading.Thread.CurrentThread.CurrentUICulture = cultureInfo;
            ValidatorOptions.Global.LanguageManager.Culture = cultureInfo;
            CultureInfo.DefaultThreadCurrentCulture = cultureInfo;
            CultureInfo.DefaultThreadCurrentUICulture = cultureInfo;

            services.Configure<TokenSettings>(configuration.GetSection("TokenSetting"));
            services.Configure<AWS3UserImagesSetting>(configuration.GetSection("AWS3UserImagesSetting"));
            services.Configure<AWSESetting>(configuration.GetSection("AWSESetting"));
            services.AddTransient<TokenManager>();

            services.AddScoped<IFileManager, FileManager>();
            services.AddScoped<IMailManager, MailManager>();
            services.AddScoped<IIpLocationService, IpLocationManager>();
            services.AddScoped<IUserNotificationService, UserNotificationService>();

            return services;
        }
    }
}
