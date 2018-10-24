using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.ReportVerification;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.ReportVerification;
using IP_Web.Service.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;
using IP_Web.Service.System.Interface;
using OpenData.Controllers.ReportBase;
using OpenData.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using System.Web.Mvc;

namespace OpenData.Areas.Backend.Controllers.Verification
{
    [Authorize]
    public class QaOpenDataStatAuditResultController : DetailBaseController<QaOpenDataStatAuditResultViewModel, QA_OPENDATA_STAT_AUDIT_RESULT, QaOpenDataStatAuditResult>
    {
        public override string AddNewForm
        {
            get
            {
                return "_QaOpenDataStatAuditResultAddNew";
            }
        }

        public override string ControllerName
        {
            get
            {
                return "QaOpenDataStatAuditResult";
            }
        }

        public override string DeleteForm
        {
            get
            {
                return "_QaOpenDataStatAuditResultDelete";
            }
        }

        public override string DisplayForm
        {
            get
            {
                return "_QaOpenDataStatAuditResultList";
            }
        }

        public override string EditForm
        {
            get
            {
                return "_QaOpenDataStatAuditResultEdit";
            }
        }

        public override string FormName
        {
            get
            {
                return "資訊公開數據檢核結果";
            }
        }

        public override bool IsDetialEditForm
        {
            get
            {
                return true;
            }
        }

        public override string MasterControllerName
        {
            get
            {
                return "QaOpenDataStatForm";
            }
        }

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

        public override string ReturnUrl
        {
            get { return Url.Action("Index", MasterControllerName, new { PageSize = 10, PageNumber = 1 }); }
        }

        public QaOpenDataStatAuditResultController()
            : this(new QaOpenDataStatAuditResultService(), new QaOpenDataStatAuditResult())
        {
        }

        public QaOpenDataStatAuditResultController(QaOpenDataStatAuditResultService service, QaOpenDataStatAuditResult entity)
            : base(service, entity)
        {
        }

        protected override IResult ServiceAddNewCommit(QaOpenDataStatAuditResultViewModel obj)
        {
            IResult addRestult = this.result;
            addRestult.InnerResults.Add(Service.Add(SetSystemValue(obj, FormMode.AddNew)));
            if (User.IsUniversity())
            {
                string UniversityKey = User.GetUserGroupUniversity();
                if (QaOpenDataStatFormAuditStaticService.UniversityOpenDataQaCurrentStatus(UniversityKey))
                {
                    base.RedirectToMasterForm = true;
                    addRestult.Title = "系統訊息";
                    addRestult.Level = ResultLevel.Warning;
                    addRestult.InnerResults.Add(new Result { Level = ResultLevel.Success, Messages = "資訊公開數據檢核作業完成。" });
                    addRestult.InnerResults.Add(new Result { Level = ResultLevel.Info, Messages = "請完成後再點選檢核表預覽。" });
                    addRestult.InnerResults.Add(new Result { Level = ResultLevel.Info, Messages = "列印檔案且核章後上傳系統。" });
                }
            }
            return addRestult;
        }

        public override Result AfterConfirm(QaOpenDataStatAuditResultViewModel obj, FormMode mode)
        {
            Result AfterConfirmResult = new Result();
            switch (mode)
            {
                case FormMode.AddNew:
                    if (User.IsUniversity())
                        obj.UNIVERSITY_KEY = User.GetUserGroupUniversity();
                    IQaOpenDataStatAuditResultService IAuditResult = Service as IQaOpenDataStatAuditResultService;
                    if (IAuditResult.HasSameData(obj))
                    {
                        AfterConfirmResult.Title = "系統訊息";
                        AfterConfirmResult.Level = ResultLevel.Warning;
                        AfterConfirmResult.InnerResults.Add(new Result { Level = ResultLevel.Warning, Messages = "已有相同資料，僅提供填寫一筆檢核資料" });
                    }
                    break;

                case FormMode.Modify:
                    break;

                case FormMode.Delete:
                    break;
            }
            ///Check
            if (AfterConfirmResult.InnerResults.Count == 0)
                AfterConfirmResult.Success = true;
            return AfterConfirmResult;
        }

        public override Result BeforeAddorUpdate(FormDataRequest Parameter)
        {
            Result BeforeAddorUpdateResult = new Result();
            ///Check
            FormModel.Entity = new QaOpenDataStatAuditResultViewModel();
            FormModel.Entity.QA_OPENDATA_STAT_KEY = Parameter.MasterPrimaryKey;
            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
            return BeforeAddorUpdateResult;
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            if (RouteData.Values.ContainsKey("PrimaryKey"))
                ViewData["PrimaryKey"] = RouteData.Values["PrimaryKey"];
            else
            {
                if (Request.QueryString.AllKeys.Contains("PrimaryKey"))
                    ViewData["PrimaryKey"] = Request.QueryString["PrimaryKey"];
            }
            if (User.IsUniversity())
            {
                string userKey = User.GetUserKey();
                FormModel.DataList = Service.GetAll(x => x.QA_OPENDATA_STAT_KEY.Equals(Parameter.MasterPrimaryKey) && x.TRX_USER_KEY.Equals(userKey)).AsPagination(1);
            }

            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

        public override string GetMasterKey(QaOpenDataStatAuditResultViewModel obj)
        {
            return obj.QA_OPENDATA_STAT_KEY;
        }

        public override Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT, bool>> MasterFieldExpression(string value)
        {
            return x => x.QA_OPENDATA_STAT_KEY == value;
        }
    }
}