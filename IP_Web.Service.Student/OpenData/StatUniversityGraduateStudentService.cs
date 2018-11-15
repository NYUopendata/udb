using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Student.OpenData;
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
    public class StatUniversityGraduateStudentService : ServiceBase<StatUniversityGraduateStudentViewModel, OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW, StatUniversityGraduateStudent>, IStatUniversityGraduateStudentService
    {
        public StatUniversityGraduateStudentService()
            : this(new StatUniversityGraduateStudent())
        {

        }
        public StatUniversityGraduateStudentService(StatUniversityGraduateStudent obj)
            : base(obj)
        { }

        public override IResult Validation(StatUniversityGraduateStudentViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<StatUniversityGraduateStudentViewModel> ReadData(Expression<Func<OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<StatUniversityGraduateStudentViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("StatUniversityGraduateStudentStatisticsReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new StatUniversityGraduateStudentViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,
        //                         SEMESTER = opendataStudent.SEMESTER,
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                        // ISCED_ID = opendataStudent.ISCED_ID,
        //                         HEIP_SYSTEM_ID = opendataStudent.HEIP_SYSTEM_ID,
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
        //                        // ISCED_NAME = opendataStudent.ISCED_NAME,
        //                         HEIP_SYSTEM_NAME = opendataStudent.HEIP_SYSTEM_NAME,
        //                         D_6_COUNT = opendataStudent.D_6_COUNT.Value,
        //                         D_7_COUNT = opendataStudent.D_7_COUNT.Value,
        //                         D_8_COUNT = opendataStudent.D_8_COUNT.Value,
								// D_9_COUNT = opendataStudent.D_9_COUNT,
								// D_10_COUNT = opendataStudent.D_10_COUNT,
								// D_11_COUNT = opendataStudent.D_11_COUNT,
								// D_12_COUNT = opendataStudent.D_12_COUNT,
								// D_13_COUNT = opendataStudent.D_13_COUNT,
								// D_14_COUNT = opendataStudent.D_14_COUNT,
								// D_15_COUNT = opendataStudent.D_15_COUNT,
								// ACTIVE = opendataStudent.ACTIVE,
        //                         SORTING_CODE = (int)opendataStudent.SORTING_CODE,
        //                     }).OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)
        //                     .ThenBy(x => x.SEMESTER)
        //                     //.ThenBy(x => x.ISCED_ID)
        //                     .ThenBy(x => x.SORTING_CODE).AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<StatUniversityGraduateStudentViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<StatUniversityGraduateStudentViewModel> GetAll(Expression<Func<OPENDATA_STAT_S_UNIVERSITY_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override StatUniversityGraduateStudentViewModel GetSingle(string pk)
        {
            StatUniversityGraduateStudentViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			if (IsAuthenticated)
			{
				string[] arStats_Items =  {" "
													  , "統計說明"
													  , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
													  , "二、設立別：係指【公立、私立】大學校院等分類。"
													  , "三、學校類別：係指【一般大學、技專校院】等。"
													  , "四、學校名稱：係指【學校校名】。"
													  , "五、學制班別：係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
													  , "六、畢業生數：係指前一學年度之畢業學生【男、女】總人數，亦即畢業於學校之正式學籍本國學生(含原住民)、外國學生、大陸地區來臺就讀學生、僑生、港澳生等畢業男、女生學生人數。"
													  ,"七、畢業生取得輔系資格人數(108.01公布)：係指畢業生依據學校修讀輔系辦法等相關教務章則規定，完成修讀輔系資格條件，並於學位證書加註輔系名稱之男、女生人數。"
													  ,"八、畢業生取得雙主修資格人數(108.01公布)：係指畢業生依據學校修讀雙主修辦法等相關教務章則規定，完成修讀雙主修資格條件，並於學位證書加註雙主修名稱之男、女生人數。"
													  , "九、資料來源：資料由【教育部統計處】、【教育部高教司大學校院校務資料庫】之「學20-1.畢業總學生人數表」、【教育部技職司技專校院校務資料庫】之「表4-1.畢業人數資料表」提供，並以每年10月統計前一學年度畢業生資訊。"

						};
				return arStats_Items;
			}
			else
			{
				string[] arStats_Items =  {" "
													  , "統計說明"
													  , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
													  , "二、設立別：係指【公立、私立】大學校院等分類。"
													  , "三、學校類別：係指【一般大學、技專校院】等。"
													  , "四、學校名稱：係指【學校校名】。"
													  , "五、學制班別：係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
													  , "六、畢業生數：係指前一學年度之畢業學生【男、女】總人數，且包括原住民畢業生、畢業僑生等。"
													  , "七、資料來源：資料由【教育部統計處】、【教育部高教司大學校院校務資料庫】、【教育部技職司技專校院校務資料庫】提供，並以每年10月統計前一學年度畢業生資訊。"

						};
				return arStats_Items;
			}
		
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			if (IsAuthenticated)
			{
				string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱",  "學制班別"
						, "畢業生數小計", "畢業生數男", "畢業生數女"
						, "畢業生取得輔系資格人數小計", "畢業生取得輔系資格人數男", "畢業生取得輔系資格人數女"
						, "畢業生取得雙主修資格人數小計", "畢業生取得雙主修資格人數男", "畢業生取得雙主修資格人數女"
				};
				return sheet_header;
			}
			else
			{
				string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱",  "學制班別", "畢業生數小計"
					, "畢業生數男", "畢業生數女" };
				return sheet_header;
			}
			
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			if (IsAuthenticated)
			{
				string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "HEIP_SYSTEM_NAME"
						, "D_6_COUNT", "D_7_COUNT", "D_8_COUNT","D_9_COUNT","D_10_COUNT","D_11_COUNT","D_12_COUNT","D_13_COUNT","D_14_COUNT"};
				return columnList;
			}
			else
			{
				string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "HEIP_SYSTEM_NAME"
						, "D_6_COUNT", "D_7_COUNT", "D_8_COUNT"};
				return columnList;
			}
			
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "學2-2.畢業生數-以「校(含學制班別)」統計";
		}
	}
}
