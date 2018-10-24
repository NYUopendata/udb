using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportBase.Interface;
using IP_Web.Service.ReportBase;
using IP_Web.Service.ReportBase.ViewModel;
using IP_Web.Service.System;
using IP_Web.Service.System.Interface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Reflection;
using System.Web;
using System.Web.Mvc;
using IP_Web.Service.Base.BaseInterface;
using IP_Web.Domain.ReportBase;
using System.Net;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.BaseInterface;
using IP_Web.Extension.Pagination;
using OpenData.Controllers.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase;
using IP_Web.ReportBase.ExecuteResult;

namespace OpenData.Areas.Backend.Controllers.ReportBaseSet
{
    [Authorize]
    public class ReportGroupController : EditBaseController<ReportGroupViewModel, SBR_REPORT_GROUP, IReportGroup>
    {
        public override string ControllerName
        {
            get
            {
                return "ReportGroup";
            }
        }
        public override string FormName
        {
            get
            {
                return "表冊群組設定";
            }
        }
        public override string DisplayForm
        {
            get
            {
                return "_ReportGroupList";
            }
        }
        public override string AddNewForm
        {
            get
            {
                return "ReportGroupAddNew";
            }
        }
        public override string EditForm
        {
            get
            {
                return "_ReportGroupEdit";
            }
        }
        public override string DeleteForm
        {
            get
            {
                return "_ReportGroupDelete";
            }
        }

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

        public ReportGroupController()
            : this(new RptGeoupService())
        {

        }
        public ReportGroupController(RptGeoupService service)
            : base(service)
        {

        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            ///Check
            ///
            if(InitialResult.InnerResults.Count==0)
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

        public override Result AfterConfirm( ReportGroupViewModel obj, FormMode mode)
        {
            Result AfterConfirmResult = new Result();
            ///Check
            if (AfterConfirmResult.InnerResults.Count == 0)
                AfterConfirmResult.Success = true;
            return AfterConfirmResult;
        }
    }
}