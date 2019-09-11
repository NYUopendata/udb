using IP_Web.DataAccess.Heip;
using IP_Web.Domain.Finance.OpenData;
using IP_Web.Domain.Helper.ToruCard;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.PageParameter;
using IP_Web.Domain.Finance.ServiceLayer.ToruCard;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Entities.StatCard;

namespace IP_Web.Domain.Finance.ServiceLayer
{
    public class AccountingPrivateTuitionsFeesIncomeService : ReadOnlyReportService<AccountingTuitionsFeesIncomeViewModel, OPENDATA_ACCOUNTING_TUITIONS_FEES_INCOME_REPORT_VIEW>, IAccountingPrivateTuitionsFeesIncomeService
    {
        public AccountingPrivateTuitionsFeesIncomeService() : base(new AccountingTuitionsFeesIncome())
        {
        }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =   {" "
                                                      , "統計說明"
                                                      , "一、年度別：係指【學年度】為篩選條件。"
                                                      , "二、設立別：係指【私立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、學雜費收入：	係指學校【學雜費收入】，為私立學校決算「收支餘絀表」之「學雜費收入」。"
                                                      , "六、總收入 ：係指學校【總收入】，為私立學校決算「收支餘絀表」之「各項收入(經常門)」+「現金收支概況表」之「出售資產現金收入(資本門)」。"
                                                      , "七、學雜費收入占總收入之比率(%)：係指學校【學雜費收入占總收入比率】，係指學校收入來源中，仰賴學雜費收入之比率，其比率愈高，將顯示學校越容易受學生招生情形，影響學校整體收入。"
                                                      , "八、備註："
                                                      ,"1.本表之各項金額數據以新臺幣「千元」為統計單位。"
                                                      ,"2.	105學年度決算尚未備查者：明道大學。106學年度決算尚未備查者：明道大學、亞太學校財團法人亞太創意技術學院。"
                                                      , "九、資料來源：資料由【教育部會計處】提供，並以學校決算數為主。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] { FormName, "年度別", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "學雜費收入(單位：千元)", "業務總收入(總收入)(單位：千元)", "學雜費收入占總收入之比率(%)" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "TUITION_INCOME", "TOTAL_INCOME", "INCOME_PERCENT" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<AccountingTuitionsFeesIncomeViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            AddCondition(x => x.BUILD_TYPE_ID.Equals("Private"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingTuitionsFeesIncomeParameterRequest parameters = ParameterTranslate.Deserialize<AccountingTuitionsFeesIncomeParameterRequest>(Parameter);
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

        public CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<AccountingTuitionsFeesIncomeViewModel> FilterCard = FilterExecuting(Parameter, false);

            AccountingTuitionsFeesIncomeCardModel card = new AccountingTuitionsFeesIncomeCardModel();

            if (FilterCard.Count().Equals(0))
                card.IsEmpty = true;
            else
            {
                int Year = FilterCard.Max(x => x.YEAR);
                FilterCard = FilterCard.Where(x => x.YEAR.Equals(Year));
                if (FilterCard.Select(x => new { university_id = x.UNIVERSITY_ID }).Distinct().Count() > 1)
                    card.IsCombine = false;
                else
                {
                    card = (from filterdata in FilterCard
                            select new AccountingTuitionsFeesIncomeCardModel()
                            {
                                Year = filterdata.YEAR,
                                TuitionsRatio = filterdata.INCOME_PERCENT,
                                Definition = "",
                            }).SingleOrDefault();

                    card.IsCombine = true;
                }
                card.CurrentPeriod = Year.ToString();
                card.UnitOfMeasurement = "千元";
            }
            card.HaveStatData = true;
            return card;
        }

        public IEnumerable<OpenDataSampleData> BuildSampleData(IEnumerable<AccountingTuitionsFeesIncomeViewModel> source)
        {
            var sumList = source
                .Where(x => x.BUILD_TYPE_ID.Equals("Private"))
                .GroupBy(x => new { x.YEAR, x.UNIVERSITY_KEY }).Select(m => new OpenDataSampleData
                {
                    Year = m.Key.YEAR,
                    ObjectId = m.Key.UNIVERSITY_KEY,
                    Total = m.Sum(x => double.Parse(x.INCOME_PERCENT.ToString()))
                }).ToList().OrderBy(p => p.Total);
            return sumList;
        }
    }
}