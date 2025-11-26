using Infrastructure.DtoModels.DtoEmail;
using Infrastructure.SettingsClass;
using MailKit.Net.Smtp;
using Microsoft.Extensions.Options;
using MimeKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.EmailService
{
    public class EmailService : IEmailService
    {
        private readonly MailSettings _settings;
        public EmailService(IOptions<MailSettings> options)
        {
            _settings = options.Value;
            
        }

        public async Task SendEmailAsync(CustomEmailRequestDto model)
        {
            var email = new MimeMessage();

            email.From.Add(new MailboxAddress(_settings.DisplayName, _settings.Email));

            email.To.Add(MailboxAddress.Parse(model.ToEmail));

            email.Subject = model.Subject;

            var builder = new BodyBuilder
            {
                HtmlBody = model.Body
            };

            if (model.Attachments != null)
            {
                foreach (var file in model.Attachments)
                {
                    if (file.Length > 0)
                    {
                        using var ms = new MemoryStream();
                        await file.CopyToAsync(ms);
                        builder.Attachments.Add(file.FileName, ms.ToArray());
                    }
                }
            }

            email.Body = builder.ToMessageBody();
            try
            {
                using var smtp = new SmtpClient();
                await smtp.ConnectAsync(_settings.Host, _settings.Port, MailKit.Security.SecureSocketOptions.StartTls);
                await smtp.AuthenticateAsync(_settings.Email, _settings.Password);
                await smtp.SendAsync(email);
                await smtp.DisconnectAsync(true);
            }
            catch (Exception ex) { 
            Console.WriteLine(ex.Message);
            }
         
        }
    }
}
