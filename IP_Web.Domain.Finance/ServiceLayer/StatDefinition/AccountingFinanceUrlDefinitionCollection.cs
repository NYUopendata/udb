using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Finance.ServiceLayer.StatDefinition
{
    public class AccountingFinanceUrlDefinitionCollection : DefinitionCollection
    {
        public AccountingFinanceUrlDefinitionCollection()
        {
            try
            {
                string jsonFilePath = GetJsonFilePath("AccountingFinanceUrl");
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
            string academicYear = ConfigurationManager.AppSettings["AcademicYear"] ?? "113";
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
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"設立別：","係指【國立】大專校院等分類。"),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"財務報表公告網址：","係指學校財務報表公告網址。"),

                new OpenDataDefinition().BuildRootNode(5, DefinitionNodeType.Root,"備註 ：","本表不包括臺北市立大學資訊。" ),
                new OpenDataDefinition().BuildRootNode(6, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，並以學校決算數為主。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}