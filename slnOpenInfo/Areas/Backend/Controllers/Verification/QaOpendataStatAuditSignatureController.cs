using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.Extension.Pagination;
using IP_Web.ReportBase;
using IP_Web.ReportBase.DataRequest;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.ReportVerification;
using IP_Web.Service.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;
using IP_Web.Service.System;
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

namespace OpenData.Areas.Backend.Controllers.Verification
{
    [Authorize]
    public class QaOpendataStatAuditSignatureController : MasterBaseController<QaOpendataStatAuditSignatureViewModel, QA_OPENDATA_STAT_AUDIT_SIGNATURE, IQaOpendataStatAuditSignature>
    {
        public QaOpendataStatAuditSignatureController()
            : this(new QaOpendataStatAuditSignatureService())
        {
        }

        public QaOpendataStatAuditSignatureController(QaOpendataStatAuditSignatureService service)
            : base(service)
        {
        }

        public override string AddNewForm
        {
            get { return "QaOpendataStatAuditSignatureAddNew"; }
        }

        public override string ControllerName
        {
            get { return "QaOpendataStatAuditSignature"; }
        }

        public override string DeleteForm
        {
            get { return "QaOpendataStatAuditSignatureDelete"; }
        }

        public override string DisplayForm
        {
            get { return "_QaOpendataStatAuditSignatureList"; }
        }

        public override string EditForm
        {
            get { return "QaOpendataStatAuditSignatureEdit"; }
        }

        public override bool IsDetialEditForm
        {
            get
            {
                return true;
            }
        }

        public override string FormName
        {
            get { return "資訊公開數據核章簽名檔上傳"; }
        }

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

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
                    SysFileService SysFile = new SysFileService();
                    if (SysFile.GetAll(x => x.FILE_NAME.Equals(FileName)).ToList().Count() > 0)
                        return Json(new { Success = false, message = "檔案列表中已有相同的檔名" }, JsonRequestBehavior.AllowGet);
                    if (SysFile.GetAll(x => x.DATA_KEY.Equals(PrimaryKey)).ToList().Count().Equals(3))
                        return Json(new { Success = false, message = "上傳檔案僅限3個，請刪除檔案後再上傳" }, JsonRequestBehavior.AllowGet);
                    if (CurrentFile.ContentLength > 2097152)
                        return Json(new { Success = false, message = "上傳檔案容量限制2MB以內" }, JsonRequestBehavior.AllowGet);
                    if (2097152 - SysFile.GetAll(x => x.DATA_KEY.Equals(PrimaryKey)).ToList().Sum(x => x.FILE_SIZE) < 0)
                        return Json(new { Success = false, message = "上傳檔案容量限制2MB以內" }, JsonRequestBehavior.AllowGet);
                    QaOpendataStatAuditSignatureService QaOpendataStatAuditSignature = new QaOpendataStatAuditSignatureService();
                    QaOpendataStatAuditSignatureViewModel objQaOpendataStatAuditSignature = QaOpendataStatAuditSignature.GetAll(x => x.AUDIT_SIGNATURE_KEY.Equals(PrimaryKey)).FirstOrDefault();
                    string period = string.Format("{0}{1}", objQaOpendataStatAuditSignature.YEAR, objQaOpendataStatAuditSignature.SEMESTER.ToString().PadLeft(2, '0'));
                    string universityDirectoryName = string.Format("{0}-{1}", objQaOpendataStatAuditSignature.UNIVERSITY_ID, objQaOpendataStatAuditSignature.UNIVERSITY_NAME);
                    string uploadFilePath = Path.Combine(Server.MapPath(string.Format("~/Uploads/{0}/{1}", period, universityDirectoryName)));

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
                    AddNewFile(SysFile, QaOpendataStatAuditSignature, objQaOpendataStatAuditSignature, FileName, CurrentFilePath);
                }
                return Json(new { Success = true, message = string.Format("{0}已上傳成功", FileName) }, JsonRequestBehavior.AllowGet);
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

        public void AddNewFile(SysFileService SysFile
            , QaOpendataStatAuditSignatureService QaOpendataStatAuditSignature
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
            FileModel.FILE_ID = string.Format("{0}-SignatureFile", FileModel.FILE_KEY);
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
            BeforeAddorUpdateResult = CheckFinishStatus();

            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
            else
                return BeforeAddorUpdateResult;

            var comboPeriod = ContextManager.GetObjectSet(new SYS_B_PERIOD(), ContextManager.DataAccessIP)
           .Where(x => x.ACTIVE.Equals("Y"))
          .Select(x => new
          {
              RPT_SEQ = x.RPT_SEQ
          ,
              PERIOD_KEY = x.PERIOD_KEY
          ,
              PERIOD_NAME = x.YEAR + "-" + x.SEMESTER
          })
          .OrderBy(x => x.RPT_SEQ).AsNoTracking().ToList();
            ViewBag.ComboPeriod = new SelectList(comboPeriod, "PERIOD_KEY", "PERIOD_NAME");

            List<string> selectedUniversity = ContextManager.GetObjectSet(new QA_OPENDATA_STAT_AUDIT_SIGNATURE(), ContextManager.DataAccessIP)
                .Where(x => x.ACTIVE.Equals("Y"))
                .Select(x => x.UNIVERSITY_KEY).ToList();
            //List<string> a = selectedUniversity;
            var comboUniversity = ContextManager.GetObjectSet(new IP_Web.DataAccess.IP.SBRD_UNIVERSITY_MTL(), ContextManager.DataAccessIP)
            .Where(x => x.ACTIVE.Equals("Y") && x.UNIVERSITY_STATE.Equals("Current") && !selectedUniversity.Contains(x.UNIVERSITY_KEY))
           .Select(x => new
           {
               STAT_UNIVERSITY_ID = x.STAT_UNIVERSITY_ID,
               UNIVERSITY_KEY = x.UNIVERSITY_KEY,
               UNIVERSITY_NAME = x.UNIVERSITY_CHT_NAME
           })
           .OrderBy(x => x.STAT_UNIVERSITY_ID).AsNoTracking().ToList();
            ViewBag.comboUniversity = new SelectList(comboUniversity, "UNIVERSITY_KEY", "UNIVERSITY_NAME");

            return BeforeAddorUpdateResult;
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            if (User.IsUniversity())
            {
                string UniversityKey = User.GetUserGroupUniversity();
                FormModel.DataList = Service.GetAll().Where(x => x.OPENDATA_UNIVERSITY_KEY.Equals(UniversityKey)).AsPagination(base.PageIndex);
            }
            else
            {
                FormModel.DataList = Service.GetAll(x => x.ACTIVE.Equals("Y")).AsPagination(base.PageIndex);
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
                QaOpenDataStatFormCurrentStatusViewModel CurrentStatus = QaOpenDataStatFormAuditStaticService.QaOpenDataStatFormCurrentStatusByUniversity(x => x.UNIVERSITY_KEY.Equals(UniversityKey));
                if (!CurrentStatus.Status.Equals("Y"))
                {
                    result.Success = false;
                    result.Title = "系統訊息";
                    result.Level = ResultLevel.Warning;
                    result.InnerResults.Add(new Result { Level = ResultLevel.Warning, Messages = "資訊公開數據檢核作業尚未完成。" });
                    result.InnerResults.Add(new Result { Level = ResultLevel.Warning, Messages = string.Format("已完成{0}張，{1}張尚未完成。", CurrentStatus.FinishCount, CurrentStatus.UndoneCount) });
                    result.InnerResults.Add(new Result { Level = ResultLevel.Info, Messages = "請完成後再點選檢核表預覽。" });
                    result.InnerResults.Add(new Result { Level = ResultLevel.Info, Messages = "列印檔案且核章後上傳系統。" });
                }
            }
            return result;
        }
    }
}