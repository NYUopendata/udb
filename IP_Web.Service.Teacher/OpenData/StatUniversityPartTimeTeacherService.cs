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
    public class StatUniversityPartTimeTeacherService : ServiceBase<StatUniversityPartTimeTeacherViewModel, OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW, StatUniversityPartTimeTeacher>, IStatUniversityPartTimeTeacherService
    {
        public StatUniversityPartTimeTeacherService()
            : this(new StatUniversityPartTimeTeacher())
        {

        }
        public StatUniversityPartTimeTeacherService(StatUniversityPartTimeTeacher obj)
            : base(obj)
        { }

        public override IResult Validation(StatUniversityPartTimeTeacherViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<StatUniversityPartTimeTeacherViewModel> ReadData(Expression<Func<OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            List<StatUniversityPartTimeTeacherViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("StatUniversityPartTimeTeacherStatisticsReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new StatUniversityPartTimeTeacherViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,
                                 SEMESTER = opendataStudent.SEMESTER,
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 //ISCED_ID = opendataStudent.ISCED_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                // ISCED_NAME = opendataStudent.ISCED_NAME,
                                 D_5_COUNT = (int)opendataStudent.D_5_COUNT,
                                 D_6_COUNT = (int)opendataStudent.D_6_COUNT,
                                 D_7_COUNT = (int)opendataStudent.D_7_COUNT,
                                 D_8_COUNT = (int)opendataStudent.D_8_COUNT,
                                 D_9_COUNT = (int)opendataStudent.D_9_COUNT,
                                 D_10_COUNT = (int)opendataStudent.D_10_COUNT,
                                 D_11_COUNT = (int)opendataStudent.D_11_COUNT,
                                 D_12_COUNT = (int)opendataStudent.D_12_COUNT,
                                 D_13_COUNT = (int)opendataStudent.D_13_COUNT,
                                 D_14_COUNT = (int)opendataStudent.D_14_COUNT,
                                 D_15_COUNT = (int)opendataStudent.D_15_COUNT,
                                 D_16_COUNT = (int)opendataStudent.D_16_COUNT,
                                 D_17_COUNT = (int)opendataStudent.D_17_COUNT,
                                 D_18_COUNT = (int)opendataStudent.D_18_COUNT,
                                 D_19_COUNT = (int)opendataStudent.D_19_COUNT,
                                 D_20_COUNT = (int)opendataStudent.D_20_COUNT,
                                 D_21_COUNT = (int)opendataStudent.D_21_COUNT,
                                 D_22_COUNT = (int)opendataStudent.D_22_COUNT,
                                 D_23_COUNT = (int)opendataStudent.D_23_COUNT,
                                 ACTIVE = opendataStudent.ACTIVE
                             }).OrderBy(x => x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)
                             .ThenBy(x => x.SEMESTER)
                             //.ThenBy(x => x.ISCED_ID)
                             .AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<StatUniversityPartTimeTeacherViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<StatUniversityPartTimeTeacherViewModel> GetAll(Expression<Func<OPENDATA_STAT_T_UNIVERSITY_PART_TIME_TEACHER_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override StatUniversityPartTimeTeacherViewModel GetSingle(string pk)
        {
            StatUniversityPartTimeTeacherViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
