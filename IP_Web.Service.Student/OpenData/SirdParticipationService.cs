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
    public class SirdParticipationService : ServiceBase<SirdParticipationViewModel, OPENDATA_S_SIRD_PARTICIPATION_REPORT_VIEW, SirdParticipation>, ISirdParticipationService
    {
        public SirdParticipationService()
            : this(new SirdParticipation())
        {

        }
        public SirdParticipationService(SirdParticipation obj)
            : base(obj)
        { }

        public override IResult Validation(SirdParticipationViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<SirdParticipationViewModel> ReadData(Expression<Func<OPENDATA_S_SIRD_PARTICIPATION_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<SirdParticipationViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("OpenDataSirdParticipationReportViewModel"))
        //    {
        //        var query = (from opendata in db.OPENDATA_S_SIRD_PARTICIPATION_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new SirdParticipationViewModel()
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
        //                         ISCED_ID = opendata.ISCED_ID,
        //                         ISCED_NAME = opendata.ISCED_NAME,
        //                         HEIP_SYSTEM_NAME = opendata.HEIP_SYSTEM_NAME,
        //                         D_6_COUNT = (int)opendata.D_6_COUNT,
        //                         D_7_COUNT = (int)opendata.D_7_COUNT,
        //                         D_8_COUNT = (int)opendata.D_8_COUNT,
        //                         D_9_COUNT = (int)opendata.D_9_COUNT,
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

        //public override List<SirdParticipationViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));            
        //}

        //public override List<SirdParticipationViewModel> GetAll(Expression<Func<OPENDATA_S_SIRD_PARTICIPATION_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);            
        //}

        public override SirdParticipationViewModel GetSingle(string pk)
        {
            SirdParticipationViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
                                                      , "五、系所名稱：係指【學校系、所、學位學程之名稱】。"
                                                      , "六、學制班別：係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                      , "七、參與競獲獎人次：係指以學校名義參加競賽之獲獎人次，每場競賽至少3間學校(含)以上參與，並以獲獎日期落於統計時間內為計算基準。"
                                                      , "八、學生論文出版及展演活動：係指論文以專書出版或出版在具匿名審查制度之期刊、研討會發表(壁報)論文篇數及人次或校外展演活動數及人次，並以出版日期或實際展演日期落於統計時間內為計算基準。本表項目不包含學位論文、畢業展覽、系所自辦之研究生論文研討會。"
                                                      , "九、在學學生出席國際會議人次：係指學校【在學學生】出席國際會議之學生人次。以實際出席會議日期落於統計時間內為計算基準。"
                                                      , "十、資料來源：資料由【教育部高教司大學校院校務資料庫】之「學19.學生參與競賽、論文出版等成效統計表」、【教育部技職司技專校院校務資料庫】之「表4-8-4.學生參與競賽、論文出版等成效統計表」提供，每年10月統計前一學年度資料。"
                        };
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "系所代碼", "系所名稱","學制班別", "參與競獲獎人次", "學生論文出版及展演活動篇數(場數)", "學生論文出版及展演活動人次"
                    , "在學學生出席國際會議人次" };
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "ISCED_ID", "ISCED_NAME","HEIP_SYSTEM_NAME"
						, "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT" };
			return columnList;
		}

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "學16.在學學生參與競賽、論文出版等成效-以「系(所)」統計";
        }
    }
}
