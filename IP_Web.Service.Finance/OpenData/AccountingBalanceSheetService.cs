using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Finance.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase.PageParameter;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.Finance.OpenData.Interface;
using IP_Web.Service.Finance.OpenData.PageParameter;
using IP_Web.Service.Finance.OpenData.ToruCard;
using IP_Web.Service.Finance.OpenData.ViewModel;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace IP_Web.Service.Finance.OpenData
{
    public class AccountingBalanceSheetService : FilterService<AccountingBalanceSheetViewModel, OPENDATA_ACCOUNTING_BALANCE_SHEET_REPORT_VIEW, AccountingBalanceSheet>, IAccountingBalanceSheetService
    {
        public AccountingBalanceSheetService()
            : this(new AccountingBalanceSheet())
        {
        }

        public AccountingBalanceSheetService(AccountingBalanceSheet obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] arStats_Items =  { " "
                                                      , "統計說明"
                                                      , "一、年度別：係指【年度】為篩選條件。"
                                                      , "二、設立別：係指【國立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、負債金額：係指【負債金額】，亦即負債總額扣除應付代管資產。"
                                                      , "六、總資產金額：係指【總資產金額】，亦即資產總額扣除代管資產淨額。"
                                                      , "七、負債占總資產比率(%)   ："
                                                      , "1.  負債占總資產比率＝（負債總額-應付代管資產）／（資產總額－代管資產淨額）"
                                                      , "2.  說明："
                                                      , "(1) 負債占總資產比率是表示負債總額在資產總額中的比重，是測度學校總資產中由債權人提供資金比率的大小。其比率愈高，學校的財務結構愈不安全，因此其比率愈小愈好。"
                                                      , "(2) 因代管資產非屬學校財產，應付代管資產非屬學校負債，故予以扣除。"
                                                      , "八、備註："
                                                      , "1.  國立清華大學及國立新竹教育大學於105年11月1日合併為國立清華大學，爰國立清華大學數據包括原國立新竹教育大學資料。"
                                                      ,"2.	國立高雄第一科技大學、國立高雄海洋科技大學及國立高雄應用科技大學為107年2月1日合併為國立高雄科技大學，爰106年度數據仍以合併前情形分開列示。"
                                                      , "3.  本表之各項金額數據以新臺幣「千元」為統計單位。另本表不包括臺北市立大學資訊。"
                                                      , "九、資料來源：資料由【教育部會計處】提供，並以學校決算數為主。"
                        };
                return arStats_Items;
            }
            else
            {
                string[] arStats_Items =  { " "
                                                      , "統計說明"
                                                      , "一、年度別：係指【年度】為篩選條件。"
                                                      , "二、設立別：係指【國立】大學校院等分類。"
                                                      , "三、學校類別：係指【一般大學、技專校院】等。"
                                                      , "四、學校名稱：係指【學校校名】。"
                                                      , "五、負債金額：係指【負債金額】，亦即負債總額扣除應付代管資產。"
                                                      , "六、總資產金額：係指【總資產金額】，亦即資產總額扣除代管資產淨額。"
                                                      , "七、負債占總資產比率(%)   ："
                                                      , "1.  負債占總資產比率＝（負債總額-應付代管資產）／（資產總額－代管資產淨額）"
                                                      , "2.  說明："
                                                      , "(1) 負債占總資產比率是表示負債總額在資產總額中的比重，是測度學校總資產中由債權人提供資金比率的大小。其比率愈高，學校的財務結構愈不安全，因此其比率愈小愈好。"
                                                      , "(2) 因代管資產非屬學校財產，應付代管資產非屬學校負債，故予以扣除。"
                                                      , "八、備註："
                                                      , "1.  國立清華大學及國立新竹教育大學於105年11月1日合併為國立清華大學，爰國立清華大學數據包括原國立新竹教育大學資料。"
                                                      , "2.  本表之各項金額數據以新臺幣「千元」為統計單位。另本表不包括臺北市立大學資訊。"
                                                      , "九、資料來源：資料由【教育部會計處】提供，並以學校決算數為主。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            if (IsAuthenticated)
            {
                string[] sheet_header = { ExportSheetFormName(IsAuthenticated), "年度別", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "負債金額(扣除應付代管資產)(單位：千元)", "總資產金額(扣除代管資產)(單位：千元)", "負債占總資產比率(%)(扣除代管資產及應付代管資產)" };
                return sheet_header;
            }
            else
            {
                string[] sheet_header = { ExportSheetFormName(IsAuthenticated), "年度別", "設立別", "學校類別", "學校統計處代碼", "學校名稱", "負債金額(單位：千元)", "總資產金額(單位：千元)", "負債占總資產比率(%)" };
                return sheet_header;
            }
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "財1-3.國立學校負債占總資產比率-以「校」統計";
        }

        private AccountingBalanceSheetParameterRequest parameters;

        public override IEnumerable<AccountingBalanceSheetViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<AccountingBalanceSheetViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));

            if (!string.IsNullOrEmpty(Parameter))
            {
                parameters = JsonConvert.DeserializeObject<AccountingBalanceSheetParameterRequest>(Parameter);
                if (!string.IsNullOrEmpty(parameters.AuditStatus) && parameters.AuditStatus.Equals("Y"))
                {
                    try
                    {
                        if (HttpContext.Current.User.Identity.IsAuthenticated)
                            FilterData = base.GetAllbyMemory(string.Format("{0}-{1}", "Audit", ExportSheetFormName(true)), x => x.ACTIVE.Equals("N"));
                    }
                    catch (HttpException)
                    {
                    }
                }
                FilterData = FilterData.Where(x => x.BUILD_TYPE_ID.Equals("Public"));
                if (parameters.Year != null && parameters.Year.Length > 0)
                    FilterData = FilterData.Where(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.ComputationYear != null && parameters.ComputationYear.Length > 0)
                    FilterData = FilterData.Where(x => parameters.ComputationYear.Contains(x.YEAR_TYPE));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                base.CurrentPageNumber = parameters.PageNumber;
                base.CurrentPageSize = parameters.PageSize;
            }
            else
                FilterData = FilterData.Where(x => x.BUILD_TYPE_ID.Equals("Public"));

            return FilterData.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            IEnumerable<AccountingBalanceSheetViewModel> FilterCard = FilterExecuting(Parameter);
            AccountingBalanceSheetCardModel card = new AccountingBalanceSheetCardModel();
            if (FilterCard.Count().Equals(0))
                card.IsEmpty = true;
            else
            {
                if (FilterCard.Select(x => new { university_id = x.UNIVERSITY_ID }).Distinct().Count() > 1)
                    card.IsCombine = false;
                else
                {
                    card = (from filterdata in FilterCard
                            where filterdata.YEAR.Equals(FilterCard.Max(x => x.YEAR))
                            select new AccountingBalanceSheetCardModel()
                            {
                                Year = filterdata.YEAR,
                                DebtsRatio = filterdata.D_7_COUNT,
                                Definition = "",
                            }).SingleOrDefault();

                    card.IsCombine = true;
                }
                card.IsEmpty = false;
            }

            return card;
        }
    }
}