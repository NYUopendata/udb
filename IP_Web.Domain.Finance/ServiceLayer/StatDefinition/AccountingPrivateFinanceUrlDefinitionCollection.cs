using IP_Web.DataAccess.Heip;
using IP_Web.DataAccess.Repository.DbContextFactory;
using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using IP_Web.Domain.Finance.OpenData.Interface;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.StatDefinition
{
    public class AccountingPrivateFinanceUrlDefinitionCollection : DefinitionCollection
    {
        private readonly IAccountingFinanceUrl _accountingFinanceUrl;

        public AccountingPrivateFinanceUrlDefinitionCollection(IAccountingFinanceUrl accountingFinanceUrl)
        {
            _accountingFinanceUrl = accountingFinanceUrl;

            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"年度別",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"財務報表公告網址：","係指學校財務報表公告網址。"),
                new OpenDataDefinition().BuildRootNode(11, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，並以學校決算數為主。" ),
                new OpenDataDefinition().BuildRootNode(11, DefinitionNodeType.Root,"備註 ：",$"資料更新時間{GetFinUrlUpdateTime()}。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }

        private string GetFinUrlUpdateTime()
        {
            TaiwanCalendar cal = new TaiwanCalendar();
            string sUpdateTime = _accountingFinanceUrl.GetAll().Where(x => x.BUILD_TYPE_ID.Contains("Private")).Max(x => x.TRX_DATE);

            DateTime datetime = DateTime.Parse(sUpdateTime);
            sUpdateTime = $"{cal.GetYear(datetime)}年{ datetime.Month}月{datetime.Day}日";

            return sUpdateTime;
        }
    }
}