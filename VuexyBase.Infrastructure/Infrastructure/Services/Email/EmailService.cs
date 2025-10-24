using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using VuexyBase.Application.Application.Contracts.Infrastructure.Email;
using VuexyBase.Application.Application.DTOs.Email;
using Microsoft.AspNetCore.Hosting;

namespace VuexyBase.Application.Application.Services.Shared.Email
{
    public class EmailService : IEmailService
    {
        private readonly string emailAddress;
        private readonly string password;
        private readonly string displayName = "MyApp";
        private readonly IWebHostEnvironment environment;
        public EmailService(IConfiguration configuration, IWebHostEnvironment environment)
        {
            this.environment = environment;
            // Read email settings from configuration depending on the project you are running
            emailAddress = configuration["EmailSettings:EmailAddress"];
            password = configuration["EmailSettings:Password"];
            displayName = configuration["EmailSettings:DisplayName"];
            if (string.IsNullOrEmpty(emailAddress) || string.IsNullOrEmpty(password))
            {
                throw new ArgumentNullException("Email settings are not configured properly.");
            }
        }

        public void SendEmail(EmailDto email)
        {
            MailMessage message = new MailMessage();
            message.From = new MailAddress(emailAddress, displayName);
            message.To.Add(email.To);
            message.IsBodyHtml = true;
            message.Subject = email.Subject;

            message.Body = GetTemplate(email);

            using SmtpClient smtpClient = new SmtpClient("smtp.gmail.com", 587);
            smtpClient.EnableSsl = true;
            smtpClient.Credentials = new NetworkCredential(emailAddress, password);
            try
            {
                smtpClient.Send(message);
            }
            catch (Exception ex)
            {
                // Log exception or handle it as needed
                throw new InvalidOperationException("Failed to send email.", ex);
            }
        }
        private string GetTemplate(EmailDto email)
        {
            string filePath = string.Empty;
            string body = string.Empty;
            switch (email.Template)
            {
                case MailTemplates.ForgetPassword:
                    filePath = Path.Combine(environment.WebRootPath, "Templates", "ForgetPassword.html");
                    body = System.IO.File.ReadAllText(filePath);
                    body = body.Replace("{{UserName}}", email.username);
                    body = body.Replace("{{Link}}", email.Link);
                    body = body.Replace("{{Otp}}", email.Otp.ToString());
                    break;
                case MailTemplates.Welcome:
                    filePath = Path.Combine(environment.WebRootPath, "Templates", "Welcome.html");
                    body = System.IO.File.ReadAllText(filePath);
                    body = body.Replace("{{UserName}}", email.username);
                    body = body.Replace("{{Link}}", email.Link);
                    body = body.Replace("{{Otp}}", email.Otp.ToString());
                    break;
                case MailTemplates.General:
                    filePath = Path.Combine(environment.WebRootPath, "Templates", "General.html");
                    body = System.IO.File.ReadAllText(filePath);
                    body = body.Replace("{{UserName}}", email.username);
                    body = body.Replace("{{Link}}", email.Link);
                    body = body.Replace("{{Otp}}", email.Otp.ToString());
                    break;
                default:
                    break;
            }
            return body;
        }
    }
}
