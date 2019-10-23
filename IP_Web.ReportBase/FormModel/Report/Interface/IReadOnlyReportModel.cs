using IP_Web.ReportBase.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.ReportBase.FormModel.Report.Interface
{
    public interface IReadOnlyReportModel<T> : IFormData<T>, IReadOnlyReportInfo, IFormDataRequest
    {
    }
}