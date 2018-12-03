using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.DataAccess.Repository.Interface;
using IP_Web.Domain.ReportVerification;
using IP_Web.Domain.System;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseModel;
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
    public class QaOpenDataStatAuditNotifyService : ServiceBase<QaOpenDataStatAuditNotifyViewModel
        , QA_OPENDATA_STAT_AUDIT_NOTIFY, QaOpenDataStatAuditNotify, QA_OPENDATA_STAT_AUDIT_NOTIFY_LOG>, IQaOpenDataStatAuditNotifyService
    {
        public QaOpenDataStatAuditNotifyService()

            : this(new QaOpenDataStatAuditNotify(), new QaOpenDataStatAuditNotifyLog())
        {
        }

        public QaOpenDataStatAuditNotifyService(QaOpenDataStatAuditNotify obj, QaOpenDataStatAuditNotifyLog log)
            : base(obj, log)
        { }

        public override IResult Validation(QaOpenDataStatAuditNotifyViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        public override List<QaOpenDataStatAuditNotifyViewModel> GetAll(Expression<Func<QA_OPENDATA_STAT_AUDIT_NOTIFY, bool>> whereCondition)
        {
            List<QaOpenDataStatAuditNotifyViewModel> resultTable;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from Notify in db.QA_OPENDATA_STAT_AUDIT_NOTIFY.Where(whereCondition)
                             join Period in db.SYS_B_PERIOD on Notify.PERIOD_KEY equals Period.PERIOD_KEY
                             join UniversityList in db.SBRD_UNIVERSITY_MTL on Notify.UNIVERSTIY_KEY equals UniversityList.UNIVERSITY_KEY
                             where Notify.ACTIVE.Equals("Y")
                             select new QaOpenDataStatAuditNotifyViewModel()
                             {
                                 RPT_SEQ = Notify.RPT_SEQ,
                                 AUDIT_NOTIFY_KEY = Notify.AUDIT_NOTIFY_KEY,
                                 AUDIT_NOTIFY_SERIAL_KEY = Notify.AUDIT_NOTIFY_SERIAL_KEY,
                                 PERIOD_KEY = Notify.PERIOD_KEY,
                                 YEAR = Period.YEAR,
                                 SEMESTER = Period.SEMESTER,
                                 SECTION = Notify.SECTION,
                                 UNIVERSTIY_KEY = UniversityList.UNIVERSITY_KEY,
                                 UNIVERSITY_ID = UniversityList.STAT_UNIVERSITY_ID,
                                 UNIVERSITY_NAME = UniversityList.UNIVERSITY_CHT_NAME,
                                 ITEM_TYPE = Notify.ITEM_TYPE,
                                 NOTIFY_COUNT = Notify.NOTIFY_COUNT,
                                 COMMENT = Notify.COMMENT,
                             }).AsNoTracking();
                resultTable = query.AsParallel().ToList();
            }
            return resultTable;
        }
    }
}