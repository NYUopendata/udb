using IP_Web.ReportBase.ExecuteResult;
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
        public Result Send()
        {
            using (var mail = new MailMessage())
            {
                mail.To.Add(_emailNotification.Email);
                mail.From = new MailAddress(_emailNotification.To);
                mail.Subject = _emailNotification.Subject;
                mail.Body = _emailNotification.Body;
                mail.IsBodyHtml = true;

                try
                {
                    //SmtpClient smtpClient = new SmtpClient("127.0.0.1", 25);
                    //smtpClient.DeliveryMethod = SmtpDeliveryMethod.PickupDirectoryFromIis;
                    SmtpClient smtpClient = new SmtpClient();
                    //smtpClient.Host = "smtp.gmail.com";
                    smtpClient.Host = "webmail.yuntech.edu.tw";
                    smtpClient.Port = 25;
                    smtpClient.UseDefaultCredentials = false;
                    smtpClient.Credentials = new System.Net.NetworkCredential("opendata", "5tgb^YHN");
                    //smtpClient.Credentials = new System.Net.NetworkCredential("eric19850514", "looyobojdem");// Enter senders User name and password
                    smtpClient.EnableSsl = false;
                    smtpClient.Send(mail);
                }
                catch (SmtpException ex)
                {
                    return new Result { Level = ResultLevel.Warning,Success=false, Messages = ex.InnerException.ToString()+ex.Message };
                }
            }
            return new Result { Level = ResultLevel.Info, Success = true, Messages = "寄送成功" };
        }

        public bool Send(string Type)
        {
            return false;
        }
    }
}
