using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace Ecomm_Project_113.utility
{
    public class EmailSender : IEmailSender
    {
        private readonly IConfiguration _configuration;
        private readonly EmailSetting _EmailSettings;
        public EmailSender(IConfiguration configuration,IOptions<EmailSetting>emailSettings)
        {
            _configuration = configuration;
            _EmailSettings = emailSettings.Value;
        }
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            Execute(email, subject, htmlMessage).Wait();
            return Task.FromResult(0);
        }
        public async Task Execute(string email, string subject, string message)
        {
            try
            {
                string toEmail = string.IsNullOrEmpty(email) ? _EmailSettings.ToEmail : email;

                using (MailMessage mail = new MailMessage())
                {
                    mail.From = new MailAddress(_EmailSettings.UsernameEmail, "Book Shopping App");
                    mail.To.Add(toEmail);

                    // Add CC only if it's not null or empty
                    if (!string.IsNullOrEmpty(_EmailSettings.CcEmail))
                    {
                        mail.CC.Add(_EmailSettings.CcEmail);
                    }

                    mail.Subject = "Shopping App: " + subject;
                    mail.Body = message;
                    mail.IsBodyHtml = true;
                    mail.Priority = MailPriority.High;

                    using (SmtpClient smtp = new SmtpClient(_EmailSettings.PrimaryDomain, _EmailSettings.PrimaryPort))
                    {
                        smtp.Credentials = new NetworkCredential(_EmailSettings.UsernameEmail, _EmailSettings.UsernamePassword);
                        smtp.EnableSsl = true;

                        await smtp.SendMailAsync(mail);
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error → Do NOT swallow silently
                Console.WriteLine("Email Sending Error: " + ex.Message);
                throw;   // IMPORTANT: rethrow so you can debug real issue
            }
        }

    }
}








            

