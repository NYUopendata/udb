using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Common.Email.Interface
{
    public interface IEmailNotification
    {
        string From { get; set; } // 寄件者
        string To { get; } // 收件者(可多筆：以 , ; 分隔）
        string CC { get; set; }
        string Subject { get; }
        string Body { get; }
        string DownloadFile { get; set; }

        ContactInfo _view { get; set; }
    }
}