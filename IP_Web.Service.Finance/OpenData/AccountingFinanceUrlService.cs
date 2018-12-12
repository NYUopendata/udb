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
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace IP_Web.Service.Finance.OpenData
{
    public class AccountingFinanceUrlService : FilterService<AccountingFinanceUrlViewModel, OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW, AccountingFinanceUrl>, IAccountingFinanceUrlService
    {
        public AccountingFinanceUrlService()
            : this(new AccountingFinanceUrl())
        {
        }

        public AccountingFinanceUrlService(AccountingFinanceUrl obj)
            : base(obj)
        { }

        public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        {
            var webTable = ContextManager.GetObjectSet(new ACCOUNTING_WEB_ADDRESS(), ContextManager.DataAccessHeip).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
            string sUpdateTime = (from A in webTable
                                      // where A.CLASS_ID == sClass_ID
                                  orderby A.TRX_DATE descending
                                  select A.TRX_DATE).First().ToString();

            DateTime datetime = DateTime.Parse(sUpdateTime);
            TaiwanCalendar cal = new TaiwanCalendar();

            sUpdateTime = (String.Format(" {0}年{1}月{2}日", cal.GetYear(datetime), datetime.Month, datetime.Day));

            if (IsAuthenticated)
            {
                string[] arStats_Items =   {" "
                                                    , "統計說明"
                                                    , "一、設立別：係指【國立】大學校院等分類。"
                                                    , "二、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
                                                    , "三、學校名稱：係指【學校校名】。"
                                                    ,"四、財務報表公告網址：係指學校財務報表公告網址。"
                                                    , "五、資料來源：資料由【教育部會計處】提供，並以學校決算數為主。"
                                                    , "六、備註：本表不包括臺北市立大學資訊。"
                        };
                return arStats_Items;
            }
            else
            {
                string[] arStats_Items =   {" "
                                                    , "統計說明"
                                                    , "一、設立別：係指【國立】大學校院等分類。"
                                                    , "二、學校類別：係指【一般大學、技專校院】等。"
                                                    , "三、學校名稱：係指【學校校名】。"
                                                    ,"四、財務報表公告網址：係指學校財務報表公告網址。"
                                                    , "五、資料來源：資料由【教育部會計處】提供，並以學校決算數為主。"
                                                    , "六、備註：本表不包括臺北市立大學資訊。"
                        };
                return arStats_Items;
            }
        }

        public override string[] ExportSheetHeader(bool IsAuthenticated)
        {
            string[] sheet_header = { ExportSheetFormName(IsAuthenticated), "設立別", "學校類別", "學校統計處代碼", "學校名稱", "財務報告公告網址" };
            return sheet_header;
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "URL" };
            return columnList;
        }

        public override string ExportSheetFormName(bool IsAuthenticated)
        {
            return "財1-4.國立學校財務報表公告網址";
        }

        public override IEnumerable<AccountingFinanceUrlViewModel> FilterExecuting(string Parameter)
        {
            IEnumerable<AccountingFinanceUrlViewModel> FilterData = base.GetAllbyMemory(ExportSheetFormName(true), x => x.ACTIVE.Equals("Y"));

            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingFinanceUrlParameterRequest parameters = JsonConvert.DeserializeObject<AccountingFinanceUrlParameterRequest>(Parameter);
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
            else
                FilterData = FilterData.Where(x => x.BUILD_TYPE_ID.Equals("Public"));
            return FilterData.OrderBy(x => x.YEAR).ThenBy(x => x.UNIVERSITY_ID);
        }

        public override CardModel GetTourCard(string Card, string Parameter)
        {
            throw new NotImplementedException();
        }
    }
}