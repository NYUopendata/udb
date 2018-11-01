using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Teacher.OpenData;
using IP_Web.Service.Base.BaseModel;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Teacher.OpenData.Interface;
using IP_Web.Service.Teacher.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Teacher.OpenData
{
    public class StatUniversityRegularTeacherYearRatioService : ServiceBase<StatUniversityRegularTeacherYearRatioViewModel, OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW, StatUniversityRegularTeacherYearRatio>, IStatUniversityRegularTeacherYearRatioService
    {
        public StatUniversityRegularTeacherYearRatioService()
            : this(new StatUniversityRegularTeacherYearRatio())
        {

        }
        public StatUniversityRegularTeacherYearRatioService(StatUniversityRegularTeacherYearRatio obj)
            : base(obj)
        { }

        public override IResult Validation(StatUniversityRegularTeacherYearRatioViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<StatUniversityRegularTeacherYearRatioViewModel> ReadData(Expression<Func<OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW, bool>> whereCondition)
        {
            List<StatUniversityRegularTeacherYearRatioViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("StatUniversityRegularTeacherYearRatioStatisticsReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new StatUniversityRegularTeacherYearRatioViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,                                
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,                                 
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                 CURRENT_TEACHER_COUNT=opendataStudent.CURRENT_TEACHER_COUNT,
                                 NEARLY_1_TEACHER_COUNT=opendataStudent.NEARLY_1_TEACHER_COUNT,
                                 NEARLY_2_TEACHER_COUNT = opendataStudent.NEARLY_2_TEACHER_COUNT,
                                 NEARLY_3_TEACHER_COUNT = opendataStudent.NEARLY_3_TEACHER_COUNT,
                                 CURRENT_GROWTH_RATE = opendataStudent.CURRENT_GROWTH_RATE,
                                 NEARLY_1_GROWTH_RATE = opendataStudent.NEARLY_1_GROWTH_RATE,
                                 NEARLY_2_GROWTH_RATE = opendataStudent.NEARLY_2_GROWTH_RATE,
                                
                                 ACTIVE = opendataStudent.ACTIVE
                             }).OrderBy(x => x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)                             
                             .AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<StatUniversityRegularTeacherYearRatioViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<StatUniversityRegularTeacherYearRatioViewModel> GetAll(Expression<Func<OPENDATA_STAT_T_UNIVERSITY_REGULAR_TEACHER_YEAR_RATIO_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override StatUniversityRegularTeacherYearRatioViewModel GetSingle(string pk)
        {
            StatUniversityRegularTeacherYearRatioViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
