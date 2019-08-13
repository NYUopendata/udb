using IP_Web.Domain.Helper.PageParameter;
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
using System.Web;

namespace IP_Web.Service.Report
{
    public class ReadOnlyAppReportService<TViewModel> : IReadOnlyAppService<TViewModel>, IReportBaseSetting, IReportExport, IReportTourCard, IReportAuditInfo
                where TViewModel : class
    {
        private IReadOnlyReportService<TViewModel> _ReportService;
        private IReportBaseSetting _ReportBaseSetting;
        private IReportExport _IReportExport;
        private IReportOperatorService ReportOperator => new ReportOperatorService();
        private IReportDisplayService ReportDisplay => new ReportDisplayService();

        public string ServiceName => _ReportBaseSetting.ServiceName;

        public string[] ExportSheetHeader(string FormName) => _IReportExport.ExportSheetHeader(ExportSheetFormName);

        public string[] ExportStatisticalDefinition(bool IsAuthenticated) => _IReportExport.ExportStatisticalDefinition(true);

        public string[] ExportSheetColumn(bool IsAuthenticated) => _IReportExport.ExportSheetColumn(true);

        public string ExportSheetFormName => ReportDisplay.GetReportName(ServiceName);

        public bool IsReportAuditOperator => ReportOperator.IsReportAuditOperator(ExportSheetFormName, HttpContext.Current.User.Identity.Name);

        public ReadOnlyAppReportService(IReadOnlyReportService<TViewModel> ReportService)
        {
            _ReportService = ReportService;
            _ReportBaseSetting = ReportService as IReportBaseSetting;
            _IReportExport = ReportService as IReportExport;
        }

        public IEnumerable<TViewModel> GetAll(string Parameter)
        {
            bool IsAudit = false;
            if (!string.IsNullOrEmpty(Parameter))
            {
                ParameterRequest parameters = ParameterTranslate.Deserialize<ParameterRequest>(Parameter);
                if (IsReportAuditOperator && (parameters.AuditStatus ?? "N").Equals("Y"))
                    IsAudit = true;
            }
            _ReportService.FilterExecuting(Parameter, IsAudit);
            return _ReportService.FilterResult;
        }

        public CardModel GetTourCard(string Card, string Parameter)
        {
            IReportTourCard TourCard = _ReportService as IReportTourCard;
            return TourCard.GetTourCard(Card, Parameter);
        }
    }
}