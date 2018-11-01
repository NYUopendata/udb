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
    public class StatGraduateStudentService : ServiceBase<StatGraduateStudentViewModel, OPENDATA_STAT_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW, StatGraduateStudent>, IStatGraduateStudentService
    {
        public StatGraduateStudentService()
            : this(new StatGraduateStudent())
        {

        }
        public StatGraduateStudentService(StatGraduateStudent obj)
            : base(obj)
        { }

        public override IResult Validation(StatGraduateStudentViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        private List<StatGraduateStudentViewModel> ReadData(Expression<Func<OPENDATA_STAT_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            List<StatGraduateStudentViewModel> resultTable;
            using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("StatGraduateStudentStatisticsReportViewModel"))
            {
                var query = (from opendataStudent in db.OPENDATA_STAT_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW.Where(whereCondition)
                                 //where opendataStudent.ACTIVE.Equals("Y") 
                             select new StatGraduateStudentViewModel()
                             {
                                 YEAR = opendataStudent.YEAR,
                                 SEMESTER = opendataStudent.SEMESTER,
                                 UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
                                 UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
                                 BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
                                 UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
                                 ISCED_ID = opendataStudent.ISCED_ID,
                                 HEIP_SYSTEM_ID = opendataStudent.HEIP_SYSTEM_ID,
                                 BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
                                 UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
                                 UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
                                 ISCED_NAME = opendataStudent.ISCED_NAME,
                                 HEIP_SYSTEM_NAME = opendataStudent.HEIP_SYSTEM_NAME,
								 COLLEGE = opendataStudent.COLLEGE,
								 D_6_COUNT = opendataStudent.D_6_COUNT.Value,
                                 D_7_COUNT = opendataStudent.D_7_COUNT.Value,
                                 D_8_COUNT = opendataStudent.D_8_COUNT.Value,
								 D_9_COUNT = opendataStudent.D_9_COUNT,
								 D_10_COUNT = opendataStudent.D_10_COUNT,
								 D_11_COUNT = opendataStudent.D_11_COUNT,
								 D_12_COUNT = opendataStudent.D_12_COUNT,
								 D_13_COUNT = opendataStudent.D_13_COUNT,
								 D_14_COUNT = opendataStudent.D_14_COUNT,
								 D_15_COUNT = opendataStudent.D_15_COUNT,

								 ACTIVE = opendataStudent.ACTIVE,
                                 SORTING_CODE = (int)opendataStudent.SORTING_CODE,
                             }).OrderBy(x => x.YEAR)
                             .ThenBy(x => x.UNIVERSITY_ID)
                             .ThenBy(x => x.SEMESTER)
                             .ThenBy(x => x.ISCED_ID)
                             .ThenBy(x => x.SORTING_CODE).AsNoTracking();
                resultTable = query.ToList();
                db.Dispose();
            }

            return resultTable.ToList();
        }

        public override List<StatGraduateStudentViewModel> GetAll()
        {
            return ReadData(x => x.ACTIVE.Equals("Y"));
        }

        public override List<StatGraduateStudentViewModel> GetAll(Expression<Func<OPENDATA_STAT_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        {
            return ReadData(whereCondition);
        }

        public override StatGraduateStudentViewModel GetSingle(string pk)
        {
            StatGraduateStudentViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }
		
		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{			
			if (IsAuthenticated)
			{
				string[] arStats_Items_new = {" "
													  , "統計說明"
													  , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
													  , "二、設立別：係指【公立、私立】大學校院等分類。"
													  , "三、學校類別：係指【一般大學、技專校院】等。"
													  , "四、學校名稱：係指【學校校名】。"
													  , "五、學院/學群(108.01公布)：係指學校學系(所、學位學程)之歸屬【學院/學群】別，惟學校「各學院」歸屬系(所、學位學程)無一致性標準化歸類，故本表係依學校歸類呈現。"
													  , "六、系所名稱：係指【學校系、所、學位學程】之名稱。"
													  , "七、學制班別：係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
													  , "八、畢業生數：係指前一學年度之畢業學生【男、女】總人數，且包括原住民畢業生、畢業僑生等。"
													  ,"九、畢業生取得輔系資格人數(108.01公布)：係指畢業生依據學校修讀輔系辦法等相關教務章則規定，完成修讀輔系資格條件，並於學位證書加註輔系名稱者。"
													  ,"十、畢業生取得雙主修資格人數(108.01公布)：係指畢業生依據學校修讀雙主修辦法等相關教務章則規定，完成修讀雙主修資格條件，並於學位證書加註雙主修名稱者。"
													  , "十一、資料來源：資料由【教育部統計處】、【教育部高教司大學校院校務資料庫】之「學20-1.畢業總學生人數表」、【教育部技職司技專校院校務資料庫】之「表4-1.畢業人數資料表」提供，並以每年10月統計前一學年度畢業生資訊。"
						};
				return  arStats_Items_new;
			}
			else
			{
				string[] arStats_Items_old = {" "
													  , "統計說明(未登入-舊)"
													  , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
													  , "二、設立別：係指【公立、私立】大學校院等分類。"
													  , "三、學校類別：係指【一般大學、技專校院】等。"
													  , "四、學校名稱：係指【學校校名】。"
													  , "五、學院/學群(108.01公布)：係指學校學系(所、學位學程)之歸屬【學院/學群】別，惟學校「各學院」歸屬系(所、學位學程)無一致性標準化歸類，故本表係依學校歸類呈現。"
													  , "六、系所名稱：係指【學校系、所、學位學程】之名稱。"
													  , "七、學制班別：係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
													  , "八、畢業生數：係指前一學年度之畢業學生【男、女】總人數，且包括原住民畢業生、畢業僑生等。"
													  ,"九、畢業生取得輔系資格人數(108.01公布)：係指畢業生依據學校修讀輔系辦法等相關教務章則規定，完成修讀輔系資格條件，並於學位證書加註輔系名稱者。"
													  ,"十、畢業生取得雙主修資格人數(108.01公布)：係指畢業生依據學校修讀雙主修辦法等相關教務章則規定，完成修讀雙主修資格條件，並於學位證書加註雙主修名稱者。"
													  , "十一、資料來源：資料由【教育部統計處】、【教育部高教司大學校院校務資料庫】之「學20-1.畢業總學生人數表」、【教育部技職司技專校院校務資料庫】之「表4-1.畢業人數資料表」提供，並以每年10月統計前一學年度畢業生資訊。"
						};
				return arStats_Items_old;
			}
						
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			if (IsAuthenticated)
			{
				string[] sheet_header =  {"學2-1.畢業生-以「系(所)」統計","學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","學院/學群","系所代碼", "系所名稱", "學制班別"
						, "畢業生數小計", "畢業生數男", "畢業生數女"
						, "畢業生取得輔系資格人數小計", "畢業生取得輔系資格人數男", "畢業生取得輔系資格人數女"
						, "畢業生取得雙主修資格人數小計", "畢業生取得雙主修資格人數男", "畢業生取得雙主修資格人數女"
				};
				return sheet_header;
			}
			else
			{
				string[] sheet_header =  {"學2-1.畢業生-以「系(所)」統計(未登入-舊)","學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","學院/學群","系所代碼", "系所名稱", "學制班別"
						, "畢業生數小計", "畢業生數男", "畢業生數女"
						, "畢業生取得輔系資格人數小計", "畢業生取得輔系資格人數男", "畢業生取得輔系資格人數女"
						, "畢業生取得雙主修資格人數小計", "畢業生取得雙主修資格人數男", "畢業生取得雙主修資格人數女"
				};
				return sheet_header;
			}
		
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			if (IsAuthenticated)
			{
				string[] columnList = { "YEAR(未登入-舊)", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","COLLEGE","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME"
						, "D_6_COUNT", "D_7_COUNT", "D_8_COUNT"
						, "D_9_COUNT", "D_10_COUNT", "D_11_COUNT"
						, "D_12_COUNT", "D_13_COUNT", "D_14_COUNT"
				};
				return columnList;
			}
			else
			{
				string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","COLLEGE","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME"
						, "D_6_COUNT", "D_7_COUNT", "D_8_COUNT"
						, "D_9_COUNT", "D_10_COUNT", "D_11_COUNT"
						, "D_12_COUNT", "D_13_COUNT", "D_14_COUNT"
				};
				return columnList;
			}			
		}
	}
}
