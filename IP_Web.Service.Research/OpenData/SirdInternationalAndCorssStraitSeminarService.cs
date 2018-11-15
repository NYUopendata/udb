using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Research.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.Research.OpenData.Interface;
using IP_Web.Service.Research.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Research.OpenData
{
    public class SirdInternationalAndCorssStraitSeminarService : ServiceBase<SirdInternationalAndCorssStraitSeminarViewModel, OPENDATA_R_SIRD_INTERNATIONAL_AND_CORSS_STRAIT_SEMINAR_REPORT_VIEW, SirdInternationalAndCorssStraitSeminar>, ISirdInternationalAndCorssStraitSeminarService
	{
        public SirdInternationalAndCorssStraitSeminarService()
            : this(new SirdInternationalAndCorssStraitSeminar())
        {

        }
        public SirdInternationalAndCorssStraitSeminarService(SirdInternationalAndCorssStraitSeminar obj)
            : base(obj)
        { }

        public override IResult Validation(SirdInternationalAndCorssStraitSeminarViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<SirdInternationalAndCorssStraitSeminarViewModel> ReadData(Expression<Func<OPENDATA_R_SIRD_INTERNATIONAL_AND_CORSS_STRAIT_SEMINAR_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<SirdInternationalAndCorssStraitSeminarViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdInternationalAndCorssStraitSeminarReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_R_SIRD_INTERNATIONAL_AND_CORSS_STRAIT_SEMINAR_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new SirdInternationalAndCorssStraitSeminarViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
        //                         AREA = opendataStudent.AREA,
        //                         D_5_COUNT = opendataStudent.D_5_COUNT.Value,
        //                         D_6_COUNT = opendataStudent.D_6_COUNT.Value,
        //                         D_7_COUNT = opendataStudent.D_7_COUNT.Value,                                 
        //                         ACTIVE = opendataStudent.ACTIVE
        //                     })
        //                      .OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)
        //                     .AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<SirdInternationalAndCorssStraitSeminarViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<SirdInternationalAndCorssStraitSeminarViewModel> GetAll(Expression<Func<OPENDATA_R_SIRD_INTERNATIONAL_AND_CORSS_STRAIT_SEMINAR_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override SirdInternationalAndCorssStraitSeminarViewModel GetSingle(string pk)
        {
			SirdInternationalAndCorssStraitSeminarViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items =  { " "
													  , "統計說明"
													  , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
													  , "二、設立別：係指【公立、私立】大學校院等分類。"
													  , "三、學校類別：係指【一般大學、技專校院】等。"
													  , "四、學校名稱：係指【學校校名】。"
													  , "五、合作學校國別(地區)區域別：包括【東協地區；南亞地區；大陸地區；港澳地區；其他亞洲地區；北美洲地區；中南美洲地區；歐洲地區；非洲地區】之國家，詳細國家之區域別，請參閱後附表。"
													  , "六、與國外及兩岸大學建立姊妹校數：係指學校與國外及兩岸大學簽訂締結姊妹校協議書，進行交流合作或學術研究之外國學校數。"
													  , "七、與國外及兩岸學校進行學術合作交流計畫：係指學校教師參與【共同研究計畫、赴國外使用大型或貴重設施之專題研究計畫、屬國際大型方案計畫或專題計畫之子計畫及國際合作共同研究計畫】等；其「金額」係指計畫總經費。"
													  , "八、資料來源：資料由【教育部高教司大學校院校務資料庫】之「研8.學校辦理國際及兩岸學術交流活動統計表」、【教育部技職司技專校院校務資料庫】之「表4-12.雙聯學制學生人數統計表、表6-3學校辦理國內及國際合作與交流資料表」提供，並以每年10月統計前一學年度資料為主。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "合作學校國別(地區)區域別"
						, "與國外及兩岸大學建立姊妹校數"/*, "建立跨國學位合作(雙聯學制)學校數"*/
					, "與國外及兩岸學校進行學術合作交流計畫件數", "與國外及兩岸學校進行學術合作交流計畫金額" };
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","AREA", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT"
						};
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "研7. 學校辦理國際及兩岸學術交流活動統計-以「校」統計";
		}
	}
}
