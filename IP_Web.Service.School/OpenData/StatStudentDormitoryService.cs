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
    public class StatStudentDormitoryService : ServiceBase<StatStudentDormitoryViewModel, OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW, StatStudentDormitory>, IStatStudentDormitoryService
    {
        public StatStudentDormitoryService()
            : this(new StatStudentDormitory())
        {

        }
        public StatStudentDormitoryService(StatStudentDormitory obj)
            : base(obj)
        { }

        public override IResult Validation(StatStudentDormitoryViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<StatStudentDormitoryViewModel> ReadData(Expression<Func<OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<StatStudentDormitoryViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("StatStudentDormitoryReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new StatStudentDormitoryViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,                                
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
        //                         CITY_ID=opendataStudent.CITY_ID,
        //                         CITY=opendataStudent.CITY,
        //                         NUMBER_OF_APPLICANTS = opendataStudent.NUMBER_OF_APPLICANTS.Value,
        //                         OWNERS_RESIDENCE_TOTAL = opendataStudent.OWNERS_RESIDENCE_TOTAL.Value,
        //                         OWNERS_RESIDENCE_MALE = opendataStudent.OWNERS_RESIDENCE_MALE.Value,
        //                         OWNERS_RESIDENCE_FEMALE = opendataStudent.OWNERS_RESIDENCE_FEMALE.Value,
        //                         RENT_RESIDENCE_TOTAL = opendataStudent.RENT_RESIDENCE_TOTAL.Value,
        //                         RENT_RESIDENCE_MALE = opendataStudent.RENT_RESIDENCE_MALE.Value,
        //                         RENT_RESIDENCE_FEMALE = opendataStudent.RENT_RESIDENCE_FEMALE.Value,
        //                         RESIDENCE_PERCENT = opendataStudent.RESIDENCE_PERCENT.Value,
        //                         ACTIVE = opendataStudent.ACTIVE
        //                     })
        //                     .OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)
        //                     .AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<StatStudentDormitoryViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<StatStudentDormitoryViewModel> GetAll(Expression<Func<OPENDATA_STAT_U_STUDENT_DORMITORY_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override StatStudentDormitoryViewModel GetSingle(string pk)
        {
            StatStudentDormitoryViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[]  arStats_Items =   {" "
													  , "統計說明"
													  , "一、學年度：係指【學年度】為篩選條件。"
													  , "二、設立別：係指【公立、私立】大學校院等分類。"
													  , "三、學校類別：係指【一般大學、技專校院】等。"
													  , "四、學校名稱：係指【學校校名】。"
													  , "五、縣市別：係指宿舍位處之所屬縣市別。"
													  , "六、申請學校宿舍人數 ：係指具備正式學籍之學生正式向學校提出【申請學校宿舍之人數】。"
													  , "七、實際住宿學生人數 ："
													  , "1.	係指學生實際住學校【自有宿舍、租賃宿舍】之人數。"
													  , "2.  宿舍類別，包括："
													  , "(1) 學校自有宿舍：包括校內非BOT；校內BOT等類別填報，其中「校內BOT宿舍」係指依促參法規定學校委託民間興建營運之學生宿舍。"
													  , "(2) 學校租賃宿舍：係指學校向外機構承租宿舍(如學校向台糖、國泰建設、民間業主等承租建築提供給學生住宿)。"
													  , "八、學校提供住宿之比率：學校提供住宿之比率(D)：係指【學生實際住宿人數(B+C)】除以【申請學校宿舍人數(A)】。"
													  , "九、資料來源：資料由【教育部統計處】提供。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","縣市別"
						,"申請學校宿舍人數(A)","學生實際住宿情形-自有宿舍住宿人數-小計(B)","學生實際住宿情形-自有宿舍住宿人數-男","學生實際住宿情形-自有宿舍住宿人數-女"
						,"學生實際住宿情形-學校租賃宿舍住宿人數-小計(C)","學生實際住宿情形-學校租賃宿舍住宿人數-男","學生實際住宿情形-學校租賃宿舍住宿人數-女"
						,"學校提供住宿之比率D=(B+C)/A"
				};
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
						,"CITY"
						, "NUMBER_OF_APPLICANTS", "OWNERS_RESIDENCE_TOTAL"
						, "OWNERS_RESIDENCE_MALE", "OWNERS_RESIDENCE_FEMALE", "RENT_RESIDENCE_TOTAL", "RENT_RESIDENCE_MALE"
						, "RENT_RESIDENCE_FEMALE", "RESIDENCE_PERCENT"

				};
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "校8.學生宿舍床位數及其比率-以「校」統計";
		}
	}
}
