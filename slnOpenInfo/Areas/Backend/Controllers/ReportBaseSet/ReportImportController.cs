using IP_Web.DataAccess.IP;
using IP_Web.Service.ReportBase.ViewModel;
using System;
using System.Web.Mvc;
using IP_Web.Domain.ReportBase.Interface;
using OpenData.Controllers.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.Domain.Helper.Result;
using IP_Web.ReportBase;
using IP_Web.Service.ReportBase.Interface;

namespace OpenData.Areas.Backend.Controllers.ReportBaseSet
{
    [Authorize]
    public class ReportImportController : EditBaseController<ReportImportViewModel, SBR_REPORT_IMPORT, IReportImport>
    {
        public ReportImportController(IReportImportService reportImportService)
            : base(reportImportService)
        {
        }

        public override string AddNewForm => "ReportImportAddNew";

        public override string ControllerName => "ReportImport";

        public override string DeleteForm => "_ReportImportDelete";

        public override string DisplayForm => "_ReportImportList";

        public override string EditForm => "_ReportImportEdit";

        public override string FormName => "表冊匯入格式設定";

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

        public override Result AfterConfirm(ReportImportViewModel obj, FormMode mode)
        {
            Result AfterConfirmResult = new Result();
            ///Check
            if (AfterConfirmResult.InnerResults.Count == 0)
                AfterConfirmResult.Success = true;
            return AfterConfirmResult;
        }

        public override Result BeforeAddorUpdate(FormDataRequest Parameter)
        {
            Result BeforeAddorUpdateResult = new Result();
            ///Check
            ///
            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
            return BeforeAddorUpdateResult;
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }
    }
}