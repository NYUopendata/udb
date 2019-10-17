using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Finance.OpenData;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.PageParameter;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Finance.ServiceLayer.ToruCard;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.Finance.ServiceLayer
{
    public class AccountingPrivateFinancialStatusFollowUpService : ReadOnlyReportService<AccountingPrivateFinancialStatusFollowUpViewModel, OPENDATA_ACCOUNTING_PRIVATE_FINANCIAL_STATUS_FOLLOW_UP_REPORT_VIEW>
        , IAccountingPrivateFinancialStatusFollowUpService
    {
        public AccountingPrivateFinancialStatusFollowUpService(
            IAccountingPrivateFinancialStatusFollowUp accountingPrivateFinancialStatusFollowUp
        , AccountingPrivateFinancialStatusFollowUpDefinitionCollection accountingPrivateFinancialStatusFollowUpDefinitionCollection
            ) : base(accountingPrivateFinancialStatusFollowUp, accountingPrivateFinancialStatusFollowUpDefinitionCollection)
        {
        }

        //public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        //{
        //    string[] arStats_Items =  {" "
        //                                            , "統計說明"
        //                                            , "一、查核年度：係指【查核年度】為篩選條件。"
        //                                            , "二、設立別：係指【私立】大學校院等分類。"
        //                                            , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
        //                                            , "四、學校名稱：係指【學校校名】。"
        //                                            , "五、受查範圍(學年度)：學校受查之財務狀況資料學年度，係於每年8月1日開始，至次年7月31日終了，並以年度開始日之中華民國紀元年次為其會計年度名稱。"
        //                                            , "六、未發現重大異常情形：本部對該校財務狀況抽查未發現重大異常，且未違反相關規定。"
        //                                            , "七、須持續追蹤改善："
        //                                            ,"1.	交易循環：依營運活動之交易類型加以區分。"
        //                                            ,"2. 建議改進事項：違反相關規定或流程，該校須辦理改善。"
        //                                            ,"3.  更正事項：違反相關規定或流程，該校須進行事項之更正。"
        //                                            ,"4.  收回事項：違反相關規定或流程，該校須辦理款項之收回。"
        //                                            ,"5.  其他事項：違反相關規定或流程，該校須辦理非以上各項之情事。"
        //                                            , "八、備註："
        //                                            ,"1.	查核年度：係指本部辦理查核私立學校之中華民國紀元年。"
        //                                            ,"2.	本部持續追蹤改善結果說明：本部預計每半年定期更新後續追蹤改善結果。"
        //                                            ,"3.	本表資料為教育部委託會計師抽查私立各校財務狀況之結果。"
        //                                            , "九、資料由【教育部會計處】提供，以會計師每年抽查私立各校財務狀況之執行協議程序報告書為基礎，且以高等教育司、技術及職業教育司每年追蹤各私校就會計師抽查其財務狀況結果之改善情形為基礎公告。"
        //                };
        //    return arStats_Items;
        //}

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] { FormName, "查核年度","設立別","學校類別" , "學校統計處代碼","學校名稱"
                        , "受查範圍(學年度)" , "未發現重大異常情形"
                        ,"須持續追蹤改善(交易循環；建議改進事項、更正事項、收回事項、其他事項；件)"
                        ,"本部持續追蹤改善結果說明"
                        ,"備註"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME","AUDIT_RANGE"
                    , "NO_ABNORMALITIES", "CONTINUOUS_TRACKING"
                        , "IMPROVED_RESULTS_DESCRIPTION", "COMMENT"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<AccountingPrivateFinancialStatusFollowUpViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingPrivateFinancialStatusFollowUpParameterRequest parameters = ParameterTranslate.Deserialize<AccountingPrivateFinancialStatusFollowUpParameterRequest>(Parameter);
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

        public StatCardModel BuildSampleData(IEnumerable<AccountingPrivateFinancialStatusFollowUpViewModel> source, string objectId)
        {
            var sumList = source
                         .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                         .Select(m => new OpenDataSampleData
                         {
                             Year = m.Key.YEAR,
                             ObjectId = m.Key.UNIVERSITY_KEY,
                             Total = m.Count()
                         })
                         .ToList().OrderBy(p => p.Total);
            AccountingPrivateFinancialStatusFollowUpCardModel card = new AccountingPrivateFinancialStatusFollowUpCardModel(sumList, objectId);
            card.ReportName = "查核私立各校財務狀況結果及追蹤辦理情形";
            //card.UnitOfMeasurement = "%";
            return card;
        }
    }
}