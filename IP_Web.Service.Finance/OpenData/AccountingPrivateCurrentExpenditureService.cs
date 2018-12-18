using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Finance.OpenData;
using IP_Web.ReportBase.ExecuteResult;
using IP_Web.ReportBase.ToruCard;
using IP_Web.Service.Base.BaseModel;
using IP_Web.Service.Finance.OpenData.Interface;
using IP_Web.Service.Finance.OpenData.PageParameter;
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
    public class AccountingPrivateCurrentExpenditureService : FilterService<AccountingPrivateCurrentExpenditureViewModel, OPENDATA_ACCOUNTING_PRIVATE_CURRENT_EXPENDITURE_REPORT_VIEW, AccountingPrivateCurrentExpenditure>, IAccountingPrivateCurrentExpenditureService
    {
        public AccountingPrivateCurrentExpenditureService()
            : this(new AccountingPrivateCurrentExpenditure())
        {
        }

        public AccountingPrivateCurrentExpenditureService(AccountingPrivateCurrentExpenditure obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =  {" "
                                                    , "統計說明"
                                                    , "一、學年度：係指【學年度】為篩選條件。"
                                                    , "二、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "三、學校：係指【學校校名】。"
                                                    , "四、各項經常支出情形"
                                                    ,"1. 係指人事費支出(含退休撫卹+超額年金)、業務費(不含折舊及攤銷)、折舊及攤銷、獎學金支出、補助弱勢清寒學生之助學性支出、建築物及設備之維護費用、利息費用、(各項投資、基金及附屬機構損失)、其他校務支出及合計。"
                                                    ,"2. 業務費係學校處理一般事務所需之各項費用，包括行政及教學所需之文具、紙張、印刷、郵電、水電、運費、差旅費、租金、保險費、燃料、物品、公關、慶典福利、研究訓練、進修補助及各項雜支等屬之。"
                                                    ,"3. 其他校務支出主要為學校試務費、財產交易短絀、雜項支出與董事會之出席及交通費等。"
                                                    , "五、資料來源：資料由【教育部會計處】提供，以學校每年報送之決算資料為基礎公告。"
                                                    , "六、備註：本表之各項金額數據以新臺幣「千元」為統計單位。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated), "學年度","學校類別", "學校統計處代碼", "學校"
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
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR"/*, "BUILD_TYPE_NAME"*/, "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME"
                        , "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
                        , "D_10_COUNT", "D_11_COUNT", "D_12_COUNT", "D_13_COUNT", "D_14_COUNT", "D_15_COUNT", "D_16_COUNT", "D_17_COUNT", "D_18_COUNT", "D_19_COUNT"
                        , "D_20_COUNT", "D_21_COUNT", "D_22_COUNT", "D_23_COUNT", "D_24_COUNT"
                };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "財2-7.私立學校各項經常支出情形-以「校」統計";
        }

        public override IEnumerable<AccountingPrivateCurrentExpenditureViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<AccountingPrivateCurrentExpenditureViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingPrivateCurrentExpenditureParameterRequest parameters = JsonConvert.DeserializeObject<AccountingPrivateCurrentExpenditureParameterRequest>(Parameter);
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
                if (parameters.Year != null && parameters.Year.Length > 0)
                    FilterData = FilterData.Where(x => parameters.Year.Contains(x.YEAR.ToString()));
                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    FilterData = FilterData.Where(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    FilterData = FilterData.Where(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
                base.CurrentPageNumber = parameters.PageNumber;
                base.CurrentPageSize = parameters.PageSize;
            }
            return FilterData.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            throw new NotImplementedException();
        }
    }
}