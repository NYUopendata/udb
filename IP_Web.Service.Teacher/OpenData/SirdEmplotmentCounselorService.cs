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
    public class SirdEmplotmentCounselorService : ServiceBase<SirdEmplotmentCounselorViewModel, OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW, SirdEmplotmentCounselor>, ISirdEmplotmentCounselorService
    {
        public SirdEmplotmentCounselorService()
            : this(new SirdEmplotmentCounselor())
        {

        }
        public SirdEmplotmentCounselorService(SirdEmplotmentCounselor obj)
            : base(obj)
        { }

        public override IResult Validation(SirdEmplotmentCounselorViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<SirdEmplotmentCounselorViewModel> ReadData(Expression<Func<OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<SirdEmplotmentCounselorViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("SirdEmplotmentCounselorReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new SirdEmplotmentCounselorViewModel()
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
        //                         ACTIVE = opendataStudent.ACTIVE
        //                     }).OrderBy(x => x.YEAR)
        //                     .ThenBy(x => x.UNIVERSITY_ID)
        //                     .ThenBy(x => x.SEMESTER)
        //                     .AsNoTracking();
        //        resultTable = query.ToList();
        //        db.Dispose();
        //    }

        //    return resultTable.ToList();
        //}

        //public override List<SirdEmplotmentCounselorViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<SirdEmplotmentCounselorViewModel> GetAll(Expression<Func<OPENDATA_SIRD_EMPLOYMENT_COUNSELOR_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override SirdEmplotmentCounselorViewModel GetSingle(string pk)
        {
            SirdEmplotmentCounselorViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
            return model;
        }

		public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
		{
			string[] arStats_Items = {" "
													  , "統計說明"
													  , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
													  , "二、學期：係指各學年度上、下學期，上學期為1；下學期為2。"
													  , "三、設立別：係指【公立、私立】大學校院等分類。"
													  , "四、學校類別：係指【一般大學、技專校院】等。"
													  , "五、學校名稱：係指【學校校名】。"
													  , "六、輔導人員數 ：	"
													  , "1.	輔導人員：係指學校聘任「具專業證照」之【專任；兼任】輔導人員(以「員額」統計)，其工作內容主要以輔助、引導、扶助、幫助學生為主，其中："
													  , "(1) 輔導人員具專業證照：係指經國家考試合格，取得諮商輔導、心理及社工等相關專業證照者(例如心理師證照、社工師證照…等)。"
													  , "(2) 若為約聘僱之輔導人員其聘期連續達1年(含)以上，始得列計。"
													  , "(3) 校內專任教師擔任輔導工作者，認列為「兼任」輔導人員。"
													  , "(4) 若為班級導師或協助學生辦理就學貸款、學雜費減免等行政事務人員或軍訓教官，皆不列入統計。"
													  , "七、就業輔導人員數 ："
													  , "1.  就業輔導人員數：係指學校聘任「具專業證照」擔任就業輔導室(組)或生涯發展室(組)…等單位之就業輔導人員(以「員額」統計)，其中："
													  , "(1) 就業輔導人員具專業證照：係指經國家考試合格，取得諮商輔導、心理及社工等相關專業證照者(例如就業輔導員乙級證照、心理師證照、社工師證照…等)。"
													  , "(2) 若為約聘僱之輔導人員其聘期連續達1年(含)以上，始得列計。"
													  , "(3) 校內專任教師擔任就業輔導相關工作，將認列為「兼任」就業輔導人員。"
													  , "(4) 學校軍訓教官、班級導師、工讀或臨時就業輔導人員，皆不列入統計。"
													  , "八、資料來源 ： 資料由【教育部高教司大學校院校務資料庫】、【教育部技職司技專校院校務資料庫】提供，每年3月及10月統計前一學期資料。"
						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header = { ExportSheetFormName(IsAuthenticated), "學年度", "學期", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "專任輔導人員數", "兼任輔導人員數", "專任就業輔導人員數", "兼任就業輔導人員數" };

			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "SEMESTER", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT" };
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "教8.專、兼任輔導人員數-以「校」統計";
		}
	}
}
