using System.Net;
using Amazon;
using Amazon.SimpleEmail.Model;
using Amazon.SimpleEmail;
using KanziSozluk.Application.Common.Interfaces;
using KanziSozluk.Application.Common.Models;
using KanziSozluk.Domain.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using KanziSozluk.Application.Common.Helpers;

namespace KanziSozluk.Application.Common.Managers
{
    public class MailManager : IMailManager
    {
        private readonly AWSESetting _awseSetting;

        public MailManager(IOptions<AWSESetting> awseSetting)
        {
            _awseSetting = awseSetting.Value;
        }

        public async Task<bool> PrepareVerificationMail(UserManager<User> userManager, User user)
        {
            user.VerificationCode = Guid.NewGuid().ToString().SafeSubstring(0, 16);
            user.VerificationValidityTime = DateTime.Now.AddDays(7);
            user.EmailConfirmed = false;
            await userManager.UpdateAsync(user);

            string
                subject = "Mail Doğrulama Linkiniz",
                body = "Mail doğrulama linkiniz aşağıdaki gibidir. <br/>" +
                       $"https://localhost:7024/api/Users/MailVerification?UserId={user.Id}&VerificationCode={user.VerificationCode}";

            var response = await SendEmail([user.Email!], subject, body);

            return response;
        }

        public async Task<bool> SendEmail(List<string> toAddresses, string subject, string body)
        {
            var client = new AmazonSimpleEmailServiceClient(_awseSetting.AccessKey, _awseSetting.SecretKey, RegionEndpoint.GetBySystemName(_awseSetting.Region));

            var sendRequest = new SendEmailRequest
            {
                Source = _awseSetting.FromEmail,
                Destination = new Destination
                {
                    ToAddresses = toAddresses
                },
                Message = new Message
                {
                    Subject = new Content(subject),
                    Body = new Body
                    {
                        Text = new Content(body)
                    }
                }
            };

            try
            {
                var response = await client.SendEmailAsync(sendRequest);

                return response.HttpStatusCode == HttpStatusCode.OK;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
