using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Student.OpenData;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Student.ServiceLayer.Interface;
using IP_Web.Domain.Student.ServiceLayer.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Helper.ToruCard;
using IP_Web.Domain.Student.ServiceLayer.PageParameter;
using IP_Web.Domain.Helper.PageParameter;
using System.Web;
using IP_Web.Domain.Student.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;

namespace IP_Web.Domain.Student.ServiceLayer
{
    public class SirdUniversityParticipationService : ReadOnlyReportService<SirdUniversityParticipationViewModel, OPENDATA_S_SIRD_UNIVERSITY_PARTICIPATION_REPORT_VIEW>, ISirdUniversityParticipationService
    {
        public SirdUniversityParticipationService() : base(new SirdUniversityParticipation())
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
                                                      , "五、學制班別：係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                      , "六、參與競賽獲獎人次：係指【在學學生】以學校名義參加主辦方【臺灣地區(含臺澎金馬)；大陸、港、澳地區；其他地區】等競賽之獲獎人次，每場競賽至少3間學校(含)以上參與，並以獲獎日期落於統計時間內為計算基準。"
                                                      , "七、學生論文出版及展演活動：係指【在學學生】論文以專書出版或出版在具匿名審查制度之期刊、研討會發表(壁報)論文篇數及人次或校外展演活動數及人次，並以出版日期或實際展演日期落於統計時間內為計算基準。本表項目不包含學位論文、畢業展覽、系所自辦之研究生論文研討會。"
                                                      , "八、在學學生出席國際會議人次：係指【在學學生】出席國際會議之學生人次，主辦方為【臺灣地區(含臺澎金馬)；大陸、港、澳地區；其他地區】等，並以實際出席會議日期落於統計時間內為計算基準。"
                                                      , "九、資料來源：資料由【教育部高教司大學校院校務資料庫】之「學19.學生參與競賽、論文出版等成效統計表」、【教育部技職司技專校院校務資料庫】之「表4-8-4.學生參與競賽、論文出版等成效統計表」提供，每年10月統計前一學年度資料。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[]
        {FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱","學制班別"
            , "參與競賽獲獎人次", "學生論文出版及展演活動篇數(場數)", "學生論文出版及展演活動人次", "在學學生出席國際會議人次" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "HEIP_SYSTEM_NAME"
                        , "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;
        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdUniversityParticipationViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdUniversityParticipationParameterRequest parameters = ParameterTranslate.Deserialize<SirdUniversityParticipationParameterRequest>(Parameter);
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
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.SORTING_CODE);

            return _FilterResult;
        }

        public CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<SirdUniversityParticipationViewModel> FilterCard = FilterExecuting(Parameter, false);

            SirdUniversityParticipationCardModel card = new SirdUniversityParticipationCardModel();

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
                            select new SirdUniversityParticipationCardModel()
                            {
                                Year = TourCard.Key.YEAR,
                                Competition = TourCard.Sum(x => x.D_6_COUNT),
                                Thesis = TourCard.Sum(x => x.D_8_COUNT),
                                InternationalConference = TourCard.Sum(x => x.D_9_COUNT),
                                Definition = "",
                            }).OrderBy(x => x.Year).SingleOrDefault();
                    card.IsCombine = true;
                }
                card.CurrentPeriod = Year.ToString();
                card.UnitOfMeasurement = "人次";
            }
            return card;
        }

        public IEnumerable<OpenDataSampleData> BuildSampleData(IEnumerable<SirdUniversityParticipationViewModel> source)
        {
            throw new NotImplementedException();
        }
    }
}