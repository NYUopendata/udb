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
    public class StatLibaryService : ServiceBase<StatLibaryViewModel, OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW, StatLibary>, IStatLibaryService
    {
        public StatLibaryService()
            : this(new StatLibary())
        {

        }
        public StatLibaryService(StatLibary obj)
            : base(obj)
        { }

        public override IResult Validation(StatLibaryViewModel entity)
        {
            Result result = new Result();
            result.Success = true;
            return result;
        }

        //private List<StatLibaryViewModel> ReadData(Expression<Func<OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    List<StatLibaryViewModel> resultTable;
        //    using (HEIPEntities db = (HEIPEntities)ContextManager.GetObjectContext("StatLibaryReportViewModel"))
        //    {
        //        var query = (from opendataStudent in db.OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW.Where(whereCondition)
        //                         //where opendataStudent.ACTIVE.Equals("Y") 
        //                     select new StatLibaryViewModel()
        //                     {
        //                         YEAR = opendataStudent.YEAR,                                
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
        //                         D_10_COUNT = opendataStudent.D_10_COUNT.Value,
        //                         D_11_COUNT = opendataStudent.D_11_COUNT.Value,
        //                         D_12_COUNT = opendataStudent.D_12_COUNT.Value,
        //                         D_13_COUNT = opendataStudent.D_13_COUNT.Value,
        //                         D_14_COUNT = opendataStudent.D_14_COUNT.Value,
        //                         D_15_COUNT = opendataStudent.D_15_COUNT.Value,
        //                         D_16_COUNT = opendataStudent.D_16_COUNT.Value,
        //                         D_17_COUNT = opendataStudent.D_17_COUNT.Value,
        //                         D_18_COUNT = opendataStudent.D_18_COUNT.Value,
        //                         D_19_COUNT = opendataStudent.D_19_COUNT.Value,
        //                         D_20_COUNT = opendataStudent.D_20_COUNT.Value,
        //                         D_21_COUNT = opendataStudent.D_21_COUNT.Value,
        //                         D_22_COUNT = opendataStudent.D_22_COUNT.Value,
        //                         D_23_COUNT = opendataStudent.D_23_COUNT.Value,
        //                         D_24_COUNT = opendataStudent.D_24_COUNT.Value,
        //                         D_25_COUNT = opendataStudent.D_25_COUNT.Value,
        //                         D_26_COUNT = opendataStudent.D_26_COUNT.Value,
        //                         D_27_COUNT = opendataStudent.D_27_COUNT.Value,
                                 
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

        //public override List<StatLibaryViewModel> GetAll()
        //{
        //    return ReadData(x => x.ACTIVE.Equals("Y"));
        //}

        //public override List<StatLibaryViewModel> GetAll(Expression<Func<OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW, bool>> whereCondition)
        //{
        //    return ReadData(whereCondition);
        //}

        public override StatLibaryViewModel GetSingle(string pk)
        {
            StatLibaryViewModel model = this.GetAll(x => x.UNIVERSITY_ID.Equals(pk)).FirstOrDefault();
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
													, "五、圖書收藏冊數："
													,"1.圖書收藏冊數：係指圖書收藏冊數區分為【中文圖書；外文圖書】，並分別列計，惟不包括未編目管理之圖書。"
													,"2.地圖書籍、期刊合訂本，若已視為圖書編目者，則可認列為圖書，但隨書籍附贈之光碟片屬於圖書之一部分，不另分計。"
													,"六、期刊合訂本(含未以圖書編目/冊數) ：   期刊合訂本-係指學校未以圖書編目(未列入圖書)之期刊合訂本的冊數(期刊合訂本)。"
													,"七、電子資料(種) ："
													,"1.  係指學校【線上資料庫、光碟及其他類型資料庫、電子期刊、電子書】等種類。"
													,"2.  電子期刊係指電子資源中純為電子期刊者，若線上及光碟資料庫中，亦包括部分電子期刊者，亦可再計列。"
													,"八、視聽資料(件) ：係指學校非書之視聽資料，包括幻燈片、鐳射唱片、錄影帶、錄音帶、影碟等。"
													,"九、現期書報(種) ：係指學校現期書報之【報紙；期刊】等；【報紙、期刊】以「紙本」列計，不包括「電子報、電子期刊」。"
													,"十、圖書館服務(人次) ："
													,"1.  係指學校【圖書閱覽座位數；借書(含視聽資料及其他館藏)人次；圖書(含視聽資料及其他館藏)借閱冊數；線上及光碟資料庫(含電子書及電子期刊)檢索人次】等類別。"
													,"(1) 圖書閱覽座位數：係指學校圖書館可供使用之閱覽座位數。"
													,"(2) 借書人次：每年10月蒐集「前一學年度」圖書外借及館內借閱有辦理登記紀錄之人次(含視聽資料及其他館藏)。"
													,"(3) 圖書借閱冊數：每年10月蒐集「前一學年度」圖書外借及館內借閱有辦理登記紀錄之冊數(含視聽資料及其他館藏)。"
													,"(4) 線上及光碟資料庫檢索人次：每年10月蒐集「前一學年度」檢索線上資料庫及光碟資料庫(含電子書及電子期刊)人次。"
													,"十一、資料來源 ：   資料由【教育部統計處】提供，動態資料以上學年度資料為基準，靜態資料以每年10月15日之資料為統計基準日。"

						};
			return arStats_Items;
		}

		public override string[] ExportSheetHeader(bool IsAuthenticated)
		{
			string[] sheet_header =  {ExportSheetFormName(IsAuthenticated),"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        //圖書收藏冊數 總類	哲學類	宗教類	自然科學類	應用科學類	社會科學類	史地類(含世界史地類)	語言文學類	藝術類
                    , "圖書收藏冊數-中文圖書-總類", "圖書收藏冊數-中文圖書-哲學類", "圖書收藏冊數-中文圖書-宗教類", "圖書收藏冊數-中文圖書-自然科學類", "圖書收藏冊數-中文圖書-應用科學類", "圖書收藏冊數-中文圖書-社會科學類", "圖書收藏冊數-中文圖書-史地類(含世界史地類)", "圖書收藏冊數-中文圖書-語言文學類", "圖書收藏冊數-中文圖書-藝術類"
					,"圖書收藏冊數-外文圖書","期刊合訂本(含未以圖書編目/冊數)"
					,"電子資料(種)-線上資料庫(種)","電子資料(種)-光碟及其他類型資料庫(種)","電子資料(種)-電子期刊(種)","電子資料(種)-電子書(種)"
					,"視聽資料(件)"
					,"現期書報(種)-報紙(種)","現期書報(種)期刊-中日文(種)","現期書報(種)期刊-西文(種)","現期書報(種)-圖書閱覽座位數"
					,"圖書館服務(人次)-借書(含視聽資料及其他館藏)人次","圖書館服務(人次)-圖書(含視聽資料及其他館藏)借閱冊數","圖書館服務(人次)-線上及光碟資料庫(含電子書及電子期刊)檢索人次"
				};
			return sheet_header;
		}

		public override string[] ExportSheetColumn(bool IsAuthenticated)
		{
			string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
						, "D_10_COUNT", "D_11_COUNT", "D_12_COUNT", "D_13_COUNT", "D_14_COUNT", "D_15_COUNT", "D_16_COUNT", "D_17_COUNT", "D_18_COUNT", "D_19_COUNT"
						, "D_20_COUNT" , "D_21_COUNT" , "D_22_COUNT" , "D_23_COUNT" , "D_24_COUNT" , "D_25_COUNT" , "D_26_COUNT", "D_27_COUNT"
				};
			return columnList;
		}

		public override string ExportSheetFormName(bool IsAuthenticated)
		{
			return "校5.圖書館統計-以「校」統計";
		}
	}
}
