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
    public class SirdContinuingEducationAndExchangeStudentService : ServiceBase<SirdContinuingEducationAndExchangeStudentViewModel, OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW, SirdContinuingEducationAndExchangeStudent>, ISirdContinuingEducationAndExchangeStudentService
    {
        public SirdContinuingEducationAndExchangeStudentService()
            : this(new SirdContinuingEducationAndExchangeStudent())
        {

        }
        public SirdContinuingEducationAndExchangeStudentService(SirdContinuingEducationAndExchangeStudent obj)
            : base(obj)
        { }

        public override IResult Validation(SirdContinuingEducationAndExchangeStudentViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

		//private List<SirdContinuingEducationAndExchangeStudentViewModel> ReadData(Expression<Func<OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW, bool>> whereCondition)
		//{
		//    List<SirdContinuingEducationAndExchangeStudentViewModel> resultTable;
		//    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdContinuingEducationAndExchangeStudentViewModel"))
		//    {
		//        var query = (from opendataStudent in db.OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW.Where(whereCondition)
		//                         //where opendataStudent.ACTIVE.Equals("Y") 
		//                     select new SirdContinuingEducationAndExchangeStudentViewModel()
		//                     {
		//                         YEAR = opendataStudent.YEAR,
		//                         SEMESTER = opendataStudent.SEMESTER,
		//                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
		//                         UNIVERSITY_KEY= opendataStudent.UNIVERSITY_KEY,
		//                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
		//                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
		//                         ISCED_ID = opendataStudent.ISCED_ID,
		//                         HEIP_SYSTEM_ID = opendataStudent.HEIP_SYSTEM_ID,
		//                         AREA_ID = opendataStudent.AREA_ID,
		//                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
		//                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
		//                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
		//                         ISCED_NAME = opendataStudent.ISCED_NAME,
		//                         HEIP_SYSTEM_NAME = opendataStudent.HEIP_SYSTEM_NAME,
		//                         D_6_COUNT = opendataStudent.D_6_COUNT,
		//                         AREA_NAME = opendataStudent.AREA_NAME,
		//                         D_7_COUNT = opendataStudent.D_7_COUNT.Value,
		//                         D_8_COUNT = opendataStudent.D_8_COUNT.Value,
		//                         D_9_COUNT = opendataStudent.D_9_COUNT.Value,
		//                         D_10_COUNT = opendataStudent.D_10_COUNT.Value,
		//                         D_11_COUNT = opendataStudent.D_11_COUNT.Value,
		//                         D_12_COUNT = opendataStudent.D_12_COUNT.Value,
		//                         ACTIVE = opendataStudent.ACTIVE,
		//                         SORTING_CODE = opendataStudent.SORTING_CODE.Value,
		//                     }).OrderBy(x=>x.YEAR)
		//.ThenBy(x=>x.SEMESTER)
		//                     .ThenBy(x => x.UNIVERSITY_ID)
		//                     .ThenBy(x=>x.ISCED_ID)
		//                     .ThenBy(x=>x.SORTING_CODE)
		//                     .AsNoTracking();
		//        resultTable = query.ToList();
		//        db.Dispose();
		//    }

		//    return resultTable.ToList();
		//}

		//public override List<SirdContinuingEducationAndExchangeStudentViewModel> GetAll()
		//{
		//	return Entity.GetQueryable().Where(x => x.ACTIVE.Equals("Y")).Select(AutoMapper.Mapper.Map<OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW, SirdContinuingEducationAndExchangeStudentViewModel>).Where(x => x.UNIVERSITY_ID.Equals("0013"))
		//									  .OrderBy(x => x.YEAR)
		//									  .ThenBy(x => x.UNIVERSITY_ID)
		//									  .ThenBy(x => x.ISCED_ID)
		//									  .ThenBy(x => x.HEIP_SYSTEM_ID)
		//									  .ThenBy(x => x.SORTING_CODE).ToList();
		//}

		//public override List<SirdContinuingEducationAndExchangeStudentViewModel> GetAll(Expression<Func<OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW, bool>> whereCondition)
		//{
		//	return Entity.GetQueryable().Where(x => x.ACTIVE.Equals("Y")).Select(AutoMapper.Mapper.Map<OPENDATA_SIRD_CONTINUING_EDUCATION_AND_EXCHANGE_STUDENTS_STATISTICS_REPORT_VIEW, SirdContinuingEducationAndExchangeStudentViewModel>).Where(x => x.UNIVERSITY_ID.Equals("0013"))
		//									  .OrderBy(x => x.YEAR)
		//									  .ThenBy(x => x.UNIVERSITY_ID)
		//									  .ThenBy(x => x.ISCED_ID)
		//									  .ThenBy(x => x.HEIP_SYSTEM_ID)
		//									  .ThenBy(x => x.SORTING_CODE).ToList();
		//}

		public override SirdContinuingEducationAndExchangeStudentViewModel GetSingle(string pk)
        {
            SirdContinuingEducationAndExchangeStudentViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items =  {" "
													  , "統計說明"
													  , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
													  , "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
													  , "三、設立別：係指【公立、私立】大學校院等分類。"
													  , "四、學校類別：係指【一般大學、技專校院】等。"
													  , "五、學校名稱：係指【學校校名】。"
													  , "六、系所名稱：係指【學校系、所、學位學程】之名稱。"
													  , "七、學制班別(日間)：係指日間【二專(日間)、五專、學士班(日間)、碩士班(日間)、博士班】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"                                                      
					                                  // ,"在學學生數(日間)(107.12新增)："
													  //,"1.	係指學校當學年度(每年10月15日)具備正式學籍之各日間學制在學學生總人數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。"
													  //,"2.  配合教育部統計處「學科標準分類」第5次修正作業，本欄數據修正為107.12新增公布。"
													  , "八、進修交流國家(地區)區域別 ：係指本國學生出國進修、交流之【對方學校(機構)之國家區域別】，包括【東協地區；南亞地區；大陸地區；港澳地區；其他亞洲地區；北美洲地區；中南美洲地區；歐洲地區；非洲地區】之國家。"
													  , "九、本國學生出國進修交流「至少1學期(修讀學分)」以上者及「未滿1學期(修讀學分)」者："
													  , "1.本國學生出國進修、交流情形，亦即學生若獲得「行政院科技部補助博士生赴國外研究補助」、「跨國產學合作交流及專業人才培訓計畫補助」、「學海飛颺」、「學海惜珠」或其他計畫經費補助出國進修、交流(包括科學)研習營隊，不包括出國參與競賽交流、進行實習、雙聯學制或海外志工及雙聯學制學生。"
													  , "(1) 本國學生出國進修、交流「至少1學期(修讀學分)」以上者：係指學校「日間學制」學生出國進修交流至少1學期以上(包括1學期者)，且修讀學分之【男；女】學生人數。"
													  , "(2) 本國學生出國進修、交流「未滿1學期(修讀學分)」者：係指學校「日間學制」學生出國進修交流未滿1學期，且修讀學分之【男；女】學生人數。"
													  , "十、資料來源：資料由【教育部統計處】(107.12新增)、【教育部高教司大學校院校務資料庫】、【教育部技職司技專校院校務資料庫】提供，每年3月及10月統計前一學期資料。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated)
					,"學年度","學期"
					, "設立別", "學校類別"
					,"學校統計處代碼",  "學校名稱","系所代碼", "系所名稱", "學制班別(日間)"
                    //,"在學學生數(日間)"
					, "進修交流國家(地區)區域別"
					, "本國學生出國進修交流至少1學期(修讀學分)以上人數小計"
					,"本國學生出國進修交流至少1學期(修讀學分)以上人數男"
					,"本國學生出國進修交流至少1學期(修讀學分)以上人數女"
					,"本國學生出國進修交流未滿1學期(修讀學分)以下人數小計"
					,"本國學生出國進修交流未滿1學期(修讀學分)以下人數男"
					,"本國學生出國進修交流未滿1學期(修讀學分)以下人數女"
				};
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "SEMESTER"
						, "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME"
						, "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME"
						//,"D_6_COUNT"
						, "AREA_NAME"
						, "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
						, "D_10_COUNT", "D_11_COUNT", "D_12_COUNT" };
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "學5.日間學制本國學生出國進修交流人數-以「系(所)」統計";
		}
	}
}
