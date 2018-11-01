using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Service.Base.BaseModel;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Student.OpenData.Interface;
using IP_Web.Service.Student.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Student.OpenData
{
    public class StatUniversityDropOutStudentService : ServiceBase<StatUniversityDropOutStudentViewModel, OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW, StatUniversityDropOutStudent>, IStatUniversityDropOutStudentService
    {
        public StatUniversityDropOutStudentService()
            : this(new StatUniversityDropOutStudent())
        {

        }
        public StatUniversityDropOutStudentService(StatUniversityDropOutStudent obj)
            : base(obj)
        { }

        public override IResult Validation(StatUniversityDropOutStudentViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<StatUniversityDropOutStudentViewModel> ReadData(Expression<Func<OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            List<StatUniversityDropOutStudentViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("StatUniversityDropOutStudentViewModel"))
            {
                var query = (from opendata in db.OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new StatUniversityDropOutStudentViewModel()
                             {
                                 YEAR = opendata.YEAR,
                                 SEMESTER = opendata.SEMESTER,
                                 BUILD_TYPE_ID = opendata.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendata.UNIVERSITY_TYPE_ID,
                                 UNIVERSITY_ID = opendata.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendata.UNIVERSITY_KEY,
                                 GENDER_ID = opendata.GENDER_ID,
                                 HEIP_SYSTEM_ID = opendata.HEIP_SYSTEM_ID,
                                 BUILD_TYPE_NAME = opendata.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendata.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendata.UNIVERSITY_NAME,
                                 HEIP_SYSTEM_NAME = opendata.HEIP_SYSTEM_NAME,
                                 GENDER_NAME = opendata.GENDER_NAME,
                                 D_7_COUNT = opendata.D_7_COUNT.Value,
                                 D_8_COUNT = opendata.D_8_COUNT.Value,
                                 D_9_COUNT = opendata.D_9_COUNT.Value,
                                 D_10_COUNT = opendata.D_10_COUNT.Value,
                                 D_11_COUNT = opendata.D_11_COUNT.Value,
                                 D_12_COUNT = opendata.D_12_COUNT.Value,
                                 D_13_COUNT = opendata.D_13_COUNT.Value,
                                 D_14_COUNT = opendata.D_14_COUNT.Value,
                                 D_15_COUNT = opendata.D_15_COUNT.Value,
                                 D_16_COUNT = opendata.D_16_COUNT.Value,
                                 D_17_COUNT = opendata.D_17_COUNT.Value,
                                 D_18_COUNT = opendata.D_18_COUNT.Value,
								 D_19_COUNT=opendata.D_19_COUNT,
								 D_20_COUNT=opendata.D_20_COUNT,
								 ACTIVE = opendata.ACTIVE,
                                 SORTING_CODE = opendata.SORTING_CODE.Value
                             }).OrderBy(x => x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)
                             .ThenBy(x => x.SEMESTER)
                             .ThenBy(x => x.SORTING_CODE).AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<StatUniversityDropOutStudentViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<StatUniversityDropOutStudentViewModel> GetAll(Expression<Func<OPENDATA_STAT_UNIVERSITY_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override StatUniversityDropOutStudentViewModel GetSingle(string pk)
        {
            StatUniversityDropOutStudentViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
