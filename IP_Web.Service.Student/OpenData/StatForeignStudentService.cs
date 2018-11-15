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
    public class StatForeignStudentService : ServiceBase<StatForeignStudentViewModel, OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW, StatForeignStudent>, IStatForeignStudentService
    {
        public StatForeignStudentService()
            : this(new StatForeignStudent())
        {

        }
        public StatForeignStudentService(StatForeignStudent obj)
            : base(obj)
        { }

        public override IResult Validation(StatForeignStudentViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<StatForeignStudentViewModel> ReadData(Expression<Func<OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<StatForeignStudentViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("StatForeignStudentStatisticsReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new StatForeignStudentViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,
        //                         SEMESTER = opendataStudent.SEMESTER,
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                         ISCED_ID = opendataStudent.ISCED_ID,
        //                         HEIP_SYSTEM_ID = opendataStudent.HEIP_SYSTEM_ID,
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
        //                         ISCED_NAME = opendataStudent.ISCED_NAME,
        //                         HEIP_SYSTEM_NAME = opendataStudent.HEIP_SYSTEM_NAME,
        //                         D_5_COUNT = (int)opendataStudent.D_5_COUNT,
        //                         D_6_COUNT = (int)opendataStudent.D_6_COUNT,
        //                         D_7_COUNT = (int)opendataStudent.D_7_COUNT,
        //                         D_8_COUNT = opendataStudent.D_8_COUNT.Value,
        //                         ACTIVE = opendataStudent.ACTIVE,
        //                         SORTING_CODE = (int)opendataStudent.SORTING_CODE,
        //                     }).OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)
        //                     .ThenBy(x => x.SEMESTER)
        //                     .ThenBy(x => x.ISCED_ID)
        //                     .ThenBy(x => x.SORTING_CODE).AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<StatForeignStudentViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<StatForeignStudentViewModel> GetAll(Expression<Func<OPENDATA_STAT_FOREIGN_STUDENT_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override StatForeignStudentViewModel GetSingle(string pk)
        {
            StatForeignStudentViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
													  , "五、系所名稱：係指【學校系、所、學位學程】之名稱。"
													  , "六、學制班別(日間)：係指日間【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
													  , "七、境外學位生數："
													  , "1.本表境外學位生數：包括學校【外國學生、僑生、港澳生、大陸地區】學位生之【男、女】加總。"
													  , "2.外國學生：(1) 外國學生：係指未具僑生身分，依「外國學生來臺就學辦法」入學，並具正式學籍之外國學生。(2) 雙聯學制外國學生係指國內各大學校院透過與國外大學建立學術合作關係簽訂合作合約，並符合「大學辦理國外學歷採認辦法」之相關規定者，且於二校當地修習學分數，累計須各達獲頒學位所需總學分數之1/3以上，同時符合「大學辦理國外學歷採認辦法」第6條修讀期間之規定，並由二校各頒或共頒合乎各校所遵行之教育法令之學位。"
													  , "3.僑生：係指符合「僑生回國就學及輔導辦法」入學並具正式學籍之僑生，不包括國立臺灣師範大學僑生先修部人數。"
													  , "4.港澳生：係指依「香港澳門居民來臺就學辦法」入學並具正式學籍之港澳學生。"
													  , "5.大陸地區來臺學位生：係指依「大陸地區人民來臺就讀專科以上學校辦法」入學並具正式學籍之大陸地區學生。"
													  , "八、境外學位生數之在學比率：係指學校【日間學制境外學生人數】占【日間學制在學學生數】之比率。"
													  , "九、資料來源：資料由【教育部統計處】提供，以每年10月15日為統計基準日，其中外國學生（含雙聯學制生）、僑生、港澳生資料由「全國大專校院境外生資料管理資訊系統」產出；大陸地區來臺學位生數由「大學校院招收大陸地區學生聯合招生委員會」產出。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別(日間)", "境外學位生數小計"
					, "境外學位生數男", "境外學位生數女","境外學位生數之在學比率" };
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME"
						, "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT"};
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "學3-1.境外學位生數及其在學比率-以「系(所)」統計";
		}
	}
}
