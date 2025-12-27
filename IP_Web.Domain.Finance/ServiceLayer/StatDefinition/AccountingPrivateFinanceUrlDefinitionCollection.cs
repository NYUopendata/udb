using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using IP_Web.Domain.Finance.OpenData.Interface;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Linq;

namespace IP_Web.Domain.Finance.ServiceLayer.StatDefinition
{
    public class AccountingPrivateFinanceUrlDefinitionCollection : DefinitionCollection
    {
        private readonly IAccountingFinanceUrl _accountingFinanceUrl;

        // 無參數建構函式（用於反射建立實例）
        public AccountingPrivateFinanceUrlDefinitionCollection()
        {
            _accountingFinanceUrl = null;
            LoadDefinitions();
        }

        public AccountingPrivateFinanceUrlDefinitionCollection(IAccountingFinanceUrl accountingFinanceUrl)
        {
            _accountingFinanceUrl = accountingFinanceUrl;
            LoadDefinitions();
        }

        private void LoadDefinitions()
        {
            try
            {
                string jsonFilePath = GetJsonFilePath("AccountingPrivateFinanceUrl");
                if (File.Exists(jsonFilePath))
                {
                    LoadFromJson(jsonFilePath);
                    return;
                }
            }
            catch (Exception)
            {
                // Fallback to default definitions if JSON loading fails
            }

            LoadDefaultDefinitions();
        }

        private string GetJsonFilePath(string fileName)
        {
            string academicYear = ConfigurationManager.AppSettings["CurrentAcademicYear"] ?? "113";
            string[] possiblePaths = new string[]
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Static", "udata", "json", academicYear, "財務類", $"{fileName}.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "json", academicYear, "財務類", $"{fileName}.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, academicYear, "財務類", $"{fileName}.json")
            };

            foreach (string path in possiblePaths)
            {
                if (File.Exists(path))
                {
                    return path;
                }
            }

            return possiblePaths[0];
        }

        private void LoadDefaultDefinitions()
        {
            var currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：","係指【私立】大專校院等分類。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"財務報表公告網址：","係指學校財務報表公告網址。"),

                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "備註：","")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"1.中州學校財團法人中州科技大學及和春技術學院分別於112年7月31日及112年5月10日停辦，該兩校網站已關閉。")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"2.台灣首府大學於112年7月31日停辦；大同技術學院、明道大學、環球科技大學及東方設計大學4校於113年7月31日停辦，其中環球科技大學及東方設計大學兩校網站已關閉。"),
                new OpenDataDefinition().BuildRootNode(9, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供。" ),
                //new OpenDataDefinition().BuildRootNode(11, DefinitionNodeType.Root,"備註 ：",$"資料更新時間{GetFinUrlUpdateTime()}。" ),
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