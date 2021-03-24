using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Service.Interface
{
    public interface IReportExport
    {
        string[] ExportStatisticalDefinition(bool IsAuthenticated);

        string[] ExportSheetHeader(string FormName, bool IsAuthenticated);

        string[] ExportSheetColumn(bool IsAuthenticated);

        string ExportSheetFormName { get; }

        string MoneyUnit { get; }
    }
}