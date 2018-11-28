using IP_Web.ReportBase.ExecuteResult;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Common.Email.Interface
{
    public interface INotificationService
    {
        Result Send();
        bool Send(string Type);
    }
}
