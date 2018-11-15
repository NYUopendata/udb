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
    public class SirdAssistancesForStudentResourceService : ServiceBase<SirdAssistancesForStudentResourceViewModel, OPENDATA_SIRD_ASSISTANCES_FOR_STUDENT_RESOURCE_REPORT_VIEW, SirdAssistancesForStudentResource>, ISirdAssistancesForStudentResourceService
    {
        public SirdAssistancesForStudentResourceService()
            : this(new SirdAssistancesForStudentResource())
        {

        }
        public SirdAssistancesForStudentResourceService(SirdAssistancesForStudentResource obj)
            : base(obj)
        { }

        public override IResult Validation(SirdAssistancesForStudentResourceViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<SirdAssistancesForStudentResourceViewModel> ReadData(Expression<Func<OPENDATA_SIRD_ASSISTANCES_FOR_STUDENT_RESOURCE_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<SirdAssistancesForStudentResourceViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdAssistancesForStudentResourceReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_SIRD_ASSISTANCES_FOR_STUDENT_RESOURCE_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new SirdAssistancesForStudentResourceViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,
        //                         SEMESTER = opendataStudent.SEMESTER,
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

        //public override List<SirdAssistancesForStudentResourceViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<SirdAssistancesForStudentResourceViewModel> GetAll(Expression<Func<OPENDATA_SIRD_ASSISTANCES_FOR_STUDENT_RESOURCE_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override SirdAssistancesForStudentResourceViewModel GetSingle(string pk)
        {
            SirdAssistancesForStudentResourceViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
													  , "五、學校自籌補助學生-生活助學金：係指依教育部「大專校院弱勢學生助學計畫」及學校自訂弱勢學生生活助學金實施辦法（要點）等規定辦理，並得由學校安排弱勢學生生活服務學習，並給予生活助學金。"
													  , "四、學校自籌補助學生-緊急紓困助學金：係指依教育部「大專校院弱勢學生助學計畫」規定辦理，亦即對於新貧、近貧或家庭發生急難之學生，由學校依學生困難實際狀況給予補助，惟不包括本部國民及學前教育署補助之「學產基金急難救助金」。"
													  , "七、學校自籌補助學生-住宿優惠：係指依教育部「大專校院弱勢學生助學計畫」規定辦理，亦即提供低收入戶學生校內宿舍免費住宿，另提供中低收入戶學生校內宿舍優先住宿。"
													  , "八、學校自籌補助學生-工讀助學金：係指依各校工讀助學金辦法辦理。"
													  , "九、學校自籌補助學生-研究生獎助學金：係指依各校研究生獎助學金辦法辦理。"
													  , "十、備註：本表之各項金額數據以新臺幣「元」為統計單位。"
													  , "十一、資料來源 ：資料由【教育部高教司大學校院校務資料庫】、【教育部技職司技專校院校務資料庫】提供，並以每年10月提供前一學年度資料。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "生活助學金", "緊急紓困助學金", "住宿優惠"
					, "工讀助學金", "研究生獎助學金" };
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT" };
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "校11.學校以「自籌經費」提供學生之助學金額-以「校」統計";
		}
	}
}
