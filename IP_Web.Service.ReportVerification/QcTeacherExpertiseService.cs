using IP_Web.DataAccess.IP;
using IP_Web.Domain.ReportVerification.Interface;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.ReportVerification.Interface;
using IP_Web.Service.ReportVerification.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IP_Web.DataAccess.Repository.DbContextFactory;
using System.Data.Entity;
using System.Linq.Expressions;
using IP_Web.Service.Base;
using IP_Web.ReportBase.ExecuteResult;

namespace IP_Web.Service.ReportVerification
{
    public class QcTeacherExpertiseService : ServiceBase<QcTeacherExpertiseViewModel, QC_TEACHER_EXPERTISE, QcTeacherExpertise, QC_TEACHER_EXPERTISE_LOG>, IQcTeacherExpertiseService
    {
        public QcTeacherExpertiseService()
            : this(new QcTeacherExpertise(), new QcTeacherExpertiseLog())
        {

        }
        public QcTeacherExpertiseService(QcTeacherExpertise obj, QcTeacherExpertiseLog log)
            : base(obj, log)
        { }

        public override IResult Validation(QcTeacherExpertiseViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }
        private List<QcTeacherExpertiseViewModel> ReadData(Expression<Func<QC_TEACHER_EXPERTISE, bool>> whereCondition)
        {
            List<QcTeacherExpertiseViewModel> resultTable;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from Qct in db.QC_TEACHER_EXPERTISE.Where(whereCondition)
                             join U in db.SYS_B_UNIVERSITY on Qct.UNIVERSITY_KEY equals U.UNIVERSITY_KEY
                             join T in db.SYS_B_TEACHER on Qct.TEACHER_KEY equals T.TEACHER_KEY
                             where U.ACTIVE.Equals("N") && Qct.CHECK_STATUS.Equals("N")
                             && T.ACTIVE.Equals("N") && T.TEACHER_TYPE.Equals("Teacher")
                             orderby U.UNIVERSITY_ID, Qct.UNIT_NAME
                             select new QcTeacherExpertiseViewModel()
                             {
                                 RPT_SEQ = Qct.RPT_SEQ,
                                 ID = Qct.RPT_SEQ,
                                 QC_TEACHER_KEY = Qct.QC_TEACHER_KEY,
                                 QC_TEACHER_SERIAL_KEY = Qct.QC_TEACHER_SERIAL_KEY,
                                 PERIOD_KEY = Qct.PERIOD_KEY,
                                 UNIVERSITY_KEY = Qct.UNIVERSITY_KEY,
                                 UNIVERSITY_ID = U.UNIVERSITY_ID,
                                 UNIVERSITY_NAME = U.UNIVERSITY_NAME,
                                 UNIT_NAME = Qct.UNIT_NAME,
                                 TEACHER_KEY = Qct.TEACHER_KEY,
                                 TEACHER_NAME = T.TEACHER_NAME,
                                 EXPERTISE = T.EXPERTISE,
                                 HIS_EXPERTISE = Qct.HIS_EXPERTISE,
                                 CHECK_STATUS = Qct.CHECK_STATUS
                             }).Concat(
                             from Qct in db.QC_TEACHER_EXPERTISE.Where(whereCondition)
                             from tw in db.SYS_B_TEACHER_WRONG.Where(x => x.TEACHER_WRONG_KEY.Equals(Qct.TEACHER_KEY)).DefaultIfEmpty()
                             join U in db.SYS_B_UNIVERSITY on Qct.UNIVERSITY_KEY equals U.UNIVERSITY_KEY
                             join T in db.SYS_B_TEACHER_WRONG on Qct.TEACHER_KEY equals T.TEACHER_WRONG_KEY
                             where U.ACTIVE.Equals("N") && Qct.CHECK_STATUS.Equals("N") && T.ACTIVE.Equals("Y") && T.TEACHER_TYPE.Equals("Teacher")
                             orderby U.UNIVERSITY_ID, Qct.UNIT_NAME
                             select new QcTeacherExpertiseViewModel()
                             {
                                 RPT_SEQ = Qct.RPT_SEQ,
                                 ID = Qct.RPT_SEQ,
                                 QC_TEACHER_KEY = Qct.QC_TEACHER_KEY,
                                 QC_TEACHER_SERIAL_KEY = Qct.QC_TEACHER_SERIAL_KEY,
                                 PERIOD_KEY = Qct.PERIOD_KEY,
                                 UNIVERSITY_KEY = Qct.UNIVERSITY_KEY,
                                 UNIVERSITY_ID = U.UNIVERSITY_ID,
                                 UNIVERSITY_NAME = U.UNIVERSITY_NAME,
                                 UNIT_NAME = Qct.UNIT_NAME,
                                 TEACHER_KEY = Qct.TEACHER_KEY,
                                 TEACHER_NAME = T.TEACHER_NAME,
                                 EXPERTISE = T.EXPERTISE,
                                 HIS_EXPERTISE = Qct.HIS_EXPERTISE,
                                 CHECK_STATUS = Qct.CHECK_STATUS
                             }).OrderBy(x => x.UNIVERSITY_ID).AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }
            return resultTable;  
        }

        public override List<QcTeacherExpertiseViewModel> GetAll()
        {
            return ReadData(x=>x.ACTIVE.Equals("Y"));
        }

        public override List<QcTeacherExpertiseViewModel> GetAll(Expression<Func<QC_TEACHER_EXPERTISE, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override QcTeacherExpertiseViewModel GetSingle(string pk)
        {
            QcTeacherExpertiseViewModel model = this.GetAll(x => x.QC_TEACHER_KEY.Equals(pk)).FirstOrDefault();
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
