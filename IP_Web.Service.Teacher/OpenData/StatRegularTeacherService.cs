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
    public class StatRegularTeacherService : ServiceBase<StatRegularTeacherViewModel, OPENDATA_STAT_REGULAR_TEACHER_STATISTICS_REPORT_VIEW, StatRegularTeacher>, IStatRegularTeacherService
    {
        public StatRegularTeacherService()
            : this(new StatRegularTeacher())
        {

        }
        public StatRegularTeacherService(StatRegularTeacher obj)
            : base(obj)
        { }

        public override IResult Validation(StatRegularTeacherViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<StatRegularTeacherViewModel> ReadData(Expression<Func<OPENDATA_STAT_REGULAR_TEACHER_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<StatRegularTeacherViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("StatRegularTeacherStatisticsReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_STAT_REGULAR_TEACHER_STATISTICS_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new StatRegularTeacherViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,
        //                         SEMESTER = opendataStudent.SEMESTER,
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                         ISCED_ID = opendataStudent.ISCED_ID,
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
        //                         ISCED_NAME = opendataStudent.ISCED_NAME,
        //                         D_5_COUNT = (int)opendataStudent.D_5_COUNT,
        //                         D_6_COUNT = (int)opendataStudent.D_6_COUNT,
        //                         D_7_COUNT = (int)opendataStudent.D_7_COUNT,
        //                         D_8_COUNT = (int)opendataStudent.D_8_COUNT,
        //                         D_9_COUNT = (int)opendataStudent.D_9_COUNT,
        //                         D_10_COUNT = (int)opendataStudent.D_10_COUNT,
        //                         D_11_COUNT = (int)opendataStudent.D_11_COUNT,
        //                         D_12_COUNT = (int)opendataStudent.D_12_COUNT,
        //                         D_13_COUNT = (int)opendataStudent.D_13_COUNT,
        //                         D_14_COUNT = (int)opendataStudent.D_14_COUNT,
        //                         D_15_COUNT = (int)opendataStudent.D_15_COUNT,
        //                         D_16_COUNT = (int)opendataStudent.D_16_COUNT,
        //                         D_17_COUNT = (int)opendataStudent.D_17_COUNT,
        //                         D_18_COUNT = (int)opendataStudent.D_18_COUNT,
        //                         D_19_COUNT = (int)opendataStudent.D_19_COUNT,
        //                         D_20_COUNT = (int)opendataStudent.D_20_COUNT,
        //                         D_21_COUNT = (int)opendataStudent.D_21_COUNT,
        //                         D_22_COUNT = (int)opendataStudent.D_22_COUNT,
        //                         D_23_COUNT = (int)opendataStudent.D_23_COUNT,
        //                         ACTIVE = opendataStudent.ACTIVE
        //                     }).OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)
        //                     .ThenBy(x => x.SEMESTER)
        //                     .ThenBy(x => x.ISCED_ID).AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<StatRegularTeacherViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<StatRegularTeacherViewModel> GetAll(Expression<Func<OPENDATA_STAT_REGULAR_TEACHER_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override StatRegularTeacherViewModel GetSingle(string pk)
        {
            StatRegularTeacherViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
													  , "五、單位名稱：係指【學校院、系、所、學位學程、行政單位部門、處、室、各中心】之名稱。"
													  , "六、專任教師數 ："
													  , "1.	專任教師：係指學校依據「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師【男、女】人數，包括任教中、帶職帶薪、留職停薪及借調到政府單位之專任教師，但不包括借調至他校或民間之專任教師。"
													  , "2.  各職級專任教師數：係指學校依相關規定「聘任」之專任【教授、副教授、助理教授、講師、其他教師】等職級之【男、女】人數。"
													  , "3.  其他教師：係指學校專任軍訓教官、護理教師、運動教練、86年3月21日前之助教、護理臨床指導教師及其他不具有教授、副教授、助理教授、講師等名義之教師。另資料自106學年起包括運動教練。"
													  , "七、專任助理教授以上人數 ： 係指學校依相關規定聘任之專任【教授、副教授、助理教授】之教師人數加總。"
													  , "八、專任講師以上人數 ：  係指學校依相關規定聘任之專任【教授、副教授、助理教授、講師】之教師人數加總。"
													  , "九、資料來源  ： 資料由【教育部統計處】提供，以每年10月15日為統計基準日。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","單位代碼", "單位名稱", "教師總數", "教師總數男"
					, "教師總數女", "教授男","教授女","副教授男","副教授女","助理教授男","助理教授女","講師男","講師女"
					,"其他教師男","其他教師女","專任助理教授以上總人數","專任助理教授以上總人數男","專任助理教授以上總人數女"
					,"專任講師以上總人數","專任講師以上總人數男","專任講師以上總人數女"
				};
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR","BUILD_TYPE_NAME","UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME"
						,"D_5_COUNT","D_6_COUNT","D_7_COUNT","D_8_COUNT","D_9_COUNT","D_10_COUNT","D_11_COUNT","D_12_COUNT","D_13_COUNT"
										  ,"D_14_COUNT","D_15_COUNT","D_16_COUNT","D_17_COUNT","D_18_COUNT","D_19_COUNT","D_20_COUNT","D_21_COUNT","D_22_COUNT"
										  ,"D_23_COUNT"
									   };
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "教1-1.專任教師數-以「系(所)」統計";
		}
	}
}
