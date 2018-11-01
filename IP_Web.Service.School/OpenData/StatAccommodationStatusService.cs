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
    public class StatAccommodationStatusService : ServiceBase<StatAccommodationStatusViewModel, OPENDATA_STAT_ACCOMMODATION_STATUS_REPORT_VIEW, StatAccommodationStatus>, IStatAccommodationStatusService
    {
        public StatAccommodationStatusService()
            : this(new StatAccommodationStatus())
        {

        }
        public StatAccommodationStatusService(StatAccommodationStatus obj)
            : base(obj)
        { }

        public override IResult Validation(StatAccommodationStatusViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<StatAccommodationStatusViewModel> ReadData(Expression<Func<OPENDATA_STAT_ACCOMMODATION_STATUS_REPORT_VIEW, bool>> whereCondition)
        {
            List<StatAccommodationStatusViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("StatAccommodationStatusReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_STAT_ACCOMMODATION_STATUS_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new StatAccommodationStatusViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,
                                 SEMESTER = opendataStudent.SEMESTER,
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 COUNTY_ID = opendataStudent.COUNTY_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                 COUNTY_NAME = opendataStudent.COUNTY_NAME,
                                 D_5_COUNT = opendataStudent.D_5_COUNT,
                                 D_6_COUNT = (int)opendataStudent.D_6_COUNT,
                                 D_7_COUNT = opendataStudent.D_7_COUNT,
                                 D_8_COUNT = opendataStudent.D_8_COUNT,
                                 D_9_COUNT = (int)opendataStudent.D_9_COUNT,
                                 D_10_COUNT = opendataStudent.D_10_COUNT,
                                 D_11_COUNT = opendataStudent.D_11_COUNT,
                                 D_12_COUNT =(decimal) opendataStudent.D_12_COUNT,
                                 ACTIVE= opendataStudent.ACTIVE
                             })
                             .OrderBy(x => x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)
                             .AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<StatAccommodationStatusViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<StatAccommodationStatusViewModel> GetAll(Expression<Func<OPENDATA_STAT_ACCOMMODATION_STATUS_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override StatAccommodationStatusViewModel GetSingle(string pk)
        {
            StatAccommodationStatusViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			throw new NotImplementedException();
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			  string[] sheet_header =  {"校9.提供一年級學生住宿人數及其比率-以「校」統計","學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "縣市別", "一年級學生申請學校宿舍人數(A)", "自有宿舍住宿人數小計(B)"
                    , "自有宿舍住宿人數男", "自有宿舍住宿人數女","學校租賃宿舍住宿人數小計(C)","學校租賃宿舍住宿人數男","學校租賃宿舍住宿人數女","學校提供一年級學生住宿之比例(D=(B+C)/A)" };
                return sheet_header; 
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "COUNTY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT", "D_11_COUNT", "D_12_COUNT" };
			return columnList;
		}
	}
}
