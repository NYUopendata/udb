using Infrastructure.Helper.ToruCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Service.Interface
{
    public interface IReadOnlyReportService<TViewModel>
    {
        IEnumerable<TViewModel> FilterResult { get; }

        IEnumerable<TViewModel> FilterExecuting(string Parameter, bool IsAudit);

        IEnumerable<TViewModel> AddCondition(Expression<Func<TViewModel, bool>> Column);
    }

    public interface IReportBaseSetting
    {
        string ServiceName { get; }
    }

    public interface IReportExport
    {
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