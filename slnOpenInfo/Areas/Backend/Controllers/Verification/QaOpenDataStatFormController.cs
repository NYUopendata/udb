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
using OpenData.Controllers.ReportBase;
using OpenData.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using GemBox.Spreadsheet;
using System.IO;

namespace OpenData.Areas.Backend.Controllers.Verification
{
    public class QaOpenDataStatFormController : MasterBaseController<QaOpenDataStatFormAuditViewModel, QA_OPENDATA_STAT_AUDIT_FORM, IQaOpenDataStatAuditForm>
    {
        public QaOpenDataStatFormController()
     : this(new QaOpenDataStatFormAuditService())
        {
        }

        public QaOpenDataStatFormController(QaOpenDataStatFormAuditService service)
            : base(service)
        {
        }

        public override string AddNewForm
        {
            get { return "QaOpenDataStatFormAddNew"; }
        }

        public override string ControllerName
        {
            get { return "QaOpenDataStatForm"; }
        }

        public override string DeleteForm
        {
            get { return "QaOpenDataStatFormDelete"; }
        }

        public override string DisplayForm
        {
            get { return "_QaOpenDataStatFormList"; }
        }

        public override string EditForm
        {
            get { return "QaOpenDataStatFormEdit"; }
        }

        public override string FormName
        {
            get
            {
                return "資訊公開數據檢核作業";
            }
        }

        public override string FilterForm => throw new NotImplementedException();

        public override string RptType => throw new NotImplementedException();

        public override bool IsDetialEditForm
        {
            get { return false; }
        }

        public override Result AfterConfirm(QaOpenDataStatFormAuditViewModel obj, FormMode mode)
        {
            Result AfterConfirmResult = new Result();
            switch (mode)
            {
                case FormMode.AddNew:
                    break;

                case FormMode.Modify:
                    obj.CHECK_STATUS = "Y";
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

            var comboReport = ContextManager.GetObjectSet(new SBR_REPORT_DISPLAY(), ContextManager.DataAccessIP)
            .Where(x => x.ACTIVE.Equals("Y"))
           .Select(x => new
           {
               RPT_SEQ = x.RPT_SEQ
           ,
               FORM_KEY = x.REPORT_DISPLAY_KEY
           ,
               FORM_NAME = x.REPORT_NAME
           })
           .OrderBy(x => x.RPT_SEQ).AsNoTracking().ToList();
            ViewBag.ComboReport = new SelectList(comboReport, "FORM_KEY", "FORM_NAME");
            if (BeforeAddorUpdateResult.InnerResults.Count == 0)
                BeforeAddorUpdateResult.Success = true;
            return BeforeAddorUpdateResult;
        }

        public override Result Initial(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            IQaOpenDataStatFormAuditService qaService = base.Service as IQaOpenDataStatFormAuditService;
            if (User.IsUniversity())
            {
                string UniversityKey = User.GetUserGroupUniversity();
                FormModel.DataList = Service.GetAll().Where(x => x.OPENDATA_UNIVERSITY_KEY.Equals(UniversityKey)).AsPagination(base.PageIndex, base.PageSize);
            }
            else
            {
                FormModel.DataList = qaService.GetMangerData(x => x.ACTIVE.Equals("Y")).AsPagination(base.PageIndex, base.PageSize);
            }

            if (InitialResult.InnerResults.Count == 0)
                InitialResult.Success = true;
            ViewData["FinishStatus"] = InitialResult.Success;
            return InitialResult;
        }

        public ActionResult Preview(FormDataRequest Parameter)
        {
            Result InitialResult = new Result();
            List<QaOpenDataStatFormAuditViewModel> previewList;
            if (User.IsUniversity())
            {
                Stopwatch s = new Stopwatch();
                //開始計時
                s.Start();
                string UniversityKey = User.GetUserGroupUniversity();
                //停止計時
                s.Stop();
                var e = string.Format("{0} It takes {1}", User.GetUserGroupUniversity().GetType().ToString(), s.Elapsed.ToString());
                Trace.WriteLine(e);
                s.Reset();
                s.Start();
                previewList = QaOpenDataStatFormAuditStaticService.ReadData().Where(x => x.OPENDATA_UNIVERSITY_KEY.Equals(UniversityKey)).ToList();
                s.Stop();
                var a = string.Format("{0} It takes {1}", QaOpenDataStatFormAuditStaticService.ReadData().GetType().ToString(), s.Elapsed.ToString());
                Trace.WriteLine(a);
                s.Reset();
                s.Start();
                QaOpenDataStatFormCurrentStatusViewModel CurrentStatus = QaOpenDataStatFormAuditStaticService.QaOpenDataStatFormCurrentStatusByUniversity(x => x.UNIVERSITY_KEY.Equals(UniversityKey));
                s.Stop();
                var c = string.Format("{0} It takes {1}", "QaOpenDataStatFormCurrentStatusByUniversity", s.Elapsed.ToString());
                Trace.WriteLine(c);
                s.Reset();
                //previewList = Service.GetAll().Where(x => x.OPENDATA_UNIVERSITY_KEY.Equals(UniversityKey)).ToList();

                if (CurrentStatus.Status.Equals("N"))
                {
                    result.Success = false;
                    result.Title = "系統訊息";
                    result.Level = ResultLevel.Warning;
                    result.InnerResults.Add(new Result { Level = ResultLevel.Warning, Messages = "資訊公開數據檢核作業尚未完成。" });
                    result.InnerResults.Add(new Result { Level = ResultLevel.Warning, Messages = string.Format("已完成{0}張，{1}張尚未完成。", CurrentStatus.FinishCount, CurrentStatus.UndoneCount) });
                    result.InnerResults.Add(new Result { Level = ResultLevel.Info, Messages = "請完成後再點選檢核表預覽。" });
                    result.InnerResults.Add(new Result { Level = ResultLevel.Info, Messages = "列印檔案且核章後上傳系統。" });
                    return PartialView("_MessageBox", result);
                }
            }
            else
            {
                IQaOpenDataStatFormAuditService qaService = base.Service as IQaOpenDataStatFormAuditService;
                previewList = qaService.GetMangerData(x => x.ACTIVE.Equals("Y"));
            }
            return View("_QaOpenDataStatFormPreview", previewList);
        }
    }
}