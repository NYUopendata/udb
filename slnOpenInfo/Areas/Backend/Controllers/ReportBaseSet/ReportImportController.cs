using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase;
using IP_Web.Service.ReportBase.Interface;
using IP_Web.Service.ReportBase.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Domain.ReportBase.Interface;
using IP_Web.Service.ReportBase;
using IP_Web.Service.Base.BaseModel;
using OpenData.Controllers.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase;

namespace OpenData.Areas.Backend.Controllers.ReportBaseSet
{
    [Authorize]
    public class ReportImportController : EditBaseController<ReportImportViewModel, SBR_REPORT_IMPORT, IReportImport>
    {
        public ReportImportController()
            : this(new ReportImportService())
        {

        }
        public ReportImportController(ReportImportService service)
            : base(service)
        {

        }

        public override string AddNewForm
        {
            get { return "ReportImportAddNew"; }
        }

        public override string ControllerName
        {
            get{return "ReportImport"; }
        }

        public override string DeleteForm
        {
            get { return "_ReportImportDelete"; }
        }

        public override string DisplayForm
        {
            get { return "_ReportImportList"; }
        }

        public override string EditForm
        {
            get { return "_ReportImportEdit"; }
        }

        public override string FormName
        {
            get { return "表冊匯入格式設定"; }
        }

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