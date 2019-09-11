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
using IP_Web.Domain.Helper.ToruCard;
using IP_Web.Domain.Finance.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard;

namespace IP_Web.Domain.Finance.ServiceLayer
{
    public class AccountingPrivateCurrentExpenditureService : ReadOnlyReportService<AccountingPrivateCurrentExpenditureViewModel, OPENDATA_ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE_REPORT_VIEW>, IAccountingPrivateCurrentExpenditureService
    {
        public AccountingPrivateCurrentExpenditureService() : base(new AccountingPrivateCurrentExpenditure())
        {
        }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =  {" "
                                                    , "統計說明"
                                                    , "一、學年度：係指【學年度】為篩選條件。"
                                                    , "二、設立別：係指【私立】大學校院等分類。"
                                                    , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "四、學校名稱：係指【學校校名】。"
                                                    , "五、各項經常支出情形"
                                                    ,"1. 係指人事費支出(含退休撫卹+超額年金)、業務費(不含折舊及攤銷)、折舊及攤銷、獎學金支出、補助弱勢清寒學生之助學性支出、建築物及設備之維護費用、利息費用、(各項投資、基金及附屬機構損失)、其他校務支出及合計。"
                                                    ,"2. 業務費係學校處理一般事務所需之各項費用，包括行政及教學所需之文具、紙張、印刷、郵電、水電、運費、差旅費、租金、保險費、燃料、物品、公關、慶典福利、研究訓練、進修補助及各項雜支等屬之。"
                                                    ,"3. 其他校務支出主要為學校試務費、財產交易短絀、雜項支出與董事會之出席及交通費等。"
                                                    , "六、資料來源：資料由【教育部會計處】提供，以學校每年報送之決算資料為基礎公告。"
                                                    , "七、備註："
                                                    ,"1.本表之各項金額數據以新臺幣「千元」為統計單位。"
                                                    ,"2.	105學年度決算尚未備查者：明道大學。106學年度決算尚未備查者：明道大學、亞太學校財團法人亞太創意技術學院。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] { FormName, "學年度","設立別","學校類別", "學校統計處代碼", "學校名稱"
                        , "人事費支出(含退休撫卹+超額年金)金額(單位：千元)" , "人事費支出(含退休撫卹+超額年金)(%)"
                        , "業務費(不含折舊及攤銷)金額(單位：千元)", "業務費(不含折舊及攤銷)(%)"
                        ,"折舊及攤銷金額(單位：千元)","折舊及攤銷(%)"
                        ,"獎學金支出金額(單位：千元)","獎學金支出(%)"
                        ,"補助弱勢清寒學生之助學性支出金額(單位：千元)","補助弱勢清寒學生之助學性支出(%)"
                        ," 建築物及設備之維護費用金額(單位：千元)"," 建築物及設備之維護費用(%)"
                        ,"利息費用金額(單位：千元)","利息費用(%)"
                        ,"各項投資、基金及附屬機構損失金額(單位：千元)","各項投資、基金及附屬機構損失(%)"
                        ,"其他校務支出金額(單位：千元)","其他校務支出(%)"
                        ,"合計金額(單位：千元)","合計(%)"
                };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        , "PERSONNEL", "PERSONNEL_PERCENT", "AGENCY", "AGENCY_PERCENT"
                        , "DEPRECIATION", "DEPRECIATION_PERCENT", "SCHOLARSHIP", "SCHOLARSHIP_PERCENT"
                        , "SUBSIDIZE", "SUBSIDIZE_PERCENT", "MAINTENANCE", "MAINTENANCE_PERCENT"
                        , "INTEREST_EXPENSE", "INTEREST_EXPENSE_PERCENT"
                        , "INVESTMENT_LOSS", "INVESTMENT_LOSS_PERCENT"
                        , "OTHER", "OTHER_PERCENT", "TOTAL", "TOTAL_PERCENT"
                };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<AccountingPrivateCurrentExpenditureViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingPrivateCurrentExpenditureParameterRequest parameters = ParameterTranslate.Deserialize<AccountingPrivateCurrentExpenditureParameterRequest>(Parameter);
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
            IEnumerable<AccountingPrivateCurrentExpenditureViewModel> FilterCard = FilterExecuting(Parameter, false);
            AccountingPrivateCurrentExpenditureCardModel card = new AccountingPrivateCurrentExpenditureCardModel();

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
                    card.Year = FilterCard.FirstOrDefault().YEAR;
                    card.Total = FilterCard.FirstOrDefault().TOTAL;
                    card.Definition = "";
                    card.IsCombine = true;
                }
                card.CurrentPeriod = Year.ToString();
                card.UnitOfMeasurement = "千元";
            }
            card.HaveStatData = true;
            return card;
        }

        public IEnumerable<OpenDataSampleData> BuildSampleData(IEnumerable<AccountingPrivateCurrentExpenditureViewModel> source)
        {
            var sumList = source
                .Where(x => x.BUILD_TYPE_ID.Equals("Private"))
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY }).Select(m => new OpenDataSampleData
                {
                    Year = m.Key.YEAR,
                    ObjectId = m.Key.UNIVERSITY_KEY,
                    Total = m.Sum(x => double.Parse(x.TOTAL.ToString()))
                }).ToList().OrderBy(p => p.Total);
            return sumList;
        }
    }
}