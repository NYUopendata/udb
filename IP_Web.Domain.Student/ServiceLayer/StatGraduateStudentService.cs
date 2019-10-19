using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Student.ServiceLayer.ToruCard;
using System.Web;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Student.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class StatGraduateStudentService : ReadOnlyReportService<StatGraduateStudentViewModel, OPENDATA_S_STAT_GRADUATE_STUDENT_STATISTICS_REPORT_VIEW>, IStatGraduateStudentService
    {
        public StatGraduateStudentService(
            IStatGraduateStudent statGraduateStudent
        , StatGraduateStudentDefinitionCollection statGraduateStudentDefinitionCollection
            ) : base(statGraduateStudent, statGraduateStudentDefinitionCollection)
        {
        }

        //public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        //{
        //    string[] arStats_Items = {" "
        //                                              , "統計說明"
        //                                              , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
        //                                              , "二、設立別：係指【公立、私立】大學校院等分類。"
        //                                              , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
        //                                              , "四、學校名稱：係指【學校校名】。"
        //                                              , "五、系所名稱：係指【學校系、所、學位學程】之名稱。"
        //                                              , "六、學制班別：係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班、附設進院、附設進專】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
        //                                              , "七、畢業生數："
        //                                              , "1.	係指前一學年度之畢業學生【男、女】總人數，亦即畢業於學校之正式學籍本國學生(含原住民)、外國學生、大陸地區來臺就讀學生、僑生、港澳生等畢業生人數。"
        //                                              , "2.	本表105學年度畢業生數不包括「附設進修專校及附設進修學院」人數，惟自106學年度起將增列「附設進修專校及附設進修學院」等二類學制班別之畢業生人數(不含國立臺北商業大學附設空中進修學院及國立臺中科技大學附設空中進修學院)。"
        //                                              , "八、 畢業生取得輔系資格人數(107.12公布)：係指畢業生依據學校修讀輔系辦法等相關教務章則規定，完成修讀輔系資格條件，並於學位證書加註輔系名稱(資格)之男、女生人數。"
        //                                              , "九、 畢業生取得雙主修資格人數(107.12公布)：係指畢業生依據學校修讀雙主修辦法等相關教務章則規定，完成修讀雙主修資格條件，並於學位證書加註雙主修名稱(資格)之男、女生人數。"
        //                                              , "十、資料來源：資料由【教育部高教司大學校院校務資料庫】之「學20-1.畢業總學生人數表」、【教育部技職司技專校院校務資料庫】之「表4-1.畢業人數資料表」產出，並由【教育部統計處】彙整提供，並以每年10月統計前一學年度畢業生資訊。"
        //        };

        //    return arStats_Items;
        //}

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] {FormName
            ,"學年度[歷史資料]", "設立別", "學校類別","學校統計處代碼", "學校名稱","系所代碼", "系所名稱", "學制班別"
                        , "畢業生數小計", "畢業生數男", "畢業生數女"
                        , "畢業生取得輔系資格人數小計", "畢業生取得輔系資格人數男", "畢業生取得輔系資格人數女"
                        , "畢業生取得雙主修資格人數小計", "畢業生取得雙主修資格人數男", "畢業生取得雙主修資格人數女"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_ID", "ISCED_NAME", "HEIP_SYSTEM_NAME"
                        , "D_6_COUNT", "D_7_COUNT", "D_8_COUNT"
                        , "D_9_COUNT", "D_10_COUNT", "D_11_COUNT"
                        , "D_12_COUNT", "D_13_COUNT", "D_14_COUNT"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StatGraduateStudentViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatGraduateStudentParameterRequest parameters = ParameterTranslate.Deserialize<StatGraduateStudentParameterRequest>(Parameter);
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
                if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                    AddCondition(x => x.ISCED_ID.StartsWith(parameters.IscedId));
                if (parameters.EduSystemId != null && parameters.EduSystemId.Length > 0 && parameters.EduSystemId != "N")
                    AddCondition(x => x.HEIP_SYSTEM_ID.Equals(parameters.EduSystemId));
                if (!string.IsNullOrEmpty(parameters.DepartmentName))
                {
                    AddCondition(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
                    /// 模糊比對，待修正，需計算字符編輯距離，才能得出最正確結果
                    //List<string> strArray = new List<string>();
                    //IEnumerator stringArray = parameters.DepartmentName.GetEnumerator();
                    //while (stringArray.MoveNext())
                    //{
                    //    //政{ 1,1}|\n | 資{ 1,1}|\n | 管{ 1,1}|\n
                    //    string strregexmatch = "{1,1}|\n";
                    //    strArray.Add(string.Format("{0}{1}", stringArray.Current.ToString(), strregexmatch));
                    //}
                    //string regexparameter = string.Join("|", strArray.ToArray());
                    //var rx = new Regex(regexparameter, RegexOptions.IgnoreCase);

                    //var deviceIds = FilterDate.Select(x => x.D_4_COUNT).AsEnumerable();
                    //var matchingIds = deviceIds.Where(name => rx.IsMatch(name)).ToList();
                    //FilterDate = FilterDate.Where(x => matchingIds.Contains(x.D_4_COUNT));
                }
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.SEMESTER).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.ISCED_ID).ThenBy(x => x.ISCED_NAME).ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<StatGraduateStudentViewModel> source, string objectId)
        {
            //var sumList = source
            //    .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
            //    .Select(m => new OpenDataSampleData { Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, Total = m.Sum(x => x.D_6_COUNT) }).ToList().OrderBy(p => p.Total);
            var sumList = source.GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Total",Total=m.Sum(x => x.D_6_COUNT) },
                    new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "DoubleMajor",Total=m.Sum(x => x.D_9_COUNT=="..."?0:int.Parse(x.D_9_COUNT)) },
                                        new OpenDataSampleData{ Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, ItemType = "Minor",Total=m.Sum(x => x.D_12_COUNT=="..."?0:int.Parse(x.D_12_COUNT)) },
                }).ToList();

            StatGraduateStudentCardModel card = new StatGraduateStudentCardModel(sumList, objectId);
            card.ReportName = "畢業生數";
            card.UnitOfMeasurement = "人";
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Total")), objectId, "學生數", "人");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("DoubleMajor")), objectId, "取得輔系資格", "人");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Minor")), objectId, "取得雙主修資格", "人");
            return card;
        }
    }
}