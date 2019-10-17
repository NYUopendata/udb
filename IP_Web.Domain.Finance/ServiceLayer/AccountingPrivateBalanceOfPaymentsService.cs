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
using IP_Web.Domain.Finance.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.Finance.ServiceLayer
{
    public class AccountingPrivateBalanceOfPaymentsService : ReadOnlyReportService<AccountingPrivateBalanceOfPaymentsViewModel, OPENDATA_ACCOUNTING_PRIVATE_BALANCE_OF_PAYMENTS_REPORT_VIEW>, IAccountingPrivateBalanceOfPaymentsService
    {
        public AccountingPrivateBalanceOfPaymentsService(
            IAccountingPrivateBalanceOfPayments accountingPrivateBalanceOfPayments
        , AccountingPrivateBalanceOfPaymentsDefinitionCollection accountingPrivateBalanceOfPaymentsDefinitionCollection
            ) : base(accountingPrivateBalanceOfPayments, accountingPrivateBalanceOfPaymentsDefinitionCollection)
        {
        }

        //public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        //{
        //    string[] arStats_Items =  { " "
        //                                              , "統計說明"
        //                                              , "一、年度別：係指【學年度】為篩選條件。"
        //                                              , "二、設立別：係指【私立】大學校院等分類。"
        //                                              , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
        //                                              , "四、學校名稱：係指【學校校名】。"
        //                                              , "五、各項收入：凡該學年度交易或其他事項所產生之資產增加或負債減少等各種收益或利得。包括學雜費收入、推廣教育收入、產學合作收入、其他教學活動收入、補助及受贈收入、附屬機構收益、財務收入、銷貨收入、其他收入。"
        //                                              , "六、各項支出：凡該學年度交易或其他事項所產生之資產減少或負債增加等各種費用或短絀。包括董事會支出、行政管理支出、教學研究及訓輔支出、獎助學金支出、推廣教育支出、產學合作支出、其他教學活動支出、附屬機構損失、財務費用、銷貨成本、其他支出。"
        //                                              , "七、本期餘絀：凡學校該學年度賸餘或短絀者屬之。"
        //                                              , "八、累積餘絀：凡學校截至本期止累積之賸餘或累積之短絀，與會計政策變動及前期錯誤更正累積影響數等屬之。(108首次新增)"
        //                                              , "九、備註："
        //                                              ,"1.本表之各項金額數據以新臺幣「千元」為統計單位。"
        //                                              ,"2.	105學年度決算尚未備查者：明道大學。106學年度決算尚未備查者：明道大學、亞太學校財團法人亞太創意技術學院。"
        //                                              , "十、資料來源：資料由【教育部會計處】提供，並以學校決算數為主。"
        //                };
        //    return arStats_Items;
        //}

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] { FormName, "學年度", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "收支餘絀情形(單位：千元)各項收入", "收支餘絀情形(單位：千元)各項支出", "收支餘絀情形(單位：千元)本期餘絀", "累積餘絀(單位：千元)(108新增)" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "INCOME", "EXPENDITURE", "SURPLUS_OR_DEFICIT", "ACCUMULATION_SURPLUS_OR_DEFICIT" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<AccountingPrivateBalanceOfPaymentsViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            AddCondition(x => x.BUILD_TYPE_ID.Equals("Private"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingPrivateBalanceOfPaymentsParameterRequest parameters = ParameterTranslate.Deserialize<AccountingPrivateBalanceOfPaymentsParameterRequest>(Parameter);
                if (parameters.Year != null && parameters.Year.Length > 0)
                    AddCondition(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.ComputationYear != null && parameters.ComputationYear.Length > 0)
                    AddCondition(x => parameters.ComputationYear.Contains(x.YEAR_TYPE));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public StatCardModel BuildSampleData(IEnumerable<AccountingPrivateBalanceOfPaymentsViewModel> source, string objectId)
        {
            var sumList = source
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY })
                .SelectMany(m => new List<OpenDataSampleData>()
                {
                    new OpenDataSampleData{
                        Year = m.Key.YEAR
                    , ObjectId = m.Key.UNIVERSITY_KEY
                    , ItemType = "Surplus"
                    ,Total=m.Sum(x => double.Parse(x.SURPLUS_OR_DEFICIT.ToString()))
                    },
                    new OpenDataSampleData{
                        Year = m.Key.YEAR
                    , ObjectId = m.Key.UNIVERSITY_KEY
                    , ItemType = "AccumulatedSurplus"
                    ,Total=m.Sum(x => double.Parse(x.ACCUMULATION_SURPLUS_OR_DEFICIT.ToString()=="..."?(0).ToString():x.ACCUMULATION_SURPLUS_OR_DEFICIT.ToString() ))
                    },
                }).ToList();
            AccountingPrivateBalanceOfPaymentsCardModel card = new AccountingPrivateBalanceOfPaymentsCardModel(sumList, objectId);
            card.ReportName = "收支餘絀情形";
            card.UnitOfMeasurement = "千元";
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("Surplus")), objectId, "本期餘絀", "千元");
            card.AddSampleData(sumList.Where(x => x.ItemType.Equals("AccumulatedSurplus")), objectId, "累積餘絀", "千元");
            return card;
        }
    }
}