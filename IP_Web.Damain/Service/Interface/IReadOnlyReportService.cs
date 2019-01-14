using IP_Web.Domain.Helper.ToruCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Service.Interface
{
    public interface IReadOnlyReportService<TViewModel> : IReportBaseSetting
    {
        IEnumerable<TViewModel> FilterExecuting(string Parameter);
    }

    public interface IReportBaseSetting
    {
        string ServiceName { get; }

        string[] ExportStatisticalDefinition(bool IsAuthenticated);

        string[] ExportSheetHeader(string FormName);

        string[] ExportSheetColumn(bool IsAuthenticated);

        string ExportSheetFormName { get; }
    }

    public interface IReportTourCard
    {
        CardModel GetTourCard(string Card, string Parameter);
    }

    public interface IReportAuditInfo
    {
        bool IsReportAuditOperator { get; }
    }
}