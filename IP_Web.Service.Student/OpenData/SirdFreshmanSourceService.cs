using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Extension.Pagination;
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
    public class SirdFreshmanSourceService : ServiceBase<SirdFreshmanSourceViewModel, OPENDATA_S_SIRD_FRESHMAN_SOURCE_REPORT_VIEW, SirdFreshmanSource>, ISirdFreshmanSourceService
    {
        public SirdFreshmanSourceService()
            : this(new SirdFreshmanSource())
        {

        }
        public SirdFreshmanSourceService(SirdFreshmanSource obj)
            : base(obj)
        { }

        public override IResult Validation(SirdFreshmanSourceViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<SirdFreshmanSourceViewModel> ReadData(Expression<Func<OPENDATA_S_SIRD_FRESHMAN_SOURCE_REPORT_VIEW, bool>> whereCondition)
        //{
        //List<SirdFreshmanSourceViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("OpenDataSirdFreshmanSourceReportViewModel"))
        //    {
        //        var query = (from opendata in db.OPENDATA_S_SIRD_FRESHMAN_SOURCE_REPORT_VIEW.Where(whereCondition)
        //                     //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new SirdFreshmanSourceViewModel()
        //                     {
        //                         YEAR = (int)opendata.YEAR,                                 
        //                         UNIVERSITY_ID = opendata.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendata.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendata.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendata.UNIVERSITY_TYPE_ID,                                 
        //                         HEIP_SYSTEM_ID = opendata.HEIP_SYSTEM_ID,
        //                         BUILD_TYPE_NAME = opendata.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendata.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendata.UNIVERSITY_NAME,                                 
        //                         HEIP_SYSTEM_NAME = opendata.HEIP_SYSTEM_NAME,
        //                         CITY = opendata.CITY,
        //                         TOWN = opendata.TOWN,
        //                         D_6_COUNT = (int)opendata.D_6_COUNT,
        //                         D_7_COUNT = (int)opendata.D_7_COUNT,
        //                         D_8_COUNT = (int)opendata.D_8_COUNT,
        //                         ACTIVE = opendata.ACTIVE,
        //                         SORTING_CODE = (int)opendata.SORTING_CODE,
        //                     }).OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)
        //                     .ThenBy(x => x.SORTING_CODE).AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        public override List<SirdFreshmanSourceViewModel> GetAll()
        {
            return Entity.GetQueryable().Where(x => x.ACTIVE.Equals("Y")).Select(AutoMapper.Mapper.Map<OPENDATA_S_SIRD_FRESHMAN_SOURCE_REPORT_VIEW, SirdFreshmanSourceViewModel>).ToList();
            //return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<SirdFreshmanSourceViewModel> GetAll(Expression<Func<OPENDATA_S_SIRD_FRESHMAN_SOURCE_REPORT_VIEW, bool>> whereCondition)
        {
            return Entity.GetQueryable().Where(whereCondition).Select(AutoMapper.Mapper.Map<OPENDATA_S_SIRD_FRESHMAN_SOURCE_REPORT_VIEW, SirdFreshmanSourceViewModel>).ToList();
            //return ReadData(whereCondition);
        }

        public override SirdFreshmanSourceViewModel GetSingle(string pk)
        {
            SirdFreshmanSourceViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[]  arStats_Items =  {" "
													  , "統計說明"
													  , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
													  , "三、學校類別：係指【一般大學、技專校院】等。"
													  , "四、學校名稱：係指【學校校名】。"													  
													  , "五、學制班別：係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
													  , "六、縣市別：係指日間學制學士班(含副學士)一年級入學新生之戶籍地所屬縣市別。"
                                                      , "七、區/鄉/鎮/市：係指日間學制學士班(含副學士)一年級入學新生之戶籍地所屬區/鄉/鎮/市。"
                                                      , "八、日間學制學士班(含副學士)一年級入學新生人數：係指統計當學年度「日間學制學士班(含副學士)一年級」入學新生，且具備正式學籍之中華民國國籍【男、女】學生人數，不包括轉學生、選讀生、保留入學資格者、休學之復學生、學分班學生、外國學生、僑生、港澳生及大陸地區學生等。"                                                      
													  , "九、資料來源：資料由【教育部高教司大學校院校務資料庫】之「學22.日間學制學士班(含副學士)一年級入學新生來源統計表」、【教育部技職司技專校院校務資料庫】之「表2-6.大專校院入學新生來源統計表」提供，並以每年10月15日為統計基準日。"
                        };
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","學制班別", "縣市別", "區/鄉/鎮/市", "日間學制學士班(含副學士)一年級入學新生人數小計"
                    , "日間學制學士班(含副學士)一年級入學新生人數男", "日間學制學士班(含副學士)一年級入學新生人數女" };
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","HEIP_SYSTEM_NAME", "CITY", "TOWN"
						, "D_6_COUNT", "D_7_COUNT", "D_8_COUNT" };
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
            return "學15.日間學制學士班(含副學士)一年級入學新生來源表-以「校(含學制班別)」統計";
        }
	}
}
