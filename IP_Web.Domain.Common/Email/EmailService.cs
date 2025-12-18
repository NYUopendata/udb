using Infrastructure.Helper.Result;
using Infrastructure.Helper.Result.Interface;
using IP_Web.Domain.Common.Email.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace IP_Web.Domain.Common.Email
{
    public class EmailService : INotificationService
    {
        private readonly IEmailNotification _emailNotification;

        private Result ErrorList;

        public static Result IsValidEmail(string Email, string Who)
        {
            if (String.IsNullOrEmpty(Email))
                return new Result { Level = ResultLevel.Warning, Success = false, Messages = $"{Who}電子信箱不可為空" };
            string pattern = @"[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?";
            Regex reg = new Regex(pattern, RegexOptions.Compiled | RegexOptions.IgnoreCase);
            if (!reg.IsMatch(Email))
                return new Result { Level = ResultLevel.Warning, Success = false, Messages = $"{Who}電子信箱格式錯誤" };
            return new Result { Level = ResultLevel.Success, Success = true, Messages = $"{Who}電子信箱格式正確" }; ;
        }

        public EmailService(IEmailNotification emailNotification)
        {
            _emailNotification = emailNotification;
            ErrorList = new Result();
        }

        public Result Send()
        {
            if (_emailNotification is null)
                ErrorList.InnerResults.Add(new Result { Level = ResultLevel.Danger, Success = false, Messages = "IEmailNotification物件未實體化" });
            ErrorList.InnerResults.Add(IsValidEmail(_emailNotification.From, "寄件者"));
            ErrorList.InnerResults.Add(IsValidEmail(_emailNotification.To, "收件者"));
            if (_emailNotification.CC != null && _emailNotification.CC.Length > 0)
                ErrorList.InnerResults.Add(IsValidEmail(_emailNotification.CC, "副本收件者"));
            if (string.IsNullOrEmpty(_emailNotification.Subject))
                ErrorList.InnerResults.Add(new Result { Level = ResultLevel.Danger, Success = false, Messages = "主旨不可為空白，請填寫主旨" });
            if (string.IsNullOrEmpty(_emailNotification.Body))
                ErrorList.InnerResults.Add(new Result { Level = ResultLevel.Danger, Success = false, Messages = "信件內容為空白，請填寫內容" });
            if (ErrorList.InnerResults.Any(x => x.Success.Equals(false)))
            {
                ErrorList.Level = ResultLevel.Warning;
                ErrorList.Success = false;
                return ErrorList;
            }
            using (var mail = new MailMessage())
            {
                mail.To.Add(_emailNotification.To);
                if (_emailNotification.CC != null && _emailNotification.CC.Length > 0)
                    mail.CC.Add(_emailNotification.From);
                mail.From = new MailAddress(_emailNotification.From);
                mail.Subject = _emailNotification.Subject;
                mail.Body = _emailNotification.Body;
                mail.IsBodyHtml = true;
                if (!string.IsNullOrEmpty(_emailNotification.DownloadFile))
                {
                    Attachment attachment = new Attachment(_emailNotification.DownloadFile);
                    mail.Attachments.Add(attachment);
                }
                mail.DeliveryNotificationOptions = DeliveryNotificationOptions.OnSuccess;
                mail.Priority = MailPriority.High;
                mail.Headers.Add("Disposition-Notification-To", "opendata@yuntech.edu.tw");
                try
                {
                    // 啟用 TLS 1.2 或更高版本以支援現代加密協議
                    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
                    
                    SmtpClient smtpClient = new SmtpClient
                    {
                        Host = "smtp.office365.com",
                        Port = 587,
                        EnableSsl = true,
                        UseDefaultCredentials = false,
                        Credentials = new System.Net.NetworkCredential("opendata2v@live.yuntech.edu.tw", "M$566847096432ol"),

                    };
                    smtpClient.Send(mail);
                }
                catch (SmtpException ex)
                {
                    ErrorList.InnerResults.Add(new Result { Level = ResultLevel.Warning, Success = false, Messages = ex.InnerException.ToString() + ex.Message });
                    return ErrorList;
                }
            }
            ErrorList.InnerResults.Add(new Result { Level = ResultLevel.Info, Success = true, Messages = "寄送成功" });
            return ErrorList;
        }
    }
}