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
    public class StatStudentDormitoryService : ServiceBase<StatStudentDormitoryViewModel, OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW, StatStudentDormitory>, IStatStudentDormitoryService
    {
        public StatStudentDormitoryService()
            : this(new StatStudentDormitory())
        {

        }
        public StatStudentDormitoryService(StatStudentDormitory obj)
            : base(obj)
        { }

        public override IResult Validation(StatStudentDormitoryViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<StatStudentDormitoryViewModel> ReadData(Expression<Func<OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW, bool>> whereCondition)
        {
            List<StatStudentDormitoryViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("StatStudentDormitoryReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new StatStudentDormitoryViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,                                
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                 CITY_ID=opendataStudent.CITY_ID,
                                 CITY=opendataStudent.CITY,
                                 NUMBER_OF_APPLICANTS = opendataStudent.NUMBER_OF_APPLICANTS.Value,
                                 OWNERS_RESIDENCE_TOTAL = opendataStudent.OWNERS_RESIDENCE_TOTAL.Value,
                                 OWNERS_RESIDENCE_MALE = opendataStudent.OWNERS_RESIDENCE_MALE.Value,
                                 OWNERS_RESIDENCE_FEMALE = opendataStudent.OWNERS_RESIDENCE_FEMALE.Value,
                                 RENT_RESIDENCE_TOTAL = opendataStudent.RENT_RESIDENCE_TOTAL.Value,
                                 RENT_RESIDENCE_MALE = opendataStudent.RENT_RESIDENCE_MALE.Value,
                                 RENT_RESIDENCE_FEMALE = opendataStudent.RENT_RESIDENCE_FEMALE.Value,
                                 RESIDENCE_PERCENT = opendataStudent.RESIDENCE_PERCENT.Value,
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

        public override List<StatStudentDormitoryViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<StatStudentDormitoryViewModel> GetAll(Expression<Func<OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override StatStudentDormitoryViewModel GetSingle(string pk)
        {
            StatStudentDormitoryViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
