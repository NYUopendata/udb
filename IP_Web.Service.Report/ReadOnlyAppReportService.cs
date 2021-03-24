using Infrastructure.Helper.PageParameter;
using IP_Web.Domain.ReportBase;
using IP_Web.Domain.ReportBase.Interface;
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
    public class ReadOnlyAppReportService<TViewModel> : IReadOnlyAppService<TViewModel>, IReportBaseSetting, IReportExport, IReportAuditInfo
                where TViewModel : class
    {
        private IReadOnlyReportService<TViewModel> _ReportService;
        private IReportBaseSetting _ReportBaseSetting;
        private IReportExport _IReportExport;
        private IReportOperatorService _ReportOperator;
        private IReportDisplayService _ReportDisplay;
        private IReportDisplayForm _ReportDisplayForm;

        public string ServiceName => _ReportBaseSetting.ServiceName;

        public string ReportId => _ReportBaseSetting.ServiceName;

       // public string[] ExportSheetHeader(string FormName, bool IsAuthenticated) => _IReportExport.ExportSheetHeader(ExportSheetFormName, IsAuthenticated);

        public string[] ExportSheetHeader(string FormName, bool IsAuthenticated) => _ReportDisplayForm.GetExportSheetColumn(ReportId,IsAuthenticated, ExportColumnType.Header, FormName);
     
        public string[] ExportStatisticalDefinition(bool IsAuthenticated) => _IReportExport.ExportStatisticalDefinition(IsAuthenticated);

        public string[] ExportSheetColumn(bool IsAuthenticated) => _ReportDisplayForm.GetExportSheetColumn(ReportId, IsAuthenticated, ExportColumnType.Column);

        public string ExportSheetFormName => _ReportDisplay.GetReportName(ServiceName);

        public bool IsReportAuditOperator => _ReportOperator.IsReportAuditOperator(ExportSheetFormName, HttpContext.Current.User.Identity.Name);

        public string MoneyUnit => _IReportExport.MoneyUnit;

        public ReadOnlyAppReportService(
            IReadOnlyReportService<TViewModel> ReportService
            )
        {
            _ReportService = ReportService;
            _ReportOperator = new ReportOperatorService();
            _ReportDisplay = new ReportDisplayService();
            _ReportBaseSetting = ReportService as IReportBaseSetting;
            _IReportExport = ReportService as IReportExport;
            _ReportDisplayForm = new ReportDisplayForm();

            //statCardService = new StatCardAppService();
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
    }
}