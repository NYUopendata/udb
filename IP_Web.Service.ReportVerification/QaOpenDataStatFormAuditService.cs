using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.ReportVerification;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.ReportBase.ViewModel;
using IP_Web.Service.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportVerification
{
    public class QaOpenDataStatFormAuditService : ServiceBase<QaOpenDataStatFormAuditViewModel, QA_OPENDATA_STAT_AUDIT_FORM, QaOpenDataStatAuditForm, QA_OPENDATA_STAT_AUDIT_FORM_LOG>, IQaOpenDataStatFormAuditService
    {
        private int _UndoReportListCount { get; set; }
        public int UndoReportListCount => _UndoReportListCount;

        public QaOpenDataStatFormAuditService()
            : this(new QaOpenDataStatAuditForm(), new QaOpenDataStatFormLog())
        {
        }

        public QaOpenDataStatFormAuditService(QaOpenDataStatAuditForm obj, QaOpenDataStatFormLog log)
            : base(obj, log)
        { }

        public override IResult Validation(QaOpenDataStatFormAuditViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<QaOpenDataStatFormAuditViewModel> ReadData(Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM, bool>> whereCondition)
        {
            List<QaOpenDataStatFormAuditViewModel> resultTable;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from QaForm in db.QA_OPENDATA_STAT_AUDIT_FORM.Where(whereCondition)
                             join tblPeriod in db.SYS_B_PERIOD on QaForm.PERIOD_KEY equals tblPeriod.PERIOD_KEY
                             join tblReportDisplay in db.SBR_REPORT_DISPLAY on QaForm.FORM_KEY equals tblReportDisplay.REPORT_DISPLAY_KEY
                             join tblReportGroup in db.SBR_REPORT_GROUP on tblReportDisplay.REPORT_GROUP_KEY equals tblReportGroup.REPORT_GROUP_KEY
                             join tblReportOperator in db.SBR_REPORT_OPERATOR on tblReportDisplay.REPORT_DISPLAY_KEY equals tblReportOperator.REPORT_DISPLAY_KEY
                             join tblUserGroupMatch in db.SYS_B_USER_GROUP_MATCH on tblReportOperator.OPERATOR_KEY equals tblUserGroupMatch.USER_GROUP_KEY
                             join tblUser in db.SYS_B_USER on tblUserGroupMatch.USER_KEY equals tblUser.USER_KEY
                             join tblUniversityMtl in db.SBRD_UNIVERSITY_MTL on tblUser.ORGAN_ID equals tblUniversityMtl.STAT_UNIVERSITY_ID
                             where QaForm.ACTIVE.Equals("Y") && tblReportOperator.OPERATOR_STATUS.Equals("DataIdentifier") && tblUniversityMtl.UNIVERSITY_STATE.Equals("Current")
                             //&& QaForm.SECTION.Equals("First")
                             select new QaOpenDataStatFormAuditViewModel()
                             {
                                 RPT_SEQ = QaForm.RPT_SEQ,
                                 QA_OPENDATA_STAT_KEY = QaForm.QA_OPENDATA_STAT_KEY,
                                 QA_OPENDATA_STAT_SERIAL_KEY = QaForm.QA_OPENDATA_STAT_SERIAL_KEY,
                                 PERIOD_KEY = QaForm.PERIOD_KEY,
                                 YEAR = tblPeriod.YEAR,
                                 SEMESTER = tblPeriod.SEMESTER,
                                 SECTION = QaForm.SECTION,
                                 OPENDATA_UNIVERSITY_KEY = tblUniversityMtl.UNIVERSITY_KEY,
                                 UNIVERSITY_TYPE = tblUniversityMtl.UNIVERSITY_TYPE,
                                 UNIVERSITY_ID = tblUniversityMtl.STAT_UNIVERSITY_ID,
                                 UNIVERSITY_NAME = tblUniversityMtl.UNIVERSITY_CHT_NAME,
                                 FORM_KEY = tblReportDisplay.REPORT_DISPLAY_KEY,
                                 REPORT_ID = tblReportDisplay.REPORT_ID,
                                 REPORT_SEQ = tblReportDisplay.REPORT_SEQ,
                                 GROUP_SEQ = tblReportGroup.GROUP_SEQ,
                                 REPORT_NAME = tblReportDisplay.REPORT_NAME,
                                 ReportContact = db.SBR_REPORT_DISPLAY_CONTACT.Where(x => x.REPORT_DISPLAY_KEY.Equals(tblReportDisplay.REPORT_DISPLAY_KEY)).ToList(),
                                 AuditResult = db.QA_OPENDATA_STAT_AUDIT_RESULT.Join(db.SYS_B_USER
                                 , c => c.TRX_USER_KEY,//主表要join的值
                                 s => s.USER_KEY,//次表要join的值
                                 (c, s) => new AuditResult // (c,s)代表將資料集合起來
                                 {
                                     QaOpenDataStatReportKey = c.QA_OPENDATA_STAT_KEY,
                                     UserName = s.USER_NAME,
                                     UniversityId = s.ORGAN_ID,
                                     UniversityName = s.ORGAN_NAME,
                                     ErrorId = c.ERROR_ID,
                                     Comment = c.COMMENT
                                 }).Where(x => x.QaOpenDataStatReportKey.Equals(QaForm.QA_OPENDATA_STAT_KEY) && x.UniversityId.Equals(tblUniversityMtl.STAT_UNIVERSITY_ID)).ToList(),
                                 ACTIVE = QaForm.ACTIVE,
                             }).AsNoTracking();
                resultTable = query.OrderBy(x => x.GROUP_SEQ).ThenBy(x => x.REPORT_SEQ).ToList();
                //resultTable = query.Where(x => x.UNIVERSITY_ID.Equals("0047")).ToList();
                db.Dispose();
            }
            return resultTable;
        }

        public override List<QaOpenDataStatFormAuditViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<QaOpenDataStatFormAuditViewModel> GetAll(Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override QaOpenDataStatFormAuditViewModel GetSingle(string pk)
        {
            QaOpenDataStatFormAuditViewModel model = this.GetAll(x => x.QA_OPENDATA_STAT_KEY.Equals(pk)).FirstOrDefault();
            return model;
        }

        public List<QaOpenDataStatFormAuditViewModel> GetMangerData(Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM, bool>> whereCondition)
        {
            List<QaOpenDataStatFormAuditViewModel> resultTable;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from QaForm in db.QA_OPENDATA_STAT_AUDIT_FORM.Where(whereCondition)
                             join tblPeriod in db.SYS_B_PERIOD on QaForm.PERIOD_KEY equals tblPeriod.PERIOD_KEY
                             join tblReportDisplay in db.SBR_REPORT_DISPLAY on QaForm.FORM_KEY equals tblReportDisplay.REPORT_DISPLAY_KEY
                             join tblReportGroup in db.SBR_REPORT_GROUP on tblReportDisplay.REPORT_GROUP_KEY equals tblReportGroup.REPORT_GROUP_KEY
                             join tblReportOperator in db.SBR_REPORT_OPERATOR on tblReportDisplay.REPORT_DISPLAY_KEY equals tblReportOperator.REPORT_DISPLAY_KEY
                             join tblUserGroupMatch in db.SYS_B_USER_GROUP_MATCH on tblReportOperator.OPERATOR_KEY equals tblUserGroupMatch.USER_GROUP_KEY
                             join tblUser in db.SYS_B_USER on tblUserGroupMatch.USER_KEY equals tblUser.USER_KEY
                             orderby tblReportGroup.GROUP_SEQ, tblReportDisplay.REPORT_SEQ
                             select new
                             {
                                 QaForm.RPT_SEQ,
                                 QaForm.QA_OPENDATA_STAT_KEY,
                                 QaForm.QA_OPENDATA_STAT_SERIAL_KEY,
                                 QaForm.PERIOD_KEY,
                                 tblPeriod.YEAR,
                                 tblPeriod.SEMESTER,
                                 QaForm.SECTION,
                                 tblReportDisplay.REPORT_DISPLAY_KEY,
                                 tblReportDisplay.REPORT_ID,
                                 tblReportDisplay.REPORT_SEQ,
                                 tblReportGroup.GROUP_SEQ,
                                 tblReportDisplay.REPORT_NAME,
                                 tblUser.USER_KEY,
                                 QaForm.CHECK_STATUS,
                                 QaForm.COMMENT,
                                 QaForm.ACTIVE,
                             } into viewColumns
                             select new QaOpenDataStatFormAuditViewModel()
                             {
                                 RPT_SEQ = viewColumns.RPT_SEQ,
                                 QA_OPENDATA_STAT_KEY = viewColumns.QA_OPENDATA_STAT_KEY,
                                 QA_OPENDATA_STAT_SERIAL_KEY = viewColumns.QA_OPENDATA_STAT_SERIAL_KEY,
                                 PERIOD_KEY = viewColumns.PERIOD_KEY,
                                 YEAR = viewColumns.YEAR,
                                 SEMESTER = viewColumns.SEMESTER,
                                 SECTION = viewColumns.SECTION,
                                 FORM_KEY = viewColumns.REPORT_DISPLAY_KEY,
                                 REPORT_ID = viewColumns.REPORT_ID,
                                 USER_KEY = viewColumns.USER_KEY,
                                 REPORT_SEQ = viewColumns.REPORT_SEQ,
                                 GROUP_SEQ = viewColumns.GROUP_SEQ,
                                 REPORT_NAME = viewColumns.REPORT_NAME,
                                 ReportContact = db.SBR_REPORT_DISPLAY_CONTACT.Where(x => x.REPORT_DISPLAY_KEY.Equals(viewColumns.REPORT_DISPLAY_KEY)).ToList(),
                                 CHECK_STATUS = viewColumns.CHECK_STATUS,
                                 COMMENT = viewColumns.COMMENT,
                                 ACTIVE = viewColumns.ACTIVE,
                             }).AsNoTracking();
                resultTable = query.OrderBy(x => x.GROUP_SEQ).ThenBy(x => x.REPORT_SEQ).ToList();
                db.Dispose();
            }
            return resultTable;
        }

        public string CreateUndoReportContent(string UnitId)
        {
            List<string> UndoReportList = new List<string>();
            List<QaOpenDataStatFormAuditViewModel> ReportList = GetAll(x => x.SECTION.Equals("First"));
            ReportList = ReportList.Where(x => x.UNIVERSITY_ID.Equals(UnitId)).Where(x => x.AuditResult.Count().Equals(0)).ToList();
            _UndoReportListCount = ReportList.Count();
            foreach (QaOpenDataStatFormAuditViewModel UndoReport in ReportList)
            {
                UndoReportList.Add($"<tr><td>{UndoReport.REPORT_NAME}</td></tr>");
            }
            return $"<table><tbody>{string.Join("", UndoReportList.ToArray())}</tbody></table>";
        }
    }

    public partial class QaOpenDataStatFormAuditStaticService
    {
        private static IQaOpenDataStatFormAuditService _QaOpenDataStatFormAuditService { get; set; }

        public IQaOpenDataStatFormAuditService QaOpenDataStatFormAuditService
        {
            get
            {
                if (QaOpenDataStatFormAuditService == null)
                {
                    _QaOpenDataStatFormAuditService = new QaOpenDataStatFormAuditService();
                }
                return _QaOpenDataStatFormAuditService;
            }
        }

        public static bool UniversityOpenDataQaCurrentStatus(string universityKey)
        {
            return QaOpenDataStatFormCurrentStatusByUniversity(x => x.UNIVERSITY_KEY.Equals(universityKey)).Status == "Y" ? true : false;
        }

        public static QaOpenDataStatFormCurrentStatusViewModel QaOpenDataStatFormCurrentStatusByUniversity(Expression<Func<QA_OPENDATA_STAT_FORM_CURRENT_STATUS, bool>> whereCondition)
        {
            QaOpenDataStatFormCurrentStatusViewModel Result = QaOpenDataStatFormCurrentStatusDataList(whereCondition).FirstOrDefault();
            return Result;
        }

        public static List<QaOpenDataStatFormCurrentStatusViewModel> QaOpenDataStatFormCurrentStatusDataList(Expression<Func<QA_OPENDATA_STAT_FORM_CURRENT_STATUS, bool>> whereCondition)
        {
            List<QaOpenDataStatFormCurrentStatusViewModel> ResultList;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var finishStatus = db.QA_OPENDATA_STAT_FORM_CURRENT_STATUS.Where(whereCondition)
                    .Select(x => new QaOpenDataStatFormCurrentStatusViewModel
                    {
                        UniverstiyKey = x.UNIVERSITY_KEY
                    ,
                        UniverstiyID = x.STAT_UNIVERSITY_ID
                    ,
                        UniverstiyName = x.UNIVERSITY_CHT_NAME
                    ,
                        Status = x.STATUS
                    ,
                        FinishCount = x.FINISH_COUNT.Value
                    ,
                        UndoneCount = x.UNDONE_COUNT.Value
                    })
                    .AsNoTracking().ToList();
                ResultList = finishStatus;
            }
            return ResultList;
        }

        public static List<QaOpenDataStatFormAuditViewModel> ReadData()
        {
            List<QaOpenDataStatFormAuditViewModel> resultTable = QaOpenDataStatFormAuditStaticService.ReadData(x => x.ACTIVE.Equals("Y"));
            return resultTable;
        }

        public static List<QaOpenDataStatFormAuditViewModel> ReadData(Expression<Func<QA_OPENDATA_STAT_AUDIT_FORM, bool>> whereCondition)
        {
            List<QaOpenDataStatFormAuditViewModel> resultTable;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from QaForm in db.QA_OPENDATA_STAT_AUDIT_FORM.Where(whereCondition)
                             join tblPeriod in db.SYS_B_PERIOD on QaForm.PERIOD_KEY equals tblPeriod.PERIOD_KEY
                             join tblReportDisplay in db.SBR_REPORT_DISPLAY on QaForm.FORM_KEY equals tblReportDisplay.REPORT_DISPLAY_KEY
                             join tblReportGroup in db.SBR_REPORT_GROUP on tblReportDisplay.REPORT_GROUP_KEY equals tblReportGroup.REPORT_GROUP_KEY
                             join tblReportOperator in db.SBR_REPORT_OPERATOR on tblReportDisplay.REPORT_DISPLAY_KEY equals tblReportOperator.REPORT_DISPLAY_KEY
                             join tblUserGroupMatch in db.SYS_B_USER_GROUP_MATCH on tblReportOperator.OPERATOR_KEY equals tblUserGroupMatch.USER_GROUP_KEY
                             join tblUser in db.SYS_B_USER on tblUserGroupMatch.USER_KEY equals tblUser.USER_KEY
                             join tblUniversityMtl in db.SBRD_UNIVERSITY_MTL on tblUser.ORGAN_ID equals tblUniversityMtl.STAT_UNIVERSITY_ID
                             where QaForm.ACTIVE.Equals("Y") && tblReportOperator.OPERATOR_STATUS.Equals("DataIdentifier") && tblUniversityMtl.UNIVERSITY_STATE.Equals("Current")
                             select new QaOpenDataStatFormAuditViewModel()
                             {
                                 RPT_SEQ = QaForm.RPT_SEQ,
                                 QA_OPENDATA_STAT_KEY = QaForm.QA_OPENDATA_STAT_KEY,
                                 QA_OPENDATA_STAT_SERIAL_KEY = QaForm.QA_OPENDATA_STAT_SERIAL_KEY,
                                 PERIOD_KEY = QaForm.PERIOD_KEY,
                                 YEAR = tblPeriod.YEAR,
                                 SEMESTER = tblPeriod.SEMESTER,
                                 SECTION = QaForm.SECTION,
                                 OPENDATA_UNIVERSITY_KEY = tblUniversityMtl.UNIVERSITY_KEY,
                                 UNIVERSITY_TYPE = tblUniversityMtl.UNIVERSITY_TYPE,
                                 UNIVERSITY_ID = tblUniversityMtl.STAT_UNIVERSITY_ID,
                                 UNIVERSITY_NAME = tblUniversityMtl.UNIVERSITY_CHT_NAME,
                                 FORM_KEY = tblReportDisplay.REPORT_DISPLAY_KEY,
                                 REPORT_ID = tblReportDisplay.REPORT_ID,
                                 REPORT_SEQ = tblReportDisplay.REPORT_SEQ,
                                 GROUP_SEQ = tblReportGroup.GROUP_SEQ,
                                 REPORT_NAME = tblReportDisplay.REPORT_NAME,
                                 ReportContact = db.SBR_REPORT_DISPLAY_CONTACT.Where(x => x.REPORT_DISPLAY_KEY.Equals(tblReportDisplay.REPORT_DISPLAY_KEY)).ToList(),
                                 AuditResult = db.QA_OPENDATA_STAT_AUDIT_RESULT.Join(db.SYS_B_USER,
    c => c.TRX_USER_KEY,//主表要join的值
    s => s.USER_KEY,//次表要join的值
    (c, s) => new AuditResult // (c,s)代表將資料集合起來
    {
        QaOpenDataStatReportKey = c.QA_OPENDATA_STAT_KEY,
        UserName = s.USER_NAME,
        UniversityId = s.ORGAN_ID,
        UniversityName = s.ORGAN_NAME,
        ErrorId = c.ERROR_ID,
        Comment = c.COMMENT
    }).Where(x => x.QaOpenDataStatReportKey.Equals(QaForm.QA_OPENDATA_STAT_KEY) && x.UniversityId.Equals(tblUniversityMtl.STAT_UNIVERSITY_ID)).ToList(),
                                 ACTIVE = QaForm.ACTIVE,
                             }).AsNoTracking();
                resultTable = query.OrderBy(x => x.GROUP_SEQ).ThenBy(x => x.REPORT_SEQ).ToList();
                //resultTable = query.Where(x => x.UNIVERSITY_ID.Equals("0047")).ToList();
                db.Dispose();
            }
            return resultTable;
        }
    }
}