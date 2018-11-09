using IP_Web.DataAccess.IP;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.ReportVerification;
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
    public class QaOpenDataStatAuditResultService : ServiceBase<QaOpenDataStatAuditResultViewModel, QA_OPENDATA_STAT_AUDIT_RESULT, QaOpenDataStatAuditResult, QA_OPENDATA_STAT_AUDIT_RESULT_LOG>, IQaOpenDataStatAuditResultService
    {
        public QaOpenDataStatAuditResultService()
            : this(new QaOpenDataStatAuditResult(), new QaOpenDataStatAuditResultLog())
        {
        }

        public QaOpenDataStatAuditResultService(QaOpenDataStatAuditResult obj, QaOpenDataStatAuditResultLog log)
            : base(obj, log)
        { }

        public override IResult Validation(QaOpenDataStatAuditResultViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<QaOpenDataStatAuditResultViewModel> ReadData(Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT, bool>> whereCondition)
        {
            List<QaOpenDataStatAuditResultViewModel> resultTable;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from tblQaResult in db.QA_OPENDATA_STAT_AUDIT_RESULT.Where(whereCondition)
                                 //join ce in db.SSYS_COMBOBOX_LIST.Where(x => x.ACTIVE.Equals("Y") && x.DATA_TYPE.Equals("SKILL_ERROR_CODE")) on QA.ERROR_ID equals ce.DATA_ID
                             join u in db.SYS_B_USER on tblQaResult.TRX_USER_KEY equals u.USER_KEY
                             where tblQaResult.ACTIVE.Equals("Y") && u.ACTIVE.Equals("Y")
                             select new
                             {
                                 tblQaResult.RPT_SEQ,
                                 tblQaResult.AUDIT_RESULT_KEY,
                                 tblQaResult.AUDIT_RESULT_SERIAL_KEY,
                                 tblQaResult.QA_OPENDATA_STAT_KEY,
                                 tblQaResult.ERROR_ID,
                                 tblQaResult.COMMENT,
                                 tblQaResult.ACTIVE,
                                 tblQaResult.TRX_DATE,
                                 u.USER_KEY,
                                 u.USER_NAME,
                             } into viewColumns
                             select new QaOpenDataStatAuditResultViewModel()
                             {
                                 RPT_SEQ = viewColumns.RPT_SEQ,
                                 AUDIT_RESULT_KEY = viewColumns.AUDIT_RESULT_KEY,
                                 AUDIT_RESULT_SERIAL_KEY = viewColumns.AUDIT_RESULT_SERIAL_KEY,
                                 QA_OPENDATA_STAT_KEY = viewColumns.QA_OPENDATA_STAT_KEY,
                                 ERROR_ID = viewColumns.ERROR_ID,
                                 COMMENT = viewColumns.COMMENT,
                                 ACTIVE = viewColumns.ACTIVE,
                                 TRX_DATE = viewColumns.TRX_DATE,
                                 TRX_USER_KEY = viewColumns.USER_KEY,
                                 TRX_USER_NAME = viewColumns.USER_NAME,
                             }).AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }
            return resultTable;
        }

        public override List<QaOpenDataStatAuditResultViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<QaOpenDataStatAuditResultViewModel> GetAll(Expression<Func<QA_OPENDATA_STAT_AUDIT_RESULT, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override QaOpenDataStatAuditResultViewModel GetSingle(string pk)
        {
            QaOpenDataStatAuditResultViewModel model = this.GetAll(x => x.AUDIT_RESULT_KEY.Equals(pk)).FirstOrDefault();
            return model;
        }

        public bool HasSameData(QaOpenDataStatAuditResultViewModel entity)
        {
            return GetAll(x => x.UNIVERSITY_KEY.Equals(entity.UNIVERSITY_KEY) && x.QA_OPENDATA_STAT_KEY.Equals(entity.QA_OPENDATA_STAT_KEY)).Count() > 0 ? true : false;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}
	}
}