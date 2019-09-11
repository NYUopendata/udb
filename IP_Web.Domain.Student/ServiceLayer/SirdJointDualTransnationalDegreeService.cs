using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData.Interface;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Helper.PageParameter;
using System.Web;
using IP_Web.Domain.Helper.ToruCard;
using IP_Web.Domain.Student.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class SirdJointDualTransnationalDegreeService : ReadOnlyReportService<SirdJointDualTransnationalDegreeViewModel, OPENDATA_SIRD_S_JOINT_DUAL_TRANSNATIONAL_DEGREE_REPORT_VIEW>, ISirdJointDualTransnationalDegreeService
    {
        public SirdJointDualTransnationalDegreeService() : base(new SirdJointDualTransnationalDegree())
        {
        }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =  {" "
                                                    , "統計說明"
                                                    , "一、學年度[歷史資料]：係指【學年度】為篩選條件。"
                                                    , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                    , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "四、學校名稱：係指【學校校名】。"
                                                    , "五、合作學校國家(地區)區域別：係指學校辦理國際及兩岸學術交流之【合作學校國家(地區)區域別】，包括【東協；南亞；大陸地區；港澳；其他亞洲地區；北美洲；中南美洲；歐洲；非洲】等。詳細國家之區域別，請參閱後附表。"
                                                    , "六、建立跨國學位合作(雙聯學制)學校數：係指統計期間內仍有合約效益之學校與國外及兩岸大學「建立跨國學位合作(雙聯學制) 」之外國學校數。"
                                                    , "七、資料來源：資料由【教育部高教司大學校院校務資料庫】之「研8.學校辦理國際及兩岸學術交流活動統計表」、【教育部技職司技專校院校務資料庫】之「表4-12.雙聯學制學生人數統計表、表6-3.學校辦理國內及國際合作與交流資料表」提供，每年10月統計前一學年度資料。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[]  {FormName
                    ,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                    , "合作學校國家(地區)區域別", "建立跨國(境)學位合作(雙聯學制)學校數"};
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        , "AREA", "COOPERATION_SCHOOL"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdJointDualTransnationalDegreeViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdJointDualTransnationalDegreeParameterRequest parameters = ParameterTranslate.Deserialize<SirdJointDualTransnationalDegreeParameterRequest>(Parameter);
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
                if (parameters.AreaNation != null && parameters.AreaNation.Length > 0)
                    AddCondition(x => parameters.AreaNation.Contains(x.AREA_ID));
                //if (parameters.IscedId != null && parameters.IscedId.Length > 0 && parameters.IscedId != "N")
                //    AddCondition(x => x.ISCED_NAME.StartsWith(parameters.IscedId));
                //if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                //    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                ////if (!string.IsNullOrEmpty(parameters.DepartmentName))
                //{
                //    AddCondition(x => x.ISCED_NAME.Contains(parameters.DepartmentName));
                //    /// 模糊比對，待修正，需計算字符編輯距離，才能得出最正確結果
                //    //List<string> strArray = new List<string>();
                //    //IEnumerator stringArray = parameters.DepartmentName.GetEnumerator();
                //    //while (stringArray.MoveNext())
                //    //{
                //    //    //政{ 1,1}|\n | 資{ 1,1}|\n | 管{ 1,1}|\n
                //    //    string strregexmatch = "{1,1}|\n";
                //    //    strArray.Add(string.Format("{0}{1}", stringArray.Current.ToString(), strregexmatch));
                //    //}
                //    //string regexparameter = string.Join("|", strArray.ToArray());
                //    //var rx = new Regex(regexparameter, RegexOptions.IgnoreCase);

                //    //var deviceIds = FilterDate.Select(x => x.D_4_COUNT).AsEnumerable();
                //    //var matchingIds = deviceIds.Where(name => rx.IsMatch(name)).ToList();
                //    //FilterDate = FilterDate.Where(x => matchingIds.Contains(x.D_4_COUNT));
                //}
                //if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                //    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                //if (parameters.Gender != null && parameters.Gender.Length > 0)
                //    AddCondition(x => parameters.Gender.Contains(x.Gender_ID));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.AREA_ID).ThenBy(x => x.SORTING_CODE);
            return _FilterResult;
        }

        public CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<SirdJointDualTransnationalDegreeViewModel> FilterCard = FilterExecuting(Parameter, false);

            SirdJointDualTransnationalDegreeCardModel card = new SirdJointDualTransnationalDegreeCardModel();

            if (FilterCard.Count().Equals(0))
                card.IsEmpty = true;
            else
            {
                int Year = FilterCard.Max(x => x.YEAR);
                FilterCard = FilterCard.Where(x => x.YEAR.Equals(Year));
                if (FilterCard.Select(x => new { x.UNIVERSITY_ID }).Distinct().Count() > 1)
                    card.IsCombine = false;
                else
                {
                    card = (from filterdata in FilterCard
                            group filterdata by new { filterdata.YEAR, filterdata.UNIVERSITY_KEY } into TourCard
                            select new SirdJointDualTransnationalDegreeCardModel()
                            {
                                Year = TourCard.Key.YEAR,
                                Total = TourCard.Sum(x => x.COOPERATION_SCHOOL),
                                Definition = "",
                            }).OrderBy(x => x.Year).SingleOrDefault();
                    card.IsCombine = true;
                }
                card.CurrentPeriod = Year.ToString();
                card.UnitOfMeasurement = "校";
            }
            card.HaveStatData = true;
            return card;
        }

        public IEnumerable<OpenDataSampleData> BuildSampleData(IEnumerable<SirdJointDualTransnationalDegreeViewModel> source)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .Select(m => new OpenDataSampleData { Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, Total = m.Sum(x => x.COOPERATION_SCHOOL) })
                .ToList().OrderBy(p => p.Total);
            return sumList;
        }
    }
}