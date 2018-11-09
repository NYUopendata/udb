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
    public class QaOpendataStatAuditSignatureService : ServiceBase<QaOpendataStatAuditSignatureViewModel, QA_OPENDATA_STAT_AUDIT_SIGNATURE, QaOpendataStatAuditSignature, QA_OPENDATA_STAT_AUDIT_SIGNATURE_LOG>, IQaOpendataStatAuditSignatureService
    {
        public QaOpendataStatAuditSignatureService()
            : this(new QaOpendataStatAuditSignature(), new QaOpendataStatAuditSignatureLog())
        {

        }
        public QaOpendataStatAuditSignatureService(QaOpendataStatAuditSignature obj, QaOpendataStatAuditSignatureLog log)
            : base(obj, log)
        { }

        public override IResult Validation(QaOpendataStatAuditSignatureViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
        private List<QaOpendataStatAuditSignatureViewModel> ReadData(Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE, bool>> whereCondition)
        {
            List<QaOpendataStatAuditSignatureViewModel> resultTable;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {

                //var query = (from QaForm in db.QA_OPENDATA_STAT_AUDIT_FORM.Where(whereCondition)
                //             join tblPeriod in db.SYS_B_PERIOD on QaForm.PERIOD_KEY equals tblPeriod.PERIOD_KEY


                var query = (from QaSignature in db.QA_OPENDATA_STAT_AUDIT_SIGNATURE.Where(whereCondition)
                                 //join U in db.SYS_B_UNIVERSITY on QaForm.UNIVERSITY_KEY equals U.UNIVERSITY_KEY
                                 //join UniversityMtl in db.SBRD_UNIVERSITY_MTL on U.UNIVERSITY_ID equals UniversityMtl.STAT_UNIVERSITY_ID
                             join UniversityMtl in db.SBRD_UNIVERSITY_MTL on QaSignature.UNIVERSITY_KEY equals UniversityMtl.UNIVERSITY_KEY
                             join Period in db.SYS_B_PERIOD on QaSignature.PERIOD_KEY equals Period.PERIOD_KEY
                             where UniversityMtl.ACTIVE.Equals("Y") && QaSignature.ACTIVE.Equals("Y") && UniversityMtl.UNIVERSITY_STATE.Equals("Current")
                             orderby UniversityMtl.STAT_UNIVERSITY_ID
                             select new QaOpendataStatAuditSignatureViewModel()
                             {
                                 RPT_SEQ = QaSignature.RPT_SEQ,
                                 AUDIT_SIGNATURE_KEY = QaSignature.AUDIT_SIGNATURE_KEY,
                                 AUDIT_SIGNATURE_SERIAL_KEY = QaSignature.AUDIT_SIGNATURE_SERIAL_KEY,
                                 PERIOD_KEY = QaSignature.PERIOD_KEY,
                                 YEAR = Period.YEAR,
                                 SEMESTER=Period.SEMESTER,
                                 OPENDATA_UNIVERSITY_KEY = UniversityMtl.UNIVERSITY_KEY,
                                 UNIVERSITY_KEY = QaSignature.UNIVERSITY_KEY,
                                 UNIVERSITY_ID = UniversityMtl.STAT_UNIVERSITY_ID,
                                 UNIVERSITY_NAME = UniversityMtl.UNIVERSITY_CHT_NAME,
                                 HAVE_FILE = QaSignature.HAVE_FILE,
                                 COMMENT = QaSignature.COMMENT,
                                 ACTIVE = QaSignature.ACTIVE,
                             }).AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }
            return resultTable;
        }

        public override List<QaOpendataStatAuditSignatureViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<QaOpendataStatAuditSignatureViewModel> GetAll(Expression<Func<QA_OPENDATA_STAT_AUDIT_SIGNATURE, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override QaOpendataStatAuditSignatureViewModel GetSingle(string pk)
        {
            QaOpendataStatAuditSignatureViewModel model = this.GetAll(x => x.AUDIT_SIGNATURE_KEY.Equals(pk)).FirstOrDefault();
            return model;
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
