using IP_Web.DataAccess.IP;
using IP_Web.Service.System.ViewModel;
using IP_Web.Domain.System;
using OpenData.Controllers.ReportBase;
using System;
using System.Linq;
using System.Web.Mvc;
using IP_Web.Service.System;
using IP_Web.ReportBase.DataRequest;
using System.Linq.Expressions;
using IP_Web.Service.ReportVerification;
using IP_Web.Service.ReportVerification.ViewModel;
using OpenData.Models;
using OpenData.Areas.Backend.Models;
using IP_Web.Domain.Helper.Result;
using IP_Web.Domain.Helper.Result.Interface;
using IP_Web.ReportBase;
using IP_Web.Service.System.Interface;
using IP_Web.Domain.System.Interface;

namespace OpenData.Areas.Backend.Controllers.System
{
    [Authorize]
    public class SysFileController : DetailBaseController<SysFileViewModel, SYS_B_FILE, ISysFile>
    {
        public SysFileController(ISysFileService sysFileService) : base(sysFileService)
        {
            this.FormName = "檔案上傳清單";
            this.ControllerName = "SysFile";
            this.DisplayForm = "_SysFileList";
            this.FilterForm = "";
            this.RptType = "";
        }

        public override string AddNewForm => "_SysFileNew";
        public override string DeleteForm => "_SysFileDelete";
        public override string EditForm => "_SysFileEdit";
        public override bool IsDetialEditForm => true;
        public override string MasterControllerName => "ComboBoxType";

        public override string ReturnUrl => throw new NotImplementedException();

        protected override IResult ServiceDeleteCommit(SysFileViewModel obj)
        {
            IResult result = new Result();
            SysFileViewModel objFile = Service.GetSingle(x => x.FILE_KEY.Equals(obj.FILE_KEY));
            string filePath = objFile.FILE_PATH;
            string materDataKey = obj.DATA_KEY;
            if (FileOperation.FileDelete(objFile.FILE_PATH))
            {
                result.InnerResults.Add(Service.Delete(obj));
                if (Service.GetAll(x => x.DATA_KEY.Equals(materDataKey)).Count() == 0)
                {
                    QaOpendataStatAuditSignatureService QaOpendataStatAuditSignature = new QaOpendataStatAuditSignatureService();
                    QaOpendataStatAuditSignatureViewModel objQaOpendataStatAuditSignature = QaOpendataStatAuditSignature.GetSingle(x => x.AUDIT_SIGNATURE_KEY.Equals(obj.DATA_KEY));
                    objQaOpendataStatAuditSignature.AUDIT_SIGNATURE_SERIAL_KEY += 1;
                    objQaOpendataStatAuditSignature.HAVE_FILE = "N";
                    objQaOpendataStatAuditSignature.TRX_MODE = "Modify";
                    objQaOpendataStatAuditSignature.TRX_USER_KEY = HttpContext.User.GetUserKey();
                    objQaOpendataStatAuditSignature.LOCAL_HOST_IP = Request.UserHostAddress;
                    objQaOpendataStatAuditSignature.LOCAL_HOST_NAME = Request.Url.Host;
                    result.InnerResults.Add(QaOpendataStatAuditSignature.Update(objQaOpendataStatAuditSignature));
                }
            }
            return result;
        }

        public override Result AfterConfirm(SysFileViewModel obj, FormMode mode)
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
            FormModel.Entity = new SysFileViewModel();
            FormModel.Entity.DATA_KEY = Parameter.PrimaryKey;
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
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            return InitialResult;
        }

        public override string GetMasterKey(SysFileViewModel obj)
        {
            return obj.DATA_KEY;
        }

        public override Expression<Func<SYS_B_FILE, bool>> MasterFieldExpression(string value)
        {
            return x => x.DATA_KEY == value;
        }
    }
}