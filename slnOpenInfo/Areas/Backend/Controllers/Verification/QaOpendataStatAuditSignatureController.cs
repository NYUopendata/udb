using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;
using IP_Web.Service.System.Interface;
using IP_Web.Service.System.ViewModel;
using OpenData.Controllers.ReportBase;
using OpenData.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Infrastructure.UI.Pagination;
using Infrastructure.WebExtension.Form;
using Infrastructure.Helper.Result;
using OpenData.ActionFilter;

namespace OpenData.Areas.Backend.Controllers.Verification
{
    [Authorize]
    [ActionTimeAttribute]
    public class QaOpendataStatAuditSignatureController : MasterBaseController<QaOpendataStatAuditSignatureViewModel, QA_OPENDATA_STAT_AUDIT_SIGNATURE, IQaOpendataStatAuditSignature>
    {
        private readonly IQaOpenDataCurrentStatusService _qaOpenDataCurrentStatusService;
        private readonly IQaOpendataStatAuditSignatureService _qaOpendataStatAuditSignatureService;
        private readonly IUniversityMtlService _universityMtlService;
        private readonly ISysFileService _sysFileService;

        public QaOpendataStatAuditSignatureController(
            IQaOpendataStatAuditSignatureService qaOpendataStatAuditSignatureService
            , IQaOpenDataCurrentStatusService qaOpenDataCurrentStatusService
             , IUniversityMtlService universityMtlService
            , ISysFileService sysFileService

            )
            : base(qaOpendataStatAuditSignatureService)
        {
            _qaOpendataStatAuditSignatureService = qaOpendataStatAuditSignatureService;
            _sysFileService = sysFileService;
            _universityMtlService = universityMtlService;
            _qaOpenDataCurrentStatusService = qaOpenDataCurrentStatusService;
            FormModel.FormName = "資訊公開數據核章簽名檔上傳";
            FormModel.ControllerName = "QaOpendataStatAuditSignature";
            FormModel.DisplayForm = "_QaOpendataStatAuditSignatureList";
            FormModel.FilterForm = "";
            FormModel.RptType = "Verification";
        }

        public override string AddNewForm => "QaOpendataStatAuditSignatureAddNew";

        public override string DeleteForm => "QaOpendataStatAuditSignatureDelete";

        public override string EditForm => "QaOpendataStatAuditSignatureEdit";

        public override bool IsDetialEditForm => true;

        [HttpPost]
        public ActionResult FileUpload()
        {
            try
            {
                string FileName = string.Empty;
                string PrimaryKey = Request.Form["PrimaryKey"];
                HttpFileCollectionBase files = Request.Files;
                for (int i = 0; i < files.Count; i++)
                {
                    HttpPostedFileBase CurrentFile = files[i];
                    string CurrentFilePath;
                    // Checking for Internet Explorer
                    if (Request.Browser.Browser.ToUpper() == "IE" || Request.Browser.Browser.ToUpper() == "INTERNETEXPLORER")
                    {
                        string[] testfiles = CurrentFile.FileName.Split(new char[] { '\\' });
                        FileName = testfiles[testfiles.Length - 1];
                    }
                    else
                    {
                        FileName = CurrentFile.FileName;
                    }
                    if (_sysFileService.GetAll(x => x.FILE_NAME.Equals(FileName)&& x.DATA_KEY== PrimaryKey).ToList().Count() > 0)
                        return Json(new { Success = false, message = "檔案列表中已有相同的檔名" }, JsonRequestBehavior.AllowGet);
                    if (_sysFileService.GetAll(x => x.DATA_KEY.Equals(PrimaryKey)).ToList().Count().Equals(3))
                        return Json(new { Success = false, message = "上傳檔案僅限3個，請刪除檔案後再上傳" }, JsonRequestBehavior.AllowGet);
                    if (CurrentFile.ContentLength > 2097152)
                        return Json(new { Success = false, message = "上傳檔案容量限制2MB以內" }, JsonRequestBehavior.AllowGet);
                    if (2097152 - _sysFileService.GetAll(x => x.DATA_KEY.Equals(PrimaryKey)).ToList().Sum(x => x.FILE_SIZE) < 0)
                        return Json(new { Success = false, message = "上傳檔案容量限制2MB以內" }, JsonRequestBehavior.AllowGet);
                    QaOpendataStatAuditSignatureViewModel objQaOpendataStatAuditSignature = _qaOpendataStatAuditSignatureService.GetAll(x => x.AUDIT_SIGNATURE_KEY.Equals(PrimaryKey)).FirstOrDefault();
                    string period = $"{ objQaOpendataStatAuditSignature.YEAR}{objQaOpendataStatAuditSignature.SEMESTER.ToString().PadLeft(2, '0')}";
                    string universityDirectoryName = $"{objQaOpendataStatAuditSignature.UNIVERSITY_ID}-{objQaOpendataStatAuditSignature.UNIVERSITY_NAME}";
                    string universityType = $"{objQaOpendataStatAuditSignature.UNIVERSITY_TYPE}";
                    if (universityType.Equals("Tech"))
                        universityType = "技職";
                    if (universityType.Equals("Reg")||universityType.Equals("Rel"))
                        universityType = "高教";
                    string uploadFilePath = Path.Combine(Server.MapPath($"~/Uploads/{period}/{universityType}/{universityDirectoryName}"));

                    if (Directory.Exists(uploadFilePath))
                    {
                        //資料夾存在
                        CurrentFilePath = Path.Combine(uploadFilePath, FileName);
                        CurrentFile.SaveAs(CurrentFilePath);
                    }
                    else
                    {
                        //新增資料夾
                        Directory.CreateDirectory(uploadFilePath);
                        CurrentFilePath = Path.Combine(uploadFilePath, FileName);
                        CurrentFile.SaveAs(CurrentFilePath);
                    }
                    AddNewFile(_sysFileService, _qaOpendataStatAuditSignatureService, objQaOpendataStatAuditSignature, FileName, CurrentFilePath);
                }
                return Json(new { Success = true, message = $"{FileName}已上傳成功"}, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { Success = false, message = $"{ex.InnerException}；{ex.Message }", JsonRequestBehavior.AllowGet });
            }

            //if (file!=null)
            //{
            //    if (file.ContentLength > 0)
            //    {
            //    var fileName = Path.GetFileName(file.FileName);
            //    var path = Path.Combine(Server.MapPath("~/FileUploads"), fileName);
            //    file.SaveAs(path);
            //    }
            //}
            //return RedirectToAction("Upload");
        }

        public void AddNewFile(ISysFileService SysFile
            , IQaOpendataStatAuditSignatureService QaOpendataStatAuditSignature
            , QaOpendataStatAuditSignatureViewModel objQaOpendataStatAuditSignature
            , string FileName, string FileNamePath)
        {
            objQaOpendataStatAuditSignature.AUDIT_SIGNATURE_SERIAL_KEY += 1;
            objQaOpendataStatAuditSignature.HAVE_FILE = "Y";
            objQaOpendataStatAuditSignature.TRX_MODE = "Modify";
            objQaOpendataStatAuditSignature.TRX_DATE = ISysSeqService.GetSysDateTime();
            objQaOpendataStatAuditSignature.TRX_USER_KEY = HttpContext.User.GetUserKey();
            objQaOpendataStatAuditSignature.LOCAL_HOST_IP = Request.UserHostAddress;
            objQaOpendataStatAuditSignature.LOCAL_HOST_NAME = Request.Url.Host;
            result.InnerResults.Add(QaOpendataStatAuditSignature.Update(objQaOpendataStatAuditSignature));

            SysFileViewModel FileModel = new SysFileViewModel();
            FileModel.FILE_KEY = ISysSeqService.GetsysKey("SEQ_RPT");
            FileModel.FILE_SERIAL_KEY = 1;
            FileModel.DATA_KEY = objQaOpendataStatAuditSignature.AUDIT_SIGNATURE_KEY;
            FileModel.FILE_ID = $"{FileModel.FILE_KEY}-SignatureFile";
            FileModel.FILE_NAME = FileName;
            FileModel.FILE_PATH = FileNamePath;
            FileModel.ACTIVE = "Y";
            FileModel.TRX_DATE = ISysSeqService.GetSysDateTime();
            FileModel.TRX_MODE = "AddNew";
            FileModel.TRX_USER_KEY = HttpContext.User.GetUserKey();
            FileModel.TRX_USER_SERIAL_KEY = 1;
            FileModel.LOCAL_HOST_IP = Request.UserHostAddress;
            FileModel.LOCAL_HOST_NAME = Request.Url.Host;
            result.InnerResults.Add(SysFile.Add(FileModel));
            //return Json(new { Success = true, Page = 1 });
        }

        public override Result AfterConfirm(QaOpendataStatAuditSignatureViewModel obj, FormMode mode)
        {
            Result AfterConfirmResult = new Result();

            ///Check
            switch (mode)
            {
                case FormMode.AddNew:
                    obj.ENTITY_STATUS = "Processing";
                    break;

                case FormMode.Modify:
                    break;
            }

            if (AfterConfirmResult.InnerResults.Count == 0)
                AfterConfirmResult.Success = true;
            return AfterConfirmResult;
        }

        public override Result BeforeAddorUpdate(FormDataRequest Parameter)
        {
            Result BeforeAddorUpdateResult = new Result();
            ///Check
            if(User.IsUniversity())
            {
                BeforeAddorUpdateResult = CheckFinishStatus();
                if (!BeforeAddorUpdateResult.Success)
                    return BeforeAddorUpdateResult;
            }

            var comboPeriod = ContextManager.GetObjectSet(new SYS_B_PERIOD(), ContextManager.DataAccessIP)
           .Where(x => x.ACTIVE.Equals("Y", StringComparison.InvariantCulture))
          .Select(x => new { x.RPT_SEQ, x.PERIOD_KEY, PERIOD_NAME = x.YEAR + "-" + x.SEMESTER })
          .OrderBy(x => x.RPT_SEQ).AsNoTracking().ToList();
            ViewBag.ComboPeriod = new SelectList(comboPeriod, "PERIOD_KEY", "PERIOD_NAME");

            List<string> SelectedUniversityList = ContextManager.GetObjectSet(new QA_OPENDATA_STAT_AUDIT_SIGNATURE(), ContextManager.DataAccessIP)
                .Where(x => x.ACTIVE.Equals("Y",StringComparison.InvariantCulture) && x.ENTITY_STATUS.Equals("Processing", StringComparison.InvariantCulture))
                .Select(x => x.UNIVERSITY_KEY).ToList();
            var UnSelectedUniversityList = _universityMtlService.GetCurrentUniversityList().Where(x => !SelectedUniversityList.Contains(x.UNIVERSITY_KEY));
            ViewBag.comboUniversity = new SelectList(UnSelectedUniversityList, "UNIVERSITY_KEY", "UNIVERSITY_CHT_NAME");

            return BeforeAddorUpdateResult;
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            if (User.IsUniversity())
            {
                string UniversityKey = User.GetUserGroupUniversity();
                FormModel.DataList = Service.GetAll().Where(x => x.OPENDATA_UNIVERSITY_KEY==UniversityKey).Where(x=>x.ENTITY_STATUS== "Processing").AsPagination(base.PageIndex);
            }
            else
            {
                FormModel.DataList = Service.GetAll(x => x.ACTIVE=="Y").Where(x => x.ENTITY_STATUS == "Processing").AsPagination(base.PageIndex);
            }
            InitialResult = CheckFinishStatus();
            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            ViewData["FinishStatus"] = InitialResult.Success;
            return InitialResult;
        }

        public Result CheckFinishStatus()
        {
            Result result = new Result();
            if (User.IsUniversity())
            {
                string UniversityKey = User.GetUserGroupUniversity();
                result = _qaOpenDataCurrentStatusService.GetUniversityAuditCurrentStatus(UniversityKey);
            }
            return result;
        }
    }
}