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
    public class SirdCoursesAndRatioService : ServiceBase<SirdCoursesAndRatioViewModel, OPENDATA_U_SIRD_COURSES_AND_RATIO_REPORT_VIEW, SirdCoursesAndRatio>, ISirdCoursesAndRatioService
	{
        public SirdCoursesAndRatioService()
            : this(new SirdCoursesAndRatio())
        {

        }
        public SirdCoursesAndRatioService(SirdCoursesAndRatio obj)
            : base(obj)
        { }

        public override IResult Validation(SirdCoursesAndRatioViewModel entity)
        {
			Result result = new Result
			{
				Success = true
			};
			return result;
		}

        //private List<SirdCoursesAndRatioViewModel> ReadData(Expression<Func<OPENDATA_U_SIRD_COURSES_AND_RATIO_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<SirdCoursesAndRatioViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdCoursesAndRatioReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_U_SIRD_COURSES_AND_RATIO_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new SirdCoursesAndRatioViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,
								// SEMESTER=opendataStudent.SEMESTER,
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,				
								// HEIP_SYSTEM_ID=opendataStudent.HEIP_SYSTEM_ID,
								// HEIP_SYSTEM_NAME=opendataStudent.HEIP_SYSTEM_NAME,
        //                         D_5_COUNT = opendataStudent.D_5_COUNT,
        //                         D_6_COUNT = opendataStudent.D_6_COUNT,
								// D_7_COUNT=(int)opendataStudent.D_7_COUNT,
								// D_8_COUNT=(int)opendataStudent.D_8_COUNT,
								// D_9_COUNT=(int)opendataStudent.D_9_COUNT,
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

        //public override List<SirdCoursesAndRatioViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<SirdCoursesAndRatioViewModel> GetAll(Expression<Func<OPENDATA_U_SIRD_COURSES_AND_RATIO_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override SirdCoursesAndRatioViewModel GetSingle(string pk)
        {
			SirdCoursesAndRatioViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items =  { " "
													  , "統計說明"
													  , "一、學年度：係指【學年度】為篩選條件。"
													  , "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
													  , "三、設立別：係指【公立、私立】大學校院等分類。"
													  , "四、學校類別：係指【一般大學、技專校院】等。"
													  , "五、學校名稱：係指【學校校名】。"
													  , "六、學制班別(日間)：係指日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
													  ,"七、科目類別：係指學校每一學期課程【專業科目；通識科目；共同科目】等類型，其中："
													  ,"(1) 專業科目：係指學校各系所專業領域科目，包括實習課。"
													  ,"(2) 通識科目：係指學校各系所為培養學生基本素養之科目。"
													  ,"(3) 共同科目：係指學校為培養學生具備服務學習之精神所安排之服務、勞動課程。"
													  ,"八、必選修：係指學校每一學期課程【必修課；選修課】等類型。"
													  ,"九、課程類別：係指學校每一學期課程【必修課；選修課；通識/共同課】等類型。"
													  ,"十、每期課程開課數：係指學校每一期課程開課數。"
													  ,"十一、課程數-上課人數達100至199人：係指學校每一學期開設之課程數中，該課程之實際上課人數達100至199人之課程數。"
													  ,"十二、課程數-上課人數達200人以上：係指學校每一學期開設之課程數中，該課程之實際上課人數達200人以上之課程數。"
													  ,"十三、資料來源：資料由【教育部高教司大學課程網】、【教育部技職司技專課程網】提供，每年3月及10月統計前一學期資料。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
						,"學制班別(日間)"
						,"科目類別"
						,"必選修"
						,"每學期課程開課數"
						,"課程數-上課人數達100至199人"
						,"課程數-上課人數達200人以上"
						};
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME",
						"HEIP_SYSTEM_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"


				};
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "校4.日間學士班以下學校課程授課人數及其比率-以「校」統計";
		}
	}
}
