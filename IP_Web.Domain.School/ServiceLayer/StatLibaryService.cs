using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using IP_Web.Domain.School.ServiceLayer.PageParameter;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.School.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.School.OpenData.Interface;
using IP_Web.Domain.School.ServiceLayer.StatDefinition;
using Infrastructure.Helper.PageParameter;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class StatLibaryService : ReadOnlyReportService<StatLibaryViewModel, OPENDATA_STAT_U_LIBARY_STATISTICS_REPORT_VIEW>
        , IStatLibaryService
    {
        public StatLibaryService(
            IStatLibary statLibary
            , StatLibaryDefinitionCollection statLibaryDefinitionCollection
            ) : base(statLibary, statLibaryDefinitionCollection)
        {
        }

        public override string[] ExportSheetHeader(string FormName, bool IsAuthenticated)
        {
            return new string[] {FormName
            ,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                    , "紙本圖書收藏冊數(冊)-中文紙本圖書-總類"
                    , "紙本圖書收藏冊數(冊)-中文紙本圖書-哲學類"
                    , "紙本圖書收藏冊數(冊)-中文紙本圖書-宗教類"
                    , "紙本圖書收藏冊數(冊)-中文紙本圖書-自然科學類"
                    , "紙本圖書收藏冊數(冊)-中文紙本圖書-應用科學類"
                    , "紙本圖書收藏冊數(冊)-中文紙本圖書-社會科學類"
                    , "紙本圖書收藏冊數(冊)-中文紙本圖書-史地類(含世界史地類)"
                    , "紙本圖書收藏冊數(冊)-中文紙本圖書-語言文學類"
                    , "紙本圖書收藏冊數(冊)-中文紙本圖書-藝術類"
                    ,"紙本圖書收藏冊數(冊)-外文紙本圖書"
                    ,"期刊合訂本(未以紙本圖書編目)(冊)"
                    ,"電子資料可使用量-線上資料庫(種)"
                    ,"電子資料可使用量-光碟及其他類型資料庫(種)"
                    ,"電子資料可使用量-電子期刊(種)"
                    ,"電子資料可使用量-電子書(冊)"
                    ,"視聽資料(件)"
                    ,"現期書報(種)-報紙(種)","現期書報(種)期刊-中日文(種)","現期書報(種)期刊-西文(種)"
                    ,"圖書館服務(人次)-圖書閱覽座位數"
                    ,"圖書館服務(人次)-借閱人次(僅含紙本圖書及非書資料)"
                    ,"圖書館服務(人次)-借閱冊次(僅含紙本圖書及非書資料)"
                    ,"圖書館服務(人次)-線上及光碟資料庫(含電子書及電子期刊)檢索人次"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
                        , "D_10_COUNT", "D_11_COUNT", "D_12_COUNT", "D_13_COUNT", "D_14_COUNT", "D_15_COUNT", "D_16_COUNT", "D_17_COUNT", "D_18_COUNT", "D_19_COUNT"
                        , "D_20_COUNT" , "D_21_COUNT" , "D_22_COUNT" , "D_23_COUNT" , "D_24_COUNT" , "D_25_COUNT" , "D_26_COUNT", "D_27_COUNT"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StatLibaryViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatLibaryParameterRequest parameters = ParameterTranslate.Deserialize<StatLibaryParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<StatLibaryViewModel> source, string objectId)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Chinese",Total=m.Sum(x => x.D_5_COUNT+x.D_6_COUNT+x.D_7_COUNT+x.D_8_COUNT+x.D_9_COUNT+x.D_10_COUNT+ x.D_11_COUNT+x.D_12_COUNT+x.D_13_COUNT) },
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Philosophy",Total=m.Sum(x => x.D_6_COUNT) },
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Religion",Total=m.Sum(x => x.D_7_COUNT) },
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "NaturalScience",Total=m.Sum(x => x.D_8_COUNT) },
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "AppliedScience",Total=m.Sum(x => x.D_9_COUNT) },
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "SocialScience",Total=m.Sum(x => x.D_10_COUNT) },
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "GeographyAndHistory",Total=m.Sum(x => x.D_11_COUNT) },
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "LanguageLiterature",Total=m.Sum(x => x.D_12_COUNT) },
                    //new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Art",Total=m.Sum(x => x.D_13_COUNT) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "ForeignLanguage",Total=m.Sum(x => x.D_14_COUNT) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Person-time",Total=m.Sum(x => x.D_25_COUNT) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Book-time",Total=m.Sum(x => x.D_26_COUNT) },
                }).ToList();

            StatLibaryCardModel card = new StatLibaryCardModel(sumList, objectId);
            card.ReportName = "圖書館統計";
            card.UnitOfMeasurement = "冊";
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Total")), objectId, "總類", "冊");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Philosophy")), objectId, "哲學類", "冊");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Religion")), objectId, "宗教類", "冊");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("NaturalScience")), objectId, "自然科學類", "冊");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("AppliedScience")), objectId, "應用科學類", "冊");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("SocialScience")), objectId, "社會科學類", "冊");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("GeographyAndHistory")), objectId, "史地類", "冊");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("LanguageLiterature")), objectId, "語言文學類", "冊");
            //card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Art")), objectId, "藝術類", "冊");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Chinese")), objectId, "中文紙本圖書", "冊");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("ForeignLanguage")), objectId, "外文紙本圖書", "冊");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Person-time")), objectId, "借閱人次", "人次");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Book-time")), objectId, "借閱冊次", "冊次");
            return card;
        }
    }
}