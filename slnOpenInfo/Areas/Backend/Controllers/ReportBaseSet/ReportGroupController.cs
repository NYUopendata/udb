using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase.Interface;
using IP_Web.Service.ReportBase;
using IP_Web.Service.ReportBase.ViewModel;
using System;
using System.Web.Mvc;
using OpenData.Controllers.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase;
using IP_Web.Domain.Helper.Result;
using IP_Web.Service.ReportBase.Interface;

namespace OpenData.Areas.Backend.Controllers.ReportBaseSet
{
    [Authorize]
    public class ReportGroupController : EditBaseController<ReportGroupViewModel, SBR_REPORT_GROUP, IReportGroup>
    {
        public override string ControllerName => "ReportGroup";

        public override string FormName => "表冊群組設定";
        public override string DisplayForm => "_ReportGroupList";

        public override string AddNewForm => "ReportGroupAddNew";

        public override string EditForm => "_ReportGroupEdit";

        public override string DeleteForm => "_ReportGroupDelete";

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

        public ReportGroupController(IReportGroupService reportGroupService)
            : base(reportGroupService)
        {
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

        public override Result BeforeAddorUpdate(FormDataRequest Parameter)
        {
            Result BeforeAddorUpdateResult = new Result();
            ///Check
            ///
            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
            return BeforeAddorUpdateResult;
        }

        public override Result AfterConfirm(ReportGroupViewModel obj, FormMode mode)
        {
            Result AfterConfirmResult = new Result();
            ///Check
            if (AfterConfirmResult.InnerResults.Count == 0)
                AfterConfirmResult.Success = true;
            return AfterConfirmResult;
        }
    }
}