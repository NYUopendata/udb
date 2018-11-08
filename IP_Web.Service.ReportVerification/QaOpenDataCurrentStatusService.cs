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
    public class QaOpenDataCurrentStatusService : ServiceBase<QaOpenDataCurrentStatusViewModel, QA_OPENDATA_STAT_FORM_CURRENT_STATUS, QaOpenDataCurrentStatus>, IQaOpenDataCurrentStatusService
    {
        public QaOpenDataCurrentStatusService()
    : this(new QaOpenDataCurrentStatus())
        {
        }

        public QaOpenDataCurrentStatusService(QaOpenDataCurrentStatus obj)
            : base(obj)
        { }

        public override IResult Validation(QaOpenDataCurrentStatusViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<QaOpenDataCurrentStatusViewModel> ReadData(Expression<Func<QA_OPENDATA_STAT_FORM_CURRENT_STATUS, bool>> whereCondition)
        {
            List<QaOpenDataCurrentStatusViewModel> resultTable;
            using (IPEntities db = (IPEntities)ContextManager.GetObjectContext(ContextManager.DataAccessIP))
            {
                var query = (from opendataStudent in db.QA_OPENDATA_STAT_FORM_CURRENT_STATUS
                                 //where opendataStudent.ACTIVE.Equals("Y")
                             select new QaOpenDataCurrentStatusViewModel()
                             {
                                 YEAR = opendataStudent.YEAR.Value,
                                 UNIVERSITY_ID = opendataStudent.STAT_UNIVERSITY_ID,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_CHT_NAME,
                                 FINISH_COUNT = opendataStudent.FINISH_COUNT.Value,
                                 UNDONE_COUNT = opendataStudent.UNDONE_COUNT.Value,
                                 STATUS = opendataStudent.STATUS,
                             })
                              .OrderBy(x => x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)
                             .AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<QaOpenDataCurrentStatusViewModel> GetAll()
        {
            return ReadData(null);
        }

        public override List<QaOpenDataCurrentStatusViewModel> GetAll(Expression<Func<QA_OPENDATA_STAT_FORM_CURRENT_STATUS, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override QaOpenDataCurrentStatusViewModel GetSingle(string pk)
        {
            QaOpenDataCurrentStatusViewModel model = this.GetAll(x => x.STAT_UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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