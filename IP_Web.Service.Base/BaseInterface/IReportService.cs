using IP_Web.ReportBase.ToruCard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Base.BaseInterface
{
    public interface IReportService<TViewModel>
    {
        int CurrentPageNumber { get; set; }
        int CurrentPageSize { get; set; }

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