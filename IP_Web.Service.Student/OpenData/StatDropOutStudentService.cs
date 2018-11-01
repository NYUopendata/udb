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
    public class StatDropOutStudentService : ServiceBase<StatDropOutStudentViewModel, OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW, StatDropOutStudent>, IStatDropOutStudentService
    {
        public StatDropOutStudentService()
            : this(new StatDropOutStudent())
        {

        }
        public StatDropOutStudentService(StatDropOutStudent obj)
            : base(obj)
        { }

        public override IResult Validation(StatDropOutStudentViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<StatDropOutStudentViewModel> ReadData(Expression<Func<OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            List<StatDropOutStudentViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("StatDropOutStudentStatisticsReportViewModel"))
            {
                var query = (from opendata in db.OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new StatDropOutStudentViewModel()
                             {
                                 YEAR = opendata.YEAR,
                                 SEMESTER = opendata.SEMESTER,
                                 BUILD_TYPE_ID = opendata.BUILD_TYPE_ID,
                                 BUILD_TYPE_NAME = opendata.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_ID = opendata.UNIVERSITY_TYPE_ID,
                                 UNIVERSITY_TYPE_NAME = opendata.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_ID = opendata.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendata.UNIVERSITY_KEY,
                                 UNIVERSITY_NAME = opendata.UNIVERSITY_NAME,
                                 ISCED_ID = opendata.ISCED_ID,
                                 ISCED_NAME = opendata.ISCED_NAME,
                                 GENDER_ID = opendata.GENDER_ID,
                                 GENDER_NAME = opendata.GENDER_NAME,
                                 HEIP_SYSTEM_ID = opendata.HEIP_SYSTEM_ID,
                                 HEIP_SYSTEM_NAME = opendata.HEIP_SYSTEM_NAME,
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
								 D_19_COUNT = opendata.D_19_COUNT,
								 D_20_COUNT = opendata.D_20_COUNT,
								 ACTIVE = opendata.ACTIVE,
                                 SORTING_CODE= opendata.SORTING_CODE.Value
                             }).OrderBy(x => x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)
                             .ThenBy(x => x.SEMESTER)
                             .ThenBy(x => x.ISCED_ID)
                             .ThenBy(x => x.SORTING_CODE).AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<StatDropOutStudentViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<StatDropOutStudentViewModel> GetAll(Expression<Func<OPENDATA_STAT_DROP_OUT_STUDENT_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override StatDropOutStudentViewModel GetSingle(string pk)
        {
            StatDropOutStudentViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {
					"學14-1.退學人數-以「系(所)」統計"
					,"學年度","學期", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別", "性別"
					, "在學學生數", "退學人數小計"
					,"因學業成績退學人數","因操行成績退學人數","因志趣不合退學人數"
					,"因逾期未註冊退學人數","因休學逾期未復學退學人數","因懷孕退學人數"
					,"因育嬰退學人數","因病退學人數","因工作需求退學人數"
					,"因經濟困難退學人數","因生涯規劃退學人數"
					,"其他退學人數" };
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR","SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME", "GENDER_NAME"
						, "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT", "D_11_COUNT", "D_12_COUNT"
						 , "D_13_COUNT", "D_14_COUNT", "D_15_COUNT", "D_16_COUNT", "D_17_COUNT"
						 ,"D_19_COUNT" ,"D_20_COUNT"
						 , "D_18_COUNT"
				};
			return columnList;
		}
	}
}
