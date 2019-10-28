using Infrastructure.Service.Mail;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Service.Email.Interface
{
    public interface IEmailNotification
    {
        string To { get; set; }

        string CC { get; set; }

        string Subject { get; }
        string Body { get; }
        string DownloadFile { get; set; }

        string Email { get; }
        ContactInfo _view { get; set; }
    }
}