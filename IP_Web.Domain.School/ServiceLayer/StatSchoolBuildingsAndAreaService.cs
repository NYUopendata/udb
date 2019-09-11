using IP_Web.DataAccess.Heip;
using IP_Web.Domain.School.OpenData;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.School.ServiceLayer.Interface;
using IP_Web.Domain.School.ServiceLayer.ViewModel;
using IP_Web.Domain.School.ServiceLayer.PageParameter;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Helper.ToruCard;
using IP_Web.Domain.School.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;

namespace IP_Web.Domain.School.ServiceLayer
{
    public class StatSchoolBuildingsAndAreaService : ReadOnlyReportService<StatSchoolBuildingsAndAreaViewModel, OPENDATA_U_STAT_SCHOOL_BUILDINGS_AND_AREA_REPORT_VIEW>, IStatSchoolBuildingsAndAreaService
    {
        public StatSchoolBuildingsAndAreaService() : base(new StatSchoolBuildingsAndArea())
        {
        }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =  {" "
                                                    , "統計說明"
                                                    , "一、學年度：係指【學年度】為篩選條件。"
                                                    , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                    , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "四、學校名稱：係指【學校校名】。"
                                                    , "五、縣市別：	係指宿舍位處之所屬縣市別。"
                                                    ,"六、校舍總樓地板面積：  包括普通教室、特別教室、實習工場及實驗室、教師研究室、學生研究室、辦公室、會議室、禮堂、圖書館、體育館(含學生活動中心)、餐廳、學生宿舍、單身教職員宿舍、有眷教職員宿舍、其他等。"
                                                    ,"七、校地面積總計："
                                                    ,"1.  係指【可使用校地、無法使用校地】面積，並以現有使用面積列計，包括租借入者，不包括租借出者。"
                                                    ,"(1) 可使用校地：係指可使用校地之面積應等於校舍佔地面積(指建築物之地基)、運動場地(以露天者為限)、其他校地(花圃、空地、道路、未興建之空地，露天停車場等)之面積相加。"
                                                    ,"(2) 無法使用校地：係指山坡地….等。"
                                                    ,"2.  本表資料不包括學校附設醫院、農林畜牧作業組織(例如附設醫院、附設農場、附設林場)之場地及建築。"
                                                    ,"3.  本統計以「平方公尺」為統計單位。"
                                                    ,"資料來源：資料由【教育部高教司大學校院校務資料庫】之「校2. 校地校舍面積明細表」、【教育部技職司技專校院校務資料庫】之「表8-5校地校舍面積統計表」產出，並由【教育部統計處】彙整提供，以每年10月15日為統計基準日。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[]  {FormName
            ,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        ,"縣市別"
                        ,"校舍總樓地板面積","校地面積總計"
                        ,"可使用校地小計","可使用校地校舍基地","可使用校地露天運動場地","可使用校地其他校地"
                        ,"無法使用校地"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        ,"CITY"
                        , "DORM_FLOOR_AREA", "SCHOOL_SPACE_AREA"
                        , "TOTAL_SCHOOL_SPACE", "DORM_SCHOOL_SPACE", "SPORT_SCHOOL_SPACE", "OTHER_SCHOOL_SPACE"
                        , "UNABLE_SCHOOL_SPACE"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<StatSchoolBuildingsAndAreaViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                StatSchoolBuildingsAndAreaParameterRequest parameters = ParameterTranslate.Deserialize<StatSchoolBuildingsAndAreaParameterRequest>(Parameter);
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

        public CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<StatSchoolBuildingsAndAreaViewModel> FilterCard = FilterExecuting(Parameter, false);
            StatSchoolBuildingsAndAreaCardModel card = new StatSchoolBuildingsAndAreaCardModel();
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
                    card.CardList = (from filterdata in FilterCard
                                     select new StatSchoolBuildingsAndAreaCardModel()
                                     {
                                         Year = filterdata.YEAR,
                                         CountyName = filterdata.CITY,
                                         Area = filterdata.SCHOOL_SPACE_AREA,
                                         Definition = "",
                                     }).ToList<CardModel>();
                    card.IsCombine = true;
                }
                card.CurrentPeriod = Year.ToString();
                card.UnitOfMeasurement = "平方公尺";
            }
            card.HaveStatData = true;
            return card;
        }

        public IEnumerable<OpenDataSampleData> BuildSampleData(IEnumerable<StatSchoolBuildingsAndAreaViewModel> source)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .Select(m => new OpenDataSampleData { Year = m.Key.YEAR, ObjectId = m.Key.UNIVERSITY_KEY, Total = m.Sum(x => double.Parse(x.SCHOOL_SPACE_AREA.ToString())) })
                .ToList().OrderBy(p => p.Total);
            return sumList;
        }
    }
}