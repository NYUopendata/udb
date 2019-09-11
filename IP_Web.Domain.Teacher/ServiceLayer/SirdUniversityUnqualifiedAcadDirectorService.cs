using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Teacher.OpenData;
using IP_Web.Domain.Teacher.ServiceLayer.Interface;
using IP_Web.Domain.Teacher.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using IP_Web.Domain.Teacher.ServiceLayer.PageParameter;
using IP_Web.Domain.Helper.PageParameter;
using System.Web;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Helper.ToruCard;
using IP_Web.Domain.Teacher.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;

namespace IP_Web.Domain.Teacher.ServiceLayer
{
    public class SirdUniversityUnqualifiedAcadDirectorService : ReadOnlyReportService<SirdUniversityUnqualifiedAcadDirectorViewModel, OPENDATA_T_SIRD_UNIVERSITY_UNQUALIFIED_ACAD_DIRECTOR_REPORT_VIEW>
        , ISirdUniversityUnqualifiedAcadDirectorService
    {
        public SirdUniversityUnqualifiedAcadDirectorService() : base(new SirdUniversityUnqualifiedAcadDirector())
        {
        }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =
                        {
                             " "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      ,"五、身分類別：係指該名主管之身分為【學術(學院)主管、學術(系、所、學位學程)主管、學術(科)主管】等類別。"
                                                      ,"六、學術主管不符合聘任資格之單位名稱："
                                                      ,"1.	學院主管：係指學校該學院主管應具「教授(教師證書)」資格，若不符，即不符合大學法第13條規定職級聘任之單位名稱。"
                                                      ,"2.	學系、所、學位學程主管："
                                                      ,"(1)係指學校該系、所、學位學程主管應具「副教授(教師證書)」以上資格，若不符，即不符合大學法第13條規定職級聘任之單位名稱。"
                                                      ,"(2)另藝術類、技術類科之系、所、學位學程主管應具「副教授級以上之專業技術人員資格(教師聘書)」，若不符，即不符合大學法第13條規定職級聘任之單位名稱。"
                                                      ,"3.	學科主管：係指學校學科主管應具「助理教授(教師證書)」以上或「助理教授級以上之專業及技術教師(教師聘書)」資格，若不符，即不符合專科學校法第17條之單位名稱。"
                                                      ,"七、資料來源：資料由【教育部高教司大學校院校務資料庫】之「教1.專兼任教師明細表」、「職2. 校長、一級行政主管及學術主管明細資料表」、【教育部技職司技專校院校務資料庫】之「表1-1.教師基本資料表」、「表13-9校長、一級行政主管、學術主管及各類中心主管明細資料表」產出，並由【教育部高教司】、【教育部技職司】彙整提供，以每年10月15日為統計基準日。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] {FormName,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                    ,"身分類別","學術主管不符合聘任資格之單位名稱"};
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR","BUILD_TYPE_NAME","UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID","UNIVERSITY_NAME"
                                          ,"D_5_COUNT","D_6_COUNT"
                                       };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdUniversityUnqualifiedAcadDirectorViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdUniversityUnqualifiedAcadDirectorParameterRequest parameters = ParameterTranslate.Deserialize<SirdUniversityUnqualifiedAcadDirectorParameterRequest>(Parameter);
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
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID)
                    .ThenBy(x => x.D_5_COUNT).ThenBy(x => x.D_6_COUNT);
            return _FilterResult;
        }

        public CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<SirdUniversityUnqualifiedAcadDirectorViewModel> FilterCard = FilterExecuting(Parameter, false);

            SirdUniversityUnqualifiedAcadDirectorCardModel card = new SirdUniversityUnqualifiedAcadDirectorCardModel();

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
                                     group filterdata by new { filterdata.YEAR, filterdata.UNIVERSITY_KEY } into TourCard
                                     select new SirdUniversityUnqualifiedAcadDirectorCardModel()
                                     {
                                         Year = TourCard.Key.YEAR,
                                         Total = TourCard.Count(),
                                         Definition = "",
                                     }).OrderBy(x => x.Year).ToList<CardModel>();
                    card.IsCombine = true;
                }
                card.CurrentPeriod = Year.ToString();
                card.UnitOfMeasurement = "人";
            }
            return card;
        }

        public IEnumerable<OpenDataSampleData> BuildSampleData(IEnumerable<SirdUniversityUnqualifiedAcadDirectorViewModel> source)
        {
            throw new System.NotImplementedException();
        }
    }
}