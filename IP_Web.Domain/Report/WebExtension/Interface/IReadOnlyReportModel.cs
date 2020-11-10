using Infrastructure.WebExtension.Form.DataRequest.Interface;
using Infrastructure.WebExtension.Form.FormData.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Report.WebExtension.Interface
{
    public interface IReadOnlyReportModel<T> : IFormData<T>, IReadOnlyReportInfo, IFormDataRequest
    {
    }
}