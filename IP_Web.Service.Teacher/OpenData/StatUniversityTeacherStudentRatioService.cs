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
    public class StatUniversityTeacherStudentRatioService : ServiceBase<StatUniversityTeacherStudentRatioViewModel, OPENDATA_STAT_T_UNIVERSITY_TEACHER_STUDENT_RATIO_REPORT_VIEW, StatUniversityTeacherStudentRatio>, IStatUniversityTeacherStudentRatioService
    {
        public StatUniversityTeacherStudentRatioService()
            : this(new StatUniversityTeacherStudentRatio())
        {

        }
        public StatUniversityTeacherStudentRatioService(StatUniversityTeacherStudentRatio obj)
            : base(obj)
        { }

        public override IResult Validation(StatUniversityTeacherStudentRatioViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<StatUniversityTeacherStudentRatioViewModel> ReadData(Expression<Func<OPENDATA_STAT_T_UNIVERSITY_TEACHER_STUDENT_RATIO_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<StatUniversityTeacherStudentRatioViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("StatUniversityTeacherStudentRatioStatisticsReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_STAT_T_UNIVERSITY_TEACHER_STUDENT_RATIO_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new StatUniversityTeacherStudentRatioViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,                                 
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,                                 
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
        //                         STUDENT_COUNT=opendataStudent.STUDENT_COUNT.Value,
        //                         TEACHER_COUNT=opendataStudent.TEACHER_COUNT.Value,
        //                         RATIO=opendataStudent.RATIO.Value,
                                
        //                         ACTIVE = opendataStudent.ACTIVE
        //                     }).OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID).AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<StatUniversityTeacherStudentRatioViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<StatUniversityTeacherStudentRatioViewModel> GetAll(Expression<Func<OPENDATA_STAT_T_UNIVERSITY_TEACHER_STUDENT_RATIO_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override StatUniversityTeacherStudentRatioViewModel GetSingle(string pk)
        {
            StatUniversityTeacherStudentRatioViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
													, "五、日間學制學生數"
													,"1.	學生數：係指資料包含資料標準日(10月15日)在學且有正式學籍之本國籍學生、僑生、外國籍學生與陸生在內；休退學、選讀生、學分班、交換生(非學位生)、保留入學資格或無學籍學生則不列入計算。"
													,"2.  日間學制：係指日間【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
													, "六、日間專任教師(含助教)："
													,"1.	專任教師：係指學校依據「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師人數，包括任教中、帶職帶薪、留職停薪及借調到政府單位之專任教師，但不包括借調至他校或民間之專任教師。"
													,"2.  日間學制專任教師數係指授課於日間學制【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】之專任教師人數；不含授課於進修學制(含在職)【二專(進修)、學士班(進修)、碩士班(在職)】之專任教師。"
													,"七、日間生師比：日間生師比：係指【日間學制學生】占【日間學制專任教師】之比率。"
													,"八、資料來源：資料由【教育部統計處】提供，以每年10月15日為統計基準日。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
					,"日間學生數","日間專任教師(含助教)", "日間生師比"
				};
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR","BUILD_TYPE_NAME","UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID","UNIVERSITY_NAME"
										  ,"STUDENT_COUNT","TEACHER_COUNT","RATIO"
									   };
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "教5.日間學制生師比-以「校」統計";
		}
	}
}
