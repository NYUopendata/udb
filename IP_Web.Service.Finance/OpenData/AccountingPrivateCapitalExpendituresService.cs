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
    public class AccountingPrivateCapitalExpendituresService : FilterService<AccountingPrivateCapitalExpendituresViewModel, OPENDATA_ACCOUNTING_PRIVATE_CAPITAL_EXPENDITURES_REPORT_VIEW, AccountingPrivateCapitalExpenditures>, IAccountingPrivateCapitalExpendituresService
    {
        public AccountingPrivateCapitalExpendituresService()
            : this(new AccountingPrivateCapitalExpenditures())
        {
        }

        public AccountingPrivateCapitalExpendituresService(AccountingPrivateCapitalExpenditures obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            string[] arStats_Items =  {" "
                                                    , "統計說明"
                                                    , "一、學年度：係指【學年度】為篩選條件。"
                                                    , "二、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "三、學校名稱：係指【學校校名】。"
                                                    , "四、各項資本支出情形：係指機械儀器及設備、圖書及博物、無形資產、土地及土地改良物、房屋及建築、其他動產及不動產及合計。"
                                                    , "五、資料來源：資料由【教育部會計處】提供，以學校每年報送之決算資料為基礎公告。"
                                                    , "六、備註：本表之各項金額數據以新臺幣「千元」為統計單位。"
                        };
            return arStats_Items;
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header =  {ExportSheetFormName(IsAuthenticated), "學年度","學校類別", "學校統計處代碼", "學校"
                        , "機械儀器及設備(單位：千元)" , "圖書及博物(單位：千元)"
                        , "無形資產(單位：千元)", "土地及土地改良物(單位：千元)"
                        ,"房屋及建築(單位：千元)","其他動產及不動產(單位：千元)"
                        ,"合計 (單位：千元)"
                };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "YEAR", /*"BUILD_TYPE_NAME"*/ "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "D_5_COUNT", "D_6_COUNT", "D_7_COUNT", "D_8_COUNT", "D_9_COUNT"
                        , "D_10_COUNT", "D_11_COUNT"
                };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "財2-8.私立學校各項資本支出情形-以「校」統計";
        }

        public override IEnumerable<AccountingPrivateCapitalExpendituresViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<AccountingPrivateCapitalExpendituresViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingPrivateCapitalExpendituresParameterRequest parameters = JsonConvert.DeserializeObject<AccountingPrivateCapitalExpendituresParameterRequest>(Parameter);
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