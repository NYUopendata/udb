using IP_Web.Domain.Service.Report;
using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.ReportVerification;
using IP_Web.Service.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using Infrastructure.Helper.Result.Interface;
using Infrastructure.Helper.Result;
using IP_Web.Domain.ReportVerification.Interface;
using System.Web;

namespace IP_Web.Service.ReportVerification
{
    public class QaOpenDataStatFormAuditService : ServiceBase<QaOpenDataStatFormAuditViewModel, QA_OPENDATA_STAT_AUDIT_FORM, QaOpenDataStatAuditForm, QA_OPENDATA_STAT_AUDIT_FORM_LOG>, IQaOpenDataStatFormAuditService
    {
        private int _UndoReportListCount { get; set; }
        public int UndoReportListCount => _UndoReportListCount;

        private readonly IQaOpenDataStatAuditResult _auditResult;

        //public QaOpenDataStatFormAuditService()
        //    : this(new QaOpenDataStatAuditForm(), new QaOpenDataStatFormLog())
        //{
        //}

        public QaOpenDataStatFormAuditService(IQaOpenDataStatAuditForm obj, IQaOpenDataStatFormLog log, IQaOpenDataStatAuditResult auditResult)
            : base(obj, log)
        {
            _auditResult = auditResult;
        }

        public override IResult Validation(QaOpenDataStatFormAuditViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<QaOpenDataStatFormAuditViewModel> ReadData(Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM, bool>> whereCondition = null)
        {
            List<QaOpenDataStatFormAuditViewModel> resultTable;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var testQuery = db.QA_OPENDATA_STAT_AUDIT_FORM_VIEW.Select(x =>
                         new QaOpenDataStatFormAuditViewModel()
                         {
                             RPT_SEQ = x.RPT_SEQ,
                             QA_OPENDATA_STAT_KEY = x.QA_OPENDATA_STAT_KEY,
                             QA_OPENDATA_STAT_SERIAL_KEY = x.QA_OPENDATA_STAT_SERIAL_KEY,
                             PERIOD_KEY = x.PERIOD_KEY,
                             YEAR = x.YEAR,
                             SEMESTER = x.SEMESTER,
                             SECTION = x.SECTION,
                             USER_KEY = x.USER_KEY,
                             FORM_KEY = x.REPORT_DISPLAY_KEY,
                             REPORT_ID = x.REPORT_ID,
                             UNIVERSITY_ID=x.ORGAN_ID,
                             REPORT_SEQ = x.REPORT_SEQ,
                             CHECK_STATUS=x.CHECK_STATUS,
                             GROUP_SEQ = x.GROUP_SEQ,
                             REPORT_NAME = x.REPORT_NAME,
                             ACTIVE = x.ACTIVE,
                         }).AsNoTracking();

                //var query = (from QaForm in db.QA_OPENDATA_STAT_AUDIT_FORM
                //             join tblPeriod in db.SYS_B_PERIOD on QaForm.PERIOD_KEY equals tblPeriod.PERIOD_KEY
                //             join tblReportDisplay in db.SBR_REPORT_DISPLAY on QaForm.FORM_KEY equals tblReportDisplay.REPORT_DISPLAY_KEY
                //             join tblReportGroup in db.SBR_REPORT_GROUP on tblReportDisplay.REPORT_GROUP_KEY equals tblReportGroup.REPORT_GROUP_KEY
                //             join tblReportOperator in db.SBR_REPORT_OPERATOR on tblReportDisplay.REPORT_DISPLAY_KEY equals tblReportOperator.REPORT_DISPLAY_KEY
                //             join tblUserGroupMatch in db.SYS_B_USER_GROUP_MATCH on tblReportOperator.OPERATOR_KEY equals tblUserGroupMatch.USER_GROUP_KEY
                //             join tblUser in db.SYS_B_USER on tblUserGroupMatch.USER_KEY equals tblUser.USER_KEY
                //             where QaForm.ACTIVE.Equals("Y") && tblReportOperator.OPERATOR_STATUS.Equals("DataIdentifier") && QaForm.CHECK_STATUS.Equals("Processing")
                //             select new QaOpenDataStatFormAuditViewModel()
                //             {
                //                 RPT_SEQ = QaForm.RPT_SEQ,
                //                 QA_OPENDATA_STAT_KEY = QaForm.QA_OPENDATA_STAT_KEY,
                //                 QA_OPENDATA_STAT_SERIAL_KEY = QaForm.QA_OPENDATA_STAT_SERIAL_KEY,
                //                 PERIOD_KEY = QaForm.PERIOD_KEY,
                //                 YEAR = tblPeriod.YEAR,
                //                 SEMESTER = tblPeriod.SEMESTER,
                //                 SECTION = QaForm.SECTION,
                //                 USER_KEY = tblUser.USER_KEY,
                //                 FORM_KEY = tblReportDisplay.REPORT_DISPLAY_KEY,
                //                 REPORT_ID = tblReportDisplay.REPORT_ID,
                //                 REPORT_SEQ = tblReportDisplay.REPORT_SEQ,
                //                 GROUP_SEQ = tblReportGroup.GROUP_SEQ,
                //                 REPORT_NAME = tblReportDisplay.REPORT_NAME,
                //                 //ReportContact = db.SBR_REPORT_DISPLAY_CONTACT.Where(x => x.REPORT_DISPLAY_KEY.Equals(tblReportDisplay.REPORT_DISPLAY_KEY)).ToList(),
                //                 //AuditResult = db.QA_OPENDATA_STAT_AUDIT_RESULT.Join(db.SYS_B_USER
                //                 //, c => c.TRX_USER_KEY,//主表要join的值
                //                 //s => s.USER_KEY,//次表要join的值
                //                 //(c, s) => new AuditResult // (c,s)代表將資料集合起來
                //                 //{
                //                 //    QaOpenDataStatReportKey = c.QA_OPENDATA_STAT_KEY,
                //                 //    UserName = s.USER_NAME,
                //                 //    UniversityId = s.ORGAN_ID,
                //                 //    UniversityName = s.ORGAN_NAME,
                //                 //    ErrorId = c.ERROR_ID,
                //                 //    Comment = c.COMMENT
                //                 //}).Where(x => x.QaOpenDataStatReportKey.Equals(QaForm.QA_OPENDATA_STAT_KEY) && x.UniversityId.Equals(tblUser.ORGAN_ID)).ToList(),
                //                 ACTIVE = QaForm.ACTIVE,
                //             }).AsNoTracking();

                resultTable = testQuery.OrderBy(x => x.GROUP_SEQ).ThenBy(x => x.REPORT_SEQ).ToList();
                db.Dispose();
            }
            return resultTable;
        }

        public override IEnumerable<QaOpenDataStatFormAuditViewModel> GetAll()
        {
            return ReadData().Where(x => x.ACTIVE.Equals("Y"));
        }

        public override IEnumerable<QaOpenDataStatFormAuditViewModel> GetAll(Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override QaOpenDataStatFormAuditViewModel GetSingle(string pk)
        {
            string userName = HttpContext.Current.User.Identity.Name;
            string userKey = string.Empty;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                userKey = db.SYS_B_USER.Where(x => x.USER_NAME.Equals(userName)).FirstOrDefault().USER_KEY;
            }
            QaOpenDataStatFormAuditViewModel model = this.GetAll().Where(x => x.USER_KEY.Equals(userKey) && x.QA_OPENDATA_STAT_KEY.Equals(pk)).FirstOrDefault();
            return model;
        }

        public string CreateUndoReportContent(string UnitId)
        {
            List<string> UndoReportList = new List<string>();
            string userKey = GetAll().Where(x => x.UNIVERSITY_ID == UnitId).FirstOrDefault().USER_KEY;
            IEnumerable<QaOpenDataStatFormAuditViewModel> ReportList = GetProcessingAuditForm(userKey);
            ReportList = ReportList.Where(x => x.AuditResult.Count().Equals(0)&& x.SECTION=="First").ToList();
            _UndoReportListCount = ReportList.Count();
            string reportListContent = "";
            if (_UndoReportListCount > 0)
            {
                reportListContent = ReportList.Select(x => x.REPORT_NAME).Aggregate((current, next) => $"<tr><td>{current}</td></tr>" + $"<tr><td>{next}</td></tr>").Trim();
            }
            
            return $"<table><tbody>{reportListContent}</tbody></table>";
        }

        public List<QaOpenDataStatFormAuditViewModel> GetProcessingAuditForm(string UserKey)
        {
            IEnumerable<QA_OPENDATA_STAT_AUDIT_RESULT> auditResult;
            IEnumerable<SBR_REPORT_DISPLAY_CONTACT> reportContact;
            IEnumerable<SBRD_UNIVERSITY_MTL> universityMtl;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                auditResult = db.QA_OPENDATA_STAT_AUDIT_RESULT.ToList();
                reportContact = db.SBR_REPORT_DISPLAY_CONTACT.ToList();
                universityMtl = db.SBRD_UNIVERSITY_MTL.Where(x=>x.UNIVERSITY_STATE=="Current").ToList();
            }
            List<QaOpenDataStatFormAuditViewModel> Result = ReadData().Where(x => x.USER_KEY.Equals(UserKey)).ToList();
            foreach (var item in Result)
            {
                item.ReportContact = reportContact.Where(x => x.REPORT_DISPLAY_KEY.Equals(item.FORM_KEY)).ToList();
                item.AuditResult = auditResult.Where(x => x.QA_OPENDATA_STAT_KEY.Equals(item.QA_OPENDATA_STAT_KEY) && x.TRX_USER_KEY.Equals(UserKey)).Select(x => new AuditResult
                {
                    UniversityId= item.UNIVERSITY_ID,
                    UniversityName= universityMtl.Where(university=> university.STAT_UNIVERSITY_ID== item.UNIVERSITY_ID).FirstOrDefault().UNIVERSITY_CHT_NAME,
                    QaOpenDataStatReportKey = x.QA_OPENDATA_STAT_KEY,
                    ErrorId = x.ERROR_ID,
                    Comment = x.COMMENT
                }).ToList();
            }
            return Result;
        }
    }
}