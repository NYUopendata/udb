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
    public class SirdSchoolFeesChargesStandardsService : ReadOnlyReportService<SirdSchoolFeesChargesStandardsViewModel, OPENDATA_U_SIRD_SCHOOL_FEES_CHARGES_STANDARDS_REPORT_VIEW>, ISirdSchoolFeesChargesStandardsService
    {
        public SirdSchoolFeesChargesStandardsService() : base(new SirdSchoolFeesChargesStandards())
        {
        }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items = { " "
                                                      , "統計說明"
                                                      , "一、學年度：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【公立、私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      ,"五、系所名稱：係指【學校系、所、學位學程】之名稱。"
                                                      ,"六、學制班別(日間)：係指本國籍日間【二專(日間)、五專、學士班(日間)】等學制班別；其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"
                                                      ,"七、學費收費基準："
                                                      ,"1.	學校依據大學法、私立學校法及專科以上學校學雜費收取辦法規定向學生收取【學費；雜費】等費用。"
                                                      ,"2.	係指學校向日間學士班以下之「本國籍學生」收取【學費】收費基準；「學費」係指與教學活動直接相關，用以支付學校教學、訓輔、研究、人事所需之費用，不包括境外學生之學費收費基準。"
                                                      ,"八、雜費收費基準：係指學校向日間學士班以下之「本國籍學生」收取【雜費】之收費基準；「雜費」指與教學活動間接相關，用以支付學校行政、業務、實驗、基本設備使用所需之費用，不包括境外學生之雜費收費基準。"
                                                      ,"九、資料來源：資料由【教育部高教司大學校院校務資料庫】之「校24.日間學制學士班以下學費、雜費收費基準-以「系(所)」統計」、【教育部技職司技專校院校務資料庫】之「表13-8.學校學制資料表」提供，以每年10月15日為統計基準日。"
                                                      ,"十、備註：各校詳細收費標準，依各校通知單資訊辦理。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[]  {FormName
            ,"學年度", "設立別", "學校類別","學校統計處代碼", "學校名稱"
                        ,"系所名稱","學制班別(日間)","學費收費基準","雜費收費基準","備註"};
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","ISCED_NAME","HEIP_SYSTEM_NAME"
                        , "D_5_COUNT", "D_6_COUNT", "D_7_COUNT"
						//, "D_9_COUNT"
                        //, "D_10_COUNT"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<SirdSchoolFeesChargesStandardsViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                SirdSchoolFeesChargesStandardsParameterRequest parameters = ParameterTranslate.Deserialize<SirdSchoolFeesChargesStandardsParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.EduSystem != null && parameters.EduSystem.Length > 0)
                    AddCondition(x => parameters.EduSystem.Contains(x.HEIP_SYSTEM_ID));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        //public CardModel GetTourCard(string Card, string Parameter)
        //{
        //    IEnumerable<SirdSchoolFeesChargesStandardsViewModel> FilterCard = FilterExecuting(Parameter, false);
        //    SirdSchoolFeesChargesStandardsCardModel card = new SirdSchoolFeesChargesStandardsCardModel();
        //    if (FilterCard.Count().Equals(0))
        //        card.HaveTargetData = true;
        //    else
        //    {
        //        int Year = FilterCard.Max(x => int.Parse(x.YEAR));
        //        FilterCard = FilterCard.Where(x => x.YEAR.Equals(Year));
        //        if (FilterCard.Select(x => new { x.UNIVERSITY_ID }).Distinct().Count() > 1)
        //            card.IsCombine = false;
        //        else
        //        {
        //            card.Year = FilterCard.FirstOrDefault().YEAR;
        //            card.Tuition = FilterCard.FirstOrDefault().D_5_COUNT;
        //            card.MiscellaneousCharge = FilterCard.FirstOrDefault().D_6_COUNT;
        //            card.Definition = "";
        //            card.IsCombine = true;
        //        }
        //        card.CurrentPeriod = Year.ToString();
        //    }
        //    return card;
        //}

        public CardModel BuildSampleData(IEnumerable<SirdSchoolFeesChargesStandardsViewModel> source, string objectId)
        {
            SirdSchoolFeesChargesStandardsCardModel card = new SirdSchoolFeesChargesStandardsCardModel();
            //if (source.Count().Equals(0))
            card.HaveTargetData = true;
            card.UnitOfMeasurement = "人";
            return card;
        }
    }
}