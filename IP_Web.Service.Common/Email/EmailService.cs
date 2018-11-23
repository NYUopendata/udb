using IP_Web.Service.Common.Email.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Common.Email
{


    public class EmailService : INotificationService
    {
        private readonly IEmailNotification _emailNotification;

        public EmailService(IEmailNotification emailNotification)
        {
            _emailNotification = emailNotification;
        }
        public bool Send()
        {
            using (var mail = new MailMessage())
            {
                mail.To.Add(_emailNotification.To);
                mail.From = new MailAddress(_emailNotification.To);
                mail.Subject = _emailNotification.Subject;
                mail.Body = _emailNotification.Body;
                mail.IsBodyHtml = true;

                try
                {
                    SmtpClient smtpClient = new SmtpClient("127.0.0.1", 25);
                    smtpClient.Send(mail);
                }
                catch (SmtpException ex)
                {
                    return false;
                }
            }
            return true;
        }

        public bool Send(string Type)
        {
            return false;
        }
    }
}
