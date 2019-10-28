using Infrastructure.WebExtension.Form.DataRequest.Interface;
using Infrastructure.WebExtension.Form.FormData.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.WebExtension.Form.FormModel.Report.Interface
{
    public interface IReadOnlyReportModel<T> : IFormData<T>, IReadOnlyReportInfo, IFormDataRequest
    {
    }
}