using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Student.OpenData.Interface;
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
    public class SirdProlongedStudyStudentService : ServiceBase<SirdProlongedStudyStudentViewModel, OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW, SirdProlongedStudyStudent>, ISirdProlongedStudyStudentService
    {
        public SirdProlongedStudyStudentService()
            : this(new SirdProlongedStudyStudent())
        {

        }
        public SirdProlongedStudyStudentService(SirdProlongedStudyStudent obj)
            : base(obj)
        { }

        public override IResult Validation(SirdProlongedStudyStudentViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<SirdProlongedStudyStudentViewModel> ReadData(Expression<Func<OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<SirdProlongedStudyStudentViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdProlongedStudyStudentViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new SirdProlongedStudyStudentViewModel()
        //                     {
        //                         Year = opendataStudent.Year,
        //                         //Semester = opendataStudent.Semester,
        //                         University_ID = opendataStudent.University_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                         Department_ID = opendataStudent.Department_ID,
        //                         HEIP_SYSTEM_ID = opendataStudent.HEIP_SYSTEM_ID,
        //                         // AREA_ID = opendataStudent.AREA_ID,
        //                         University_Kind = opendataStudent.University_Kind,
        //                         University_Type = opendataStudent.University_Type,
        //                         University_Name = opendataStudent.University_Name,                                
        //                         Department_Name = opendataStudent.Department_Name,
        //                         System_Name = opendataStudent.System_Name,
        //                         Gender=opendataStudent.Gender,
        //                         Gender_ID=opendataStudent.Gender_ID,
        //                         Factor_count = opendataStudent.Factor_count,
        //                         Factor1 = opendataStudent.Factor1,
        //                         Factor2 = opendataStudent.Factor2,
        //                         Factor3 = opendataStudent.Factor3,
        //                         Factor4 = opendataStudent.Factor4,
        //                         Factor5 = opendataStudent.Factor5,
        //                         Factor6 = opendataStudent.Factor6,
        //                         Factor7 = opendataStudent.Factor7,
								// Factor8 = opendataStudent.Factor8,
								// ACTIVE = opendataStudent.ACTIVE,
        //                         SORTING_CODE = opendataStudent.SORTING_CODE.Value,
        //                     }).OrderBy(x => x.Year)
        //                     .ThenBy(x => x.University_ID)
        //                     .ThenBy(x => x.Department_ID)
        //                     .ThenBy(x => x.SORTING_CODE)
        //                     .AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<SirdProlongedStudyStudentViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<SirdProlongedStudyStudentViewModel> GetAll(Expression<Func<OPENDATA_SIRD_S_PROLONGED_STUDY_STUDENTS_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override SirdProlongedStudyStudentViewModel GetSingle(string pk)
        {
            SirdProlongedStudyStudentViewModel model = this.GetAll(x => x.University_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			if (IsAuthenticated)
			{
				string[] arStats_Items =  {" "
													, "統計說明"
													, "一、學年度：係指【學年度】為篩選條件。"
													, "二、設立別：係指【公立、私立】大學校院等分類。"
													, "三、學校類別：係指【一般大學、技專校院】等。"
													, "四、學校名稱：係指【學校校名】。"
													, "六、系所名稱：係指【學校系、所、學位學程】之名稱。"
													, "七、學制班別：係指日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
													,"八、性別：係指學生性別【男、女】。"
													,"九、申請延長修業年限因素之學生人數："
													,"	1.	本表「申請延長修業年限之學生數」係指具正式學籍在學學生人數經學校依校內學則與相關教務章則規定核准得超過「一般修業期限」之延長修業年限主，將列計為延修生數。"
													,"2.  學生申請延長修業之因素，包括："
													,"(1) 因畢業學分未修滿因素，包括轉學生、轉系生、因休學而復學者。"
													,"(2) 因未通過畢業門檻(條件)因素：係指學生已修讀完畢業學分，但因畢業論文或畢業門檻之語文檢測或證照考試或實習或服務學習…等未完成，而申請延長修業年限。"
													,"(3) 因修讀雙主修因素：係指學生因修讀雙主修其他學系。"
													,"(4) 因修讀輔系因素：係指學生因修讀輔系其他學系。"
													,"(5) 因修讀跨校學位因素：係指學生因修讀國內跨校學位。"
													,"(6) 因出國學習因素：係指學生因出國當交換學生、交流訪問及雙聯學制等因素。"
													,"(7)	因修讀教育學程(學分學程)因素：係指學生因修讀教育學程或其他學分學程等因素。(107學年度增蒐)"
													,"(8) 其他因素：因病、因個人因素或非屬上述原因者歸之。"
													,"十、資料來源  ：  資料由【教育部高教司大學校院校務資料庫】之「學26.日間學制學士班(含副學士)學生延長修業年限統計表」、【教育部技職司技專校院校務資料庫】之「表4-4-2.學生延長修業年限統計表」提供，並以每年10月15日為統計基準日。"

						};
				return arStats_Items;
			}
			else //未登入輸出舊參數
			{
				string[] arStats_Items =  {" "
													, "統計說明"
													, "一、學年度：係指【學年度】為篩選條件。"
													, "二、設立別：係指【公立、私立】大學校院等分類。"
													, "三、學校類別：係指【一般大學、技專校院】等。"
													, "四、學校名稱：係指【學校校名】。"
													, "六、系所名稱：係指【學校系、所、學位學程】之名稱。"
													, "七、學制班別：係指日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
													,"八、性別：係指學生性別【男、女】。"
													,"九、申請延長修業年限因素之學生人數："
													,"	1.	本表「申請延長修業年限之學生數」係指具正式學籍在學學生人數經學校依校內學則與相關教務章則規定核准得超過「一般修業期限」之延長修業年限主，將列計為延修生數。"
													,"2.  學生申請延長修業之因素，包括："
													//,"(1) 因畢業學分未修滿因素，包括轉學生、轉系生、因休學而復學者。"
													//,"(2) 因未通過畢業門檻(條件)因素：係指學生已修讀完畢業學分，但因畢業論文或畢業門檻之語文檢測或證照考試或實習或服務學習…等未完成，而申請延長修業年限。"
													,"(1) 因畢業學分未修滿因素。"
													,"(2) 因未通過畢業門檻(條件)因素：係指學生已修讀完畢業學分，但因畢業論文或畢業門檻之語文檢測或證照考試或實習或服務學習…等未完成，而申請延長修業年限。"

													,"(3) 因修讀雙主修因素：係指學生因修讀雙主修其他學系。"
													,"(4) 因修讀輔系因素：係指學生因修讀輔系其他學系。"
													,"(5) 因修讀跨校學位因素：係指學生因修讀國內跨校學位。"
													,"(6) 因出國學習因素：係指學生因出國當交換學生、交流訪問及雙聯學制等因素。"
													//,"(7)	因修讀教育學程(學分學程)因素：係指學生因修讀教育學程或其他學分學程等因素。(107學年度增蒐)"
													//,"(8) 其他因素：因病、因個人因素或非屬上述原因者歸之。"
													//,"十、資料來源  ：  資料由【教育部高教司大學校院校務資料庫】之「學26.日間學制學士班(含副學士)學生延長修業年限統計表」、【教育部技職司技專校院校務資料庫】之「表4-4-2.學生延長修業年限統計表」提供，並以每年10月15日為統計基準日。"
													,"(7) 其他因素：係指非屬上述原因者歸之。"
													,"十、資料來源  ：  資料由【教育部高教司大學校院校務資料庫】、【教育部技職司技專校院校務資料庫】提供，並以每年10月15日為統計基準日。"

						};
				return arStats_Items;
			}
		
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			if (IsAuthenticated)
			{
				string[] sheet_header =  {
					"學4.日間學士班以下申請延長修業年限之延修生數-以「系(所)」統計"
					,"學年度"/*,"學期"*/, "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別", "性別"
					, "申請延長修業年限因素之學生人數-小計"
					,"申請延長修業年限因素之學生人數-因畢業學分未修滿因素"
					,"申請延長修業年限因素之學生人數-因未通過畢業門檻(條件)因素"
					,"申請延長修業年限因素之學生人數-因修讀雙主修因素"
					,"申請延長修業年限因素之學生人數-因修讀輔系因素"
					,"申請延長修業年限因素之學生人數-因修讀跨校學位因素"
					,"申請延長修業年限因素之學生人數-因出國學習因素"
					,"申請延長修業年限因素之學生人數-因修讀教育學程(學分學程)因素"
					,"申請延長修業年限因素之學生人數-其他因素"};
				return sheet_header;
			}
			else//未登入
			{
				string[] sheet_header =  {
					ExportSheetFormName(IsAuthenticated)
					,"學年度"/*,"學期"*/, "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別", "性別"
					, "申請延長修業年限因素之學生人數-小計"
					,"申請延長修業年限因素之學生人數-因畢業學分未修滿因素"
					,"申請延長修業年限因素之學生人數-因未通過畢業門檻(條件)因素"
					,"申請延長修業年限因素之學生人數-因修讀雙主修因素"
					,"申請延長修業年限因素之學生人數-因修讀輔系因素"
					,"申請延長修業年限因素之學生人數-因修讀跨校學位因素"
					//,"申請延長修業年限因素之學生人數-因出國學習因素"
					//,"申請延長修業年限因素之學生人數-因修讀教育學程(學分學程)因素"
					,"申請延長修業年限因素之學生人數-其他因素"};
				return sheet_header;
			}
			
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "Year"/*,"Semester"*/, "University_Kind", "University_Type","University_ID", "University_Name"
						,"Department_ID", "Department_Name", "System_Name", "Gender"
						, "Factor_count", "Factor1", "Factor2", "Factor3", "Factor4", "Factor5"
						 //, "Factor6", "Factor8", "Factor7"
						 , "Factor6", "Factor7"
				};
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "學4.日間學士班以下申請延長修業年限之延修生數-以「系(所)」統計";
		}
	}
}
