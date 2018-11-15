using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Research.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.Research.OpenData.Interface;
using IP_Web.Service.Research.OpenData.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Research.OpenData
{
    public class SirdUniversityFullTeacherAndForeignExpertAcadExchangeService : ServiceBase<SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel, OPENDATA_R_SIRD_UNIVERSITY_FULL_TEACHER_AND_FOREIGN_EXPERT_ACAD_EXCHANGE_REPORT_VIEW, SirdUniversityFullTeacherAndForeignExpertAcadExchange>, ISirdUniversityFullTeacherAndForeignExpertAcadExchangeService
	{
        public SirdUniversityFullTeacherAndForeignExpertAcadExchangeService()
            : this(new SirdUniversityFullTeacherAndForeignExpertAcadExchange())
        {

        }
        public SirdUniversityFullTeacherAndForeignExpertAcadExchangeService(SirdUniversityFullTeacherAndForeignExpertAcadExchange obj)
            : base(obj)
        { }

        public override IResult Validation(SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel> ReadData(Expression<Func<OPENDATA_R_SIRD_UNIVERSITY_FULL_TEACHER_AND_FOREIGN_EXPERT_ACAD_EXCHANGE_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdUniversityFullTeacherAndForeignExpertAcadExchangeReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_R_SIRD_UNIVERSITY_FULL_TEACHER_AND_FOREIGN_EXPERT_ACAD_EXCHANGE_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,
        //                         UNIVERSITY_ID = opendataStudent.UNIVERSITY_ID,
        //                         UNIVERSITY_KEY = opendataStudent.UNIVERSITY_KEY,
        //                         BUILD_TYPE_ID = opendataStudent.BUILD_TYPE_ID,
        //                         UNIVERSITY_TYPE_ID = opendataStudent.UNIVERSITY_TYPE_ID,
        //                         BUILD_TYPE_NAME = opendataStudent.BUILD_TYPE_NAME,
        //                         UNIVERSITY_TYPE_NAME = opendataStudent.UNIVERSITY_TYPE_NAME,
        //                         UNIVERSITY_NAME = opendataStudent.UNIVERSITY_NAME,
								 
								// AREA=opendataStudent.AREA,
								// D_3_COUNT=opendataStudent.D_3_COUNT.Value,
								// D_4_COUNT=opendataStudent.D_4_COUNT.Value,
        
								// ACTIVE = opendataStudent.ACTIVE
        //                     })
        //                      .OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)							
        //                     .AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel> GetAll(Expression<Func<OPENDATA_R_SIRD_UNIVERSITY_FULL_TEACHER_AND_FOREIGN_EXPERT_ACAD_EXCHANGE_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel GetSingle(string pk)
        {
			SirdUniversityFullTeacherAndForeignExpertAcadExchangeViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items =
						{
							" "
													  , "統計說明"
													  , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
													  , "二、設立別：係指【公立、私立】大學校院等分類。"
													  , "三、學校類別：係指【一般大學、技專校院】等。"
													  , "四、學校名稱：係指【學校校名】。"
													  , "五、國家/地區別：包括【東協地區；南亞地區；大陸地區；港澳地區；其他亞洲地區；北美洲地區；中南美洲地區；歐洲地區；非洲地區】之國家，詳細國家之區域別，請參閱後附表。"
												      ,"六、境外學者來訪及專任教師參與學術交流之人次：1.	境外學者或學校內專任教師從事國際學術性交流：係指學校前一學年度學校邀請境外學者來訪；或學校內專任教師參與境內、境外國家(地區)之學校或機構舉辦之各類【國際學術研討會發表論文；國際學術合作；演講；研習活動；講學】等學術交流活動，不包括交換教師人數及博士後研究人數，並以學者實際參與「出席日期」為統計基準。"
												      ,"(1)  國際學術研討會發表論文：係指學校邀請境外學者參與學校舉辦國際學術研討會論文發表，且該研討會論文發表應具「對外公開徵稿」及有「審稿制度」，且至少3個「國家/地區(含)」以上(含臺灣地區)學者參與並發表論文，即可認定為國際學術研討會。若參與之境外人士為舉辦學校校內外籍師生者，則不可列入前揭國別(地區)數之計算。"
												      ,"(2) 國際學術合作：係指學校邀請境外學者參與學校之國際學術合作計畫，且該合作至少3個「國家/地區(含)」以上(含臺灣地區)參與者。"
												      ,"(3) 演講：係指學校邀請境外學者來校從事短期(3個月內)學術專題演講。"
												      ,"(4) 研習活動：係指學校邀請境外學者來校從事短期(3個月內)學術研習活動。"
												      ,"(5) 講學：係指由學校邀請境外學者來校進行非屬前4項之其他教育交流活動。"
													   ,"七、資料來源：資料由【教育部高教司大學校院校務資料庫】之「研6.學校及專任教師學術交流活動情形表」、【教育部技職司技專校院校務資料庫】之「表6-4.教師交流人員名冊」提供，以每年10月15日為統計基準日。"

					 };
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
						,"國家/地區別"
						,"境外學者來訪人次","專任教師參與人次"

				};
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
			,"AREA"
			,"D_3_COUNT","D_4_COUNT"
			};
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "研6-2. 學校及專任教師學術交流活動情形表-以「校」統計";
		}
	}
}
