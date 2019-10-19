using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Student.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class StatUniversityStudentService : ReadOnlyReportService<StatUniversityStudentViewModel, OPENDATA_STAT_S_UNIVERSITY_STUDENT_STATISTICS_REPORT_VIEW>, IStatUniversityStudentService
    {
        public StatUniversityStudentService(
            IStatUniversityStudent statUniversityStudent
        , StatUniversityStudentDefinitionCollection statUniversityStudentDefinitionCollection
            ) : base(statUniversityStudent, statUniversityStudentDefinitionCollection)
        {
        }

        //public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        //{
        //    string[] arStats_Items = {" "
        //                                              , "統計說明"
        //                                              , "一、學年度：係指【學年度】為篩選條件。"
        //                                              , "二、設立別：係指【公立、私立】大學校院等分類。"
        //                                              , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
        //                                              , "四、學校名稱：係指【學校校名】。"
        //                                              , "五、學制班別："
        //                                              ,"1.	係指【二專(日間)、二專(進修)、五專(含七)、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班、附設進院、附設進專】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
        //                                              ,"2.	本表「五專(含七)」包括五專及七年一貫制，其中「七年一貫」係指："
        //                                              ,"(1)	藝術大學藝術類科「七年一貫」學制之前3年(後四年歸屬為「大學四年制」)。"
        //                                              ,"(2)	技專校院「七年一貫」學制之前5年(後二年歸屬為「二技」)。"
        //                                              , "六、在學學生數："
        //                                              ,"1.	係指學校當學年度(10月15日)具備正式學籍之在學學生【男、女】總人數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來臺就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。"
        //                                              ,"2.	本表106學年度在學學生數不包括「附設進修專校及附設進修學院」人數，若須查詢請見網址：http://stats.moe.gov.tw/files/ebook/higher/106/106_highera-temp.xls。自107學年度起將增列「附設進修專校及附設進修學院」等二類學制班別之在學學生人數(不含國立臺北商業大學附設空中進修學院及國立臺中科技大學附設空中進修學院)。"
        //                                              , "七、資料來源：資料由【教育部高教司大學校院校務資料庫】之「學1.正式學籍在學學生人數統計表」、【教育部技職司技專校院校務資料庫】之「表4-2 各年級實際在學學生人數」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。"
        //                 };
        //    return arStats_Items;
        //}

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] {FormName
            ,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱", "學制班別"
            , "在學學生數小計", "在學學生數男", "在學學生數女" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "HEIP_SYSTEM_NAME"
                        , "D_6_COUNT", "D_7_COUNT", "D_8_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StatUniversityStudentViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatUniversityStudentParameterRequest parameters = ParameterTranslate.Deserialize<StatUniversityStudentParameterRequest>(Parameter);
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
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    AddCondition(x => x.HEIP_SYSTEM_ID.Equals(parameters.EduSystemId));

                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<StatUniversityStudentViewModel> source, string objectId)
        {
            var sumList = source
                          .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                          .SelectMany(m => new List<OpenDataSampleData>()
                          {
                                                  new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Total",Total=m.Sum(x => x.D_6_COUNT) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Male",Total=m.Sum(x => x.D_7_COUNT) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Female",Total=m.Sum(x => x.D_8_COUNT) },
                          })
                          .ToList().OrderBy(p => p.Total);

            StatStudentCardModel card = new StatStudentCardModel(sumList, objectId);
            card.ReportName = "在學學生數";
            card.UnitOfMeasurement = "人";
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Total")), objectId, "總計", "人");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Male")), objectId, "男生", "人");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Female")), objectId, "女生", "人");
            //string[] eduSystemList = sumList.Select(x => x.ItemType).Distinct().ToArray();
            //foreach (string eduSystem in eduSystemList)
            //{
            //    card.AddSampleData(sumList.Where(x => x.ItemType.Equals(eduSystem)), objectId, eduSystem, "人");
            //}

            return card;
        }
    }
}