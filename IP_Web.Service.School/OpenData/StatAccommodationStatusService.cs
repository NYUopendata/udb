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

        //private List<StatAccommodationStatusViewModel> ReadData(Expression<Func<OPENDATA_STAT_ACCOMMODATION_STATUS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<StatAccommodationStatusViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("StatAccommodationStatusReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_STAT_ACCOMMODATION_STATUS_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new StatAccommodationStatusViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,
        //                         SEMESTER = opendataStudent.SEMESTER,
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                         COUNTY_ID = opendataStudent.COUNTY_ID,
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
        //                         COUNTY_NAME = opendataStudent.COUNTY_NAME,
        //                         D_5_COUNT = opendataStudent.D_5_COUNT,
        //                         D_6_COUNT = (int)opendataStudent.D_6_COUNT,
        //                         D_7_COUNT = opendataStudent.D_7_COUNT,
        //                         D_8_COUNT = opendataStudent.D_8_COUNT,
        //                         D_9_COUNT = (int)opendataStudent.D_9_COUNT,
        //                         D_10_COUNT = opendataStudent.D_10_COUNT,
        //                         D_11_COUNT = opendataStudent.D_11_COUNT,
        //                         D_12_COUNT =(decimal) opendataStudent.D_12_COUNT,
        //                         ACTIVE= opendataStudent.ACTIVE
        //                     })
        //                     .OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)
        //                     .AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<StatAccommodationStatusViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<StatAccommodationStatusViewModel> GetAll(Expression<Func<OPENDATA_STAT_ACCOMMODATION_STATUS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override StatAccommodationStatusViewModel GetSingle(string pk)
        {
            StatAccommodationStatusViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items =   {" "
													  , "統計說明"
													  , "一、學年度：係指【學年度】為篩選條件。"
													  , "二、設立別：係指【公立、私立】大學校院等分類。"
													  , "三、學校類別：係指【一般大學、技專校院】等。"
													  , "四、學校名稱：係指【學校校名】。"
													  , "五、縣市別：係指宿舍位處之所屬縣市別。"
													  , "六、一年級學生申請學校宿舍人數 ：係指具備正式學籍之一年級學生正式向學校提出【申請學校宿舍之人數】。"
													  , "七、一年級學生實際住宿情形 ："
													  , "1. 係指學生實際住學校【自有宿舍、租賃宿舍】之人數。"
													  , "2.  宿舍類別，包括："
													  , "(1) 學校自有宿舍：包括校內非BOT；校內BOT等類別填報，其中「校內BOT宿舍」係指依促參法規定學校委託民間興建營運之學生宿舍。"
													  , "(2) 學校租賃宿舍：係指學校向外機構承租宿舍(如學校向台糖、國泰建設、民間業主等承租建築提供給學生住宿)。"
													  , "八、學校提供一年級學生住宿之比率 ： 學校提供一年級學生住宿之比率(D)係指【一年級學生實際住宿人數(B+C)】除以【一年級學生申請學校宿舍人數(A)】。"
													  , "九、資料來源 ：  資料由【教育部統計處】提供。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			  string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "縣市別", "一年級學生申請學校宿舍人數(A)", "自有宿舍住宿人數小計(B)"
                    , "自有宿舍住宿人數男", "自有宿舍住宿人數女","學校租賃宿舍住宿人數小計(C)","學校租賃宿舍住宿人數男","學校租賃宿舍住宿人數女","學校提供一年級學生住宿之比例(D=(B+C)/A)" };
                return sheet_header; 
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "COUNTY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT", "D_11_COUNT", "D_12_COUNT" };
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "校9.提供一年級學生住宿人數及其比率-以「校」統計";
		}
	}
}
