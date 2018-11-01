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
    public class StatUniversitySuspendStudentService : ServiceBase<StatUniversitySuspendStudentViewModel, OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW, StatUniversitySuspendStudent>, IStatUniversitySuspendStudentService
    {
        public StatUniversitySuspendStudentService()
            : this(new StatUniversitySuspendStudent())
        {

        }
        public StatUniversitySuspendStudentService(StatUniversitySuspendStudent obj)
            : base(obj)
        { }

        public override IResult Validation(StatUniversitySuspendStudentViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<StatUniversitySuspendStudentViewModel> ReadData(Expression<Func<OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            List<StatUniversitySuspendStudentViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("StatUniversitySuspendStudentViewModel"))
            {
                var query = (from opendata in db.OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new StatUniversitySuspendStudentViewModel()
                             {
                                 YEAR = opendata.YEAR,
                                 SEMESTER = opendata.SEMESTER,
                                 UNIVERSITY_ID = opendata.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendata.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendata.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendata.UNIVERSITY_TYPE_ID,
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
                                 D_19_COUNT = opendata.D_19_COUNT.Value,
                                 D_20_COUNT = opendata.D_20_COUNT.Value,
                                 D_21_COUNT = opendata.D_21_COUNT.Value,
                                 D_22_COUNT = opendata.D_22_COUNT.Value,
                                 D_23_COUNT = opendata.D_23_COUNT.Value,
                                 D_24_COUNT = opendata.D_24_COUNT.Value,
                                 D_25_COUNT = opendata.D_25_COUNT.Value,
								 D_26_COUNT = opendata.D_26_COUNT,
								 D_27_COUNT = opendata.D_27_COUNT,
								 D_28_COUNT = opendata.D_28_COUNT,
								 D_29_COUNT = opendata.D_29_COUNT,
								 D_30_COUNT = opendata.D_30_COUNT,
								 D_31_COUNT = opendata.D_31_COUNT,
								 D_32_COUNT = opendata.D_32_COUNT,
								 D_33_COUNT = opendata.D_33_COUNT,
								 D_34_COUNT = opendata.D_34_COUNT,
								 D_35_COUNT = opendata.D_35_COUNT,
								 D_36_COUNT = opendata.D_36_COUNT,
								 D_37_COUNT = opendata.D_37_COUNT,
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

        public override List<StatUniversitySuspendStudentViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<StatUniversitySuspendStudentViewModel> GetAll(Expression<Func<OPENDATA_STAT_UNIVERSITY_SUSPEND_STUDENT_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override StatUniversitySuspendStudentViewModel GetSingle(string pk)
        {
            StatUniversitySuspendStudentViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
