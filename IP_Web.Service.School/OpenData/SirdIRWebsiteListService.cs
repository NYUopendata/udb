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
    public class SirdIRWebsiteListService : ServiceBase<SirdIRWebsiteListViewModel, OPENDATA_U_SIRD_IR_WEBSITE_LIST_REPORT_VIEW, SirdIRWebsiteList>, ISirdIRWebsiteListService
	{
        public SirdIRWebsiteListService()
            : this(new SirdIRWebsiteList())
        {

        }
        public SirdIRWebsiteListService(SirdIRWebsiteList obj)
            : base(obj)
        { }

        public override IResult Validation(SirdIRWebsiteListViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<SirdIRWebsiteListViewModel> ReadData(Expression<Func<OPENDATA_U_SIRD_IR_WEBSITE_LIST_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<SirdIRWebsiteListViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdIRWebsiteListReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_U_SIRD_IR_WEBSITE_LIST_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new SirdIRWebsiteListViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,	
        //                         D_5_COUNT = opendataStudent.D_5_COUNT,
        //                         D_6_COUNT = opendataStudent.D_6_COUNT,
								// D_7_COUNT=opendataStudent.D_7_COUNT,
								// ACTIVE = opendataStudent.ACTIVE
        //                     })
        //                     .OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)
        //                     .AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<SirdIRWebsiteListViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<SirdIRWebsiteListViewModel> GetAll(Expression<Func<OPENDATA_U_SIRD_IR_WEBSITE_LIST_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override SirdIRWebsiteListViewModel GetSingle(string pk)
        {
			SirdIRWebsiteListViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items =  {" "
													  , "統計說明"
													  , "一、學年度：係指【學年度】為篩選條件。"
													  , "二、設立別：係指【公立、私立】大學校院等分類。"
													  , "三、學校類別：係指【一般大學、技專校院】等。"
													  , "四、學校名稱：係指【學校校名】。"
													  ,"五、課程資訊公開網址：係指學校【課程資訊公開】之網址。"
													  ,"六、採購案件公告網址：係指學校【採購案件公告】之網址。"
													  ,"七、學校資訊公開網址：係指學校【校務資訊公開】之網址。"
													  ,"八、資料來源：資料由【教育部高教司大學校院校務資料庫】之「校26.學校課程、採購及校務資訊公開網址」、【教育部技職司技專校院校務資料庫】之「表13-1.學校基本資料表」提供，以每年10月15日為統計基準日。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
						,"課程資訊公開網址"
						,"採購案件公告網址"
						,"學校資訊公開網址"
						};
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
						, "D_5_COUNT", "D_6_COUNT", "D_7_COUNT"
						//, "D_8_COUNT", "D_9_COUNT"
						//, "D_10_COUNT"

                };
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "校14.學校課程、採購及校務資訊公開網址-以「校」統計";
		}
	}
}
