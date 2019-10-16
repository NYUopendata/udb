using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Helper.PageParameter;
using IP_Web.Domain.Finance.OpenData;
using IP_Web.Domain.Service.Report;
using IP_Web.Domain.Finance.ServiceLayer.Interface;
using IP_Web.Domain.Finance.ServiceLayer.PageParameter;
using IP_Web.Domain.Finance.ServiceLayer.ViewModel;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Web;
using IP_Web.Service.System;
using IP_Web.Domain.Entities.StatCard;
using IP_Web.Domain.Finance.ServiceLayer.ToruCard;
using IP_Web.Domain.Entities.StatCard.Sample;
using IP_Web.Domain.Finance.OpenData.Interface;
using IP_Web.Domain.Finance.ServiceLayer.StatDefinition;

namespace IP_Web.Domain.Finance.ServiceLayer
{
    public class AccountingPrivateFinanceUrlService : ReadOnlyReportService<AccountingPrivateFinanceUrlViewModel, OPENDATA_ACCOUNTING_FINANCE_URL_REPORT_VIEW>, IAccountingPrivateFinanceUrlService
    {
        public AccountingPrivateFinanceUrlService(
            IAccountingFinanceUrl accountingFinanceUrl
        , AccountingPrivateFinanceUrlDefinitionCollection accountingPrivateFinanceUrlDefinitionCollection
            ) : base(accountingFinanceUrl, accountingPrivateFinanceUrlDefinitionCollection)
        {
        }

        //public override string[] ExportStatisticalDefinition(bool IsAuthenticated)
        //{
        //    var webTable = ContextManager.GetObjectSet(new ACCOUNTING_WEB_ADDRESS(), ContextManager.DataAccessHeip).Where(x => x.ACTIVE.Equals("Y")).AsNoTracking().ToList();
        //    string sUpdateTime = (from A in webTable
        //                              // where A.CLASS_ID == sClass_ID
        //                          orderby A.TRX_DATE descending
        //                          select A.TRX_DATE).First().ToString();

        //    DateTime datetime = DateTime.Parse(sUpdateTime);
        //    TaiwanCalendar cal = new TaiwanCalendar();

        //    sUpdateTime = (String.Format(" {0}年{1}月{2}日", cal.GetYear(datetime), datetime.Month, datetime.Day));

        //    string[] arStats_Items =   {" "
        //                                            , "統計說明"
        //                                            , "一、設立別：係指【私立】大學校院等分類。"
        //                                            , "二、學校類別：係指【一般大學、技專校院、宗教研修學院】等。"
        //                                            , "三、學校名稱：係指【學校校名】。"
        //                                            ,"四、財務報表公告網址：係指學校財務報表公告網址。"
        //                                            , "五、資料來源：資料由【教育部會計處】提供，並以學校決算數為主。"
        //                                            , "六、備註："
        //                                            ,"資料更新時間 : "+ GetFinUrlUpdateTime()
        //                };
        //    return arStats_Items;
        //}

        public override string[] ExportSheetHeader(string FormName)
        {
            return new string[] { FormName, "設立別", "學校類別", "學校統計處代碼", "學校名稱", "財務報表公告網址" };
        }

        public override string[] ExportSheetColumn(bool IsAuthenticated)
        {
            string[] columnList = { "BUILD_TYPE_NAME", "UNIVERSITY_TYPE_NAME", "UNIVERSITY_ID", "UNIVERSITY_NAME", "URL" };
            return columnList;
        }

        public override string ExportSheetFormName => string.Empty;

        public override bool IsReportAuditOperator => true;

        public override IEnumerable<AccountingPrivateFinanceUrlViewModel> FilterExecuting(string Parameter, bool IsAudit)
        {
            if (IsAudit)
                AddCondition(x => x.ACTIVE.Equals("N"));
            else
                AddCondition(x => x.ACTIVE.Equals("Y"));
            AddCondition(x => x.BUILD_TYPE_ID.Equals("Private"));
            if (!string.IsNullOrEmpty(Parameter))
            {
                AccountingFinanceUrlParameterRequest parameters = ParameterTranslate.Deserialize<AccountingFinanceUrlParameterRequest>(Parameter);

                if (parameters.BuildType != null && parameters.BuildType.Length > 0)
                    AddCondition(x => parameters.BuildType.Contains(x.BUILD_TYPE_ID.ToUpper()));
                if (parameters.UniversityType != null && parameters.UniversityType.Length > 0)
                    AddCondition(x => parameters.UniversityType.Contains(x.UNIVERSITY_TYPE_ID));
                if (parameters.UniversityList != null && parameters.UniversityList.Length > 0)
                    AddCondition(x => parameters.UniversityList.Contains(x.UNIVERSITY_KEY));
                if (parameters.UniversityKey != null && parameters.UniversityKey.Length > 0)
                    AddCondition(x => x.UNIVERSITY_KEY.Equals(parameters.UniversityKey));
            }
            _FilterResult = _FilterResult.OrderBy(x => x.UNIVERSITY_ID);
            return _FilterResult;
        }

        public string GetFinUrlUpdateTime()
        {
            TaiwanCalendar cal = new TaiwanCalendar();
            string sUpdateTime = GetAll().Where(x => x.BUILD_TYPE_ID.Contains("Private")).Max(x => x.TRX_DATE);

            DateTime datetime = DateTime.Parse(sUpdateTime);
            sUpdateTime = $"{cal.GetYear(datetime)}年{ datetime.Month}月{datetime.Day}日";

            return sUpdateTime;
        }

        public StatCardModel BuildSampleData(IEnumerable<AccountingPrivateFinanceUrlViewModel> source, string objectId)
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

            AccountingFinanceUrlCardModel card = new AccountingFinanceUrlCardModel(sumList, objectId);
            card.ReportName = "私立學校院財務公告網址";
            //card.UnitOfMeasurement = "人";
            //card.AddSampleData(sumList, objectId, "人數", "人");
            return card;
        }
    }
}