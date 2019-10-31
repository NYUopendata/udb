using IP_Web.DataAccess.IP;
using IP_Web.Service.ReportBase.ViewModel;
using System;
using System.Web.Mvc;
using IP_Web.Domain.ReportBase.Interface;
using OpenData.Controllers.ReportBase;
using IP_Web.Service.ReportBase.Interface;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;

namespace OpenData.Areas.Backend.Controllers.ReportBaseSet
{
    [Authorize]
    public class ReportImportController : EditBaseController<ReportImportViewModel, SBR_REPORT_IMPORT, IReportImport>
    {
        public ReportImportController(IReportImportService reportImportService) : base(reportImportService)
        {
            FormModel.FormName = "表冊匯入格式設定";
            FormModel.ControllerName = "ReportImport";
            FormModel.DisplayForm = "_ReportImportList";
            FormModel.FilterForm = "";
            FormModel.RptType = "";
        }

        public override string AddNewForm => "ReportImportAddNew";

        public override string DeleteForm => "_ReportImportDelete";

        public override string EditForm => "_ReportImportEdit";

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