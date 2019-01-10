using IP_Web.Domain.Helper.ToruCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Service.Interface
{
    public interface IReadOnlyReportService<TViewModel>
    {
        IEnumerable<TViewModel> FilterExecuting(string Parameter);
    }

    public interface IReportBaseSetting
    {
        string[] ExportStatisticalDefinition(bool IsAuthenticated);

        string[] ExportSheetHeader(bool IsAuthenticated);

        string[] ExportSheetColumn(bool IsAuthenticated);

        string ExportSheetFormName(bool IsAuthenticated);
    }

    public interface IReportTourCard
    {
        CardModel GetTourCard(string Card, string Parameter);
    }
}