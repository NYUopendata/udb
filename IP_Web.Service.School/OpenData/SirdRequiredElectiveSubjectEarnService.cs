using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.School.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.School.OpenData.Interface;
using IP_Web.Service.School.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.School.OpenData
{
    public class SirdRequiredElectiveSubjectEarnService : ServiceBase<SirdRequiredElectiveSubjectEarnViewModel, OPENDATA_SIRD_U_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW, SirdRequiredElectiveSubjectEarn>, ISirdRequiredElectiveSubjectEarnService
    {
        public SirdRequiredElectiveSubjectEarnService()
            : this(new SirdRequiredElectiveSubjectEarn())
        {

        }
        public SirdRequiredElectiveSubjectEarnService(SirdRequiredElectiveSubjectEarn obj)
            : base(obj)
        { }

        public override IResult Validation(SirdRequiredElectiveSubjectEarnViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<SirdRequiredElectiveSubjectEarnViewModel> ReadData(Expression<Func<OPENDATA_SIRD_U_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW, bool>> whereCondition)
        {
            List<SirdRequiredElectiveSubjectEarnViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdRequiredElectiveSubjectEarnReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_SIRD_U_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new SirdRequiredElectiveSubjectEarnViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,
                                 SEMESTER = opendataStudent.SEMESTER,
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                 ISCED_ID = opendataStudent.ISCED_ID,
                                 ISCED_NAME = opendataStudent.ISCED_NAME,
                                 SYSTEM_ID = opendataStudent.SYSTEM_ID,
                                 SYSTEM_NAME = opendataStudent.SYSTEM_NAME,
                                 EARN_01 = opendataStudent.EARN_01.Value,
                                 EARN_02 = opendataStudent.EARN_02.Value,
                                 
                                 ACTIVE = opendataStudent.ACTIVE
                             })
                             .OrderBy(x => x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)
                             .AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<SirdRequiredElectiveSubjectEarnViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdRequiredElectiveSubjectEarnViewModel> GetAll(Expression<Func<OPENDATA_SIRD_U_REQUIRED_ELECTIVE_SUBJECT_EARN_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override SirdRequiredElectiveSubjectEarnViewModel GetSingle(string pk)
        {
            SirdRequiredElectiveSubjectEarnViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
	}
}
