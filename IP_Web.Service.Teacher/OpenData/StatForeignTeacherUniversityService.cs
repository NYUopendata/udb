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
    public class StatForeignTeacherUniversityService : ServiceBase<StatForeignTeacherUniversityViewModel, OPENDATA_STAT_T_FOREIGN_TEACHER_UNIVERSITY_STATISTICS_REPORT_VIEW, StatForeignTeacherUniversity>, IStatForeignTeacherUniversityService
    {
        public StatForeignTeacherUniversityService()
            : this(new StatForeignTeacherUniversity())
        {

        }
        public StatForeignTeacherUniversityService(StatForeignTeacherUniversity obj)
            : base(obj)
        { }

        public override IResult Validation(StatForeignTeacherUniversityViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<StatForeignTeacherUniversityViewModel> ReadData(Expression<Func<OPENDATA_STAT_T_FOREIGN_TEACHER_UNIVERSITY_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            List<StatForeignTeacherUniversityViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("StatForeignTeacherUniversityStatisticsReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_STAT_T_FOREIGN_TEACHER_UNIVERSITY_STATISTICS_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new StatForeignTeacherUniversityViewModel()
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
                            
                                 ACTIVE = opendataStudent.ACTIVE
                             }).OrderBy(x => x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)
                             .ThenBy(x => x.SEMESTER).AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<StatForeignTeacherUniversityViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<StatForeignTeacherUniversityViewModel> GetAll(Expression<Func<OPENDATA_STAT_T_FOREIGN_TEACHER_UNIVERSITY_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override StatForeignTeacherUniversityViewModel GetSingle(string pk)
        {
            StatForeignTeacherUniversityViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
