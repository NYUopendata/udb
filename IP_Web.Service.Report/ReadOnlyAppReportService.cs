using IP_Web.Domain.Helper.ToruCard;
using IP_Web.Domain.Service.Interface;
using IP_Web.Service.ReportBase;
using IP_Web.Service.ReportBase.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Report
{
    public class ReadOnlyAppReportService<TViewModel> : IReadOnlyAppService<TViewModel>, IReportBaseSetting, IReportTourCard
                where TViewModel : class
    {
        private IReadOnlyReportService<TViewModel> _ReportService;
        private IReportOperatorService ReportOperator => new ReportOperatorService();
        private IReportDisplayService ReportDisplay => new ReportDisplayService();

        public string ServiceName => _ReportService.ServiceName;

        public string[] ExportSheetHeader(string FormName) => _ReportService.ExportSheetHeader(ExportSheetFormName);

        public string[] ExportStatisticalDefinition(bool IsAuthenticated) => _ReportService.ExportSheetColumn(true);

        public string[] ExportSheetColumn(bool IsAuthenticated) => _ReportService.ExportSheetColumn(true);

        public string ExportSheetFormName => ReportDisplay.GetReportName(ServiceName);

        public ReadOnlyAppReportService(IReadOnlyReportService<TViewModel> ReportService)
        {
            _ReportService = ReportService;
        }

        public IEnumerable<TViewModel> GetAll(string Parameter)
        {
            return _ReportService.FilterExecuting(Parameter);
        }

        public CardModel GetTourCard(string Card, string Parameter)
        {
            IReportTourCard TourCard = _ReportService as IReportTourCard;
            return TourCard.GetTourCard(Card, Parameter);
        }
    }
}