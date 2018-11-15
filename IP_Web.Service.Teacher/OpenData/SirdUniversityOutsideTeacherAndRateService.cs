using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Teacher.OpenData;
using IP_Web.Service.Base.BaseModel;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Teacher.OpenData.Interface;
using IP_Web.Service.Teacher.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Teacher.OpenData
{
    public class SirdUniversityOutsideTeacherAndRateService : ServiceBase<SirdUniversityOutsideTeacherAndRateViewModel, OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_TEACHER_AND_RATE_REPORT_VIEW, SirdUniversityOutsideTeacherAndRate>, ISirdUniversityOutsideTeacherAndRateService
	{
        public SirdUniversityOutsideTeacherAndRateService()
            : this(new SirdUniversityOutsideTeacherAndRate())
        {

        }
        public SirdUniversityOutsideTeacherAndRateService(SirdUniversityOutsideTeacherAndRate obj)
            : base(obj)
        { }

        public override IResult Validation(SirdUniversityOutsideTeacherAndRateViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<SirdUniversityOutsideTeacherAndRateViewModel> ReadData(Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_TEACHER_AND_RATE_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<SirdUniversityOutsideTeacherAndRateViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdUniversityOutsideTeacherAndRateViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_TEACHER_AND_RATE_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new SirdUniversityOutsideTeacherAndRateViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,                                 
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
        //                         D_5_COUNT = opendataStudent.D_5_COUNT.Value,
        //                         D_6_COUNT = opendataStudent.D_6_COUNT.Value,
        //                         D_7_COUNT = opendataStudent.D_7_COUNT.Value,
        //                         D_8_COUNT = opendataStudent.D_8_COUNT.Value,
        //                         D_9_COUNT = opendataStudent.D_9_COUNT.Value,
								// D_10_COUNT = opendataStudent.D_10_COUNT.Value,
								// D_11_COUNT = opendataStudent.D_11_COUNT.Value,
								// //D_12_COUNT = opendataStudent.D_12_COUNT.Value,
								// //D_13_COUNT = opendataStudent.D_13_COUNT.Value,
								// //D_14_COUNT = opendataStudent.D_14_COUNT.Value,
								// //D_15_COUNT = opendataStudent.D_15_COUNT.Value,
								// //D_16_COUNT = opendataStudent.D_16_COUNT.Value,
								// //D_17_COUNT = opendataStudent.D_17_COUNT.Value,
								// ACTIVE = opendataStudent.ACTIVE
        //                     }).OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)                             
        //                     .AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<SirdUniversityOutsideTeacherAndRateViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<SirdUniversityOutsideTeacherAndRateViewModel> GetAll(Expression<Func<OPENDATA_T_SIRD_UNIVERSITY_OUTSIDE_TEACHER_AND_RATE_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override SirdUniversityOutsideTeacherAndRateViewModel GetSingle(string pk)
        {
			SirdUniversityOutsideTeacherAndRateViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items = {" "
													  , "統計說明"
													  , "一、學年度：係指【學年度】為篩選條件。"
													  , "二、設立別：係指【公立、私立】大學校院等分類。"
													  , "三、學校類別：係指【一般大學、技專校院】等。"
													  , "四、學校名稱：係指【學校校名】。"
													  , "五、專任教師數(不含其他教師)：係指學校依「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「專科學校專業及技術教師遴聘辦法」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師人數，包括任教中、帶職帶薪、留職停薪及借調到政府單位之專任教師，但不包括借調至他校或民間之專任教師及其他教師(軍訓教官、護理教師)等。"
													  , "六、編制外專任教師數(不包括其他教師)：係指學校依相關規定「聘任」之專任編制外教師人數，包括專案教學人員、專業技術人員及專業技術教師等類教師，但不包括其他教師(軍訓教官、護理教師)，並按學校「聘任」之【教授；副教授；助理教授；講師(聘書職級)】職級呈現。"
													  , "七、編制外專任教師數之比率：係指學校【編制外專任教師數(不包括其他教師)】占【專任教師數(不含其他教師)】之比率。"
													  , "八、資料來源：資料由【教育部人事處】、【教育部高教司】、【教育部技職司】提供，並以每年10月15日為統計基準日。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱"
						, "專任教師數"
						, "編制外專任教師數-總數", "編制外專任教師數-教授", "編制外專任教師數-副教授", "編制外專任教師數-助理教授", "編制外專任教師數-講師"
						//, "編制外專任教師數-專案教學人員小計", "編制外專任教師數-專案教學人員教授", "編制外專任教師數-專案教學人員副教授", "編制外專任教師數-專案教學人員助理教授", "編制外專任教師數-專案教學人員講師"
						//, "編制外專任教師數-專業技術人員小計", "編制外專任教師數-專業技術人員教授", "編制外專任教師數-專業技術人員副教授", "編制外專任教師數-專業技術人員助理教授", "編制外專任教師數-專業技術人員講師"
						, "編制外專任教師數之比率"
				};

			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
						,  "D_5_COUNT"
						,  "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT", "D_10_COUNT"
						, "D_11_COUNT"
						//, "D_12_COUNT", "D_13_COUNT" , "D_14_COUNT" , "D_15_COUNT" , "D_16_COUNT" 
						//, "D_17_COUNT"
				};
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "教10. 編制外專任教師數及其比率-以「校」統計";
		}
	}
}
