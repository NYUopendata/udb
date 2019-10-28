using Infrastructure.WebExtension.Form.FormInfo.Interface;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Report.WebExtension.Interface
{
    public interface IReadOnlyReportInfo : IFilterFormInfo
    {
        IDefinitionCollection DefinitionCollection { get; set; }
    }
}