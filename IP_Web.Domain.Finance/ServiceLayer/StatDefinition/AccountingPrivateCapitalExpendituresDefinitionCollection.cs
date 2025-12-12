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
    public class AccountingPrivateCapitalExpendituresDefinitionCollection : DefinitionCollection
    {
        public AccountingPrivateCapitalExpendituresDefinitionCollection()
        {
            try
            {
                string jsonFilePath = GetJsonFilePath("AccountingPrivateCapitalExpenditures");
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
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：","係指【私立】大專校院等分類。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"各項資本支出情形：","係指機械儀器及設備、圖書及博物、無形資產、土地及土地改良物、房屋及建築、其他動產及不動產合計。自107學年度起配合「學校財團法人及所設私立學校會計制度之一致規定」修正，無形資產項下包含發展中之無形資產項目、其他動產及不動產項下包含生物資產、投資性不動產項目。"),

                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "備註：","112學年度資料不含112學年度起已停辦學校：高美醫護管理專科學校、亞太學校財團法人亞太創意技術學院、南榮科技大學、臺灣觀光學院、稻江科技暨管理學院、蘭陽技術學院、春技術學院、中州科技大學、台灣首府大學等9校。"),
                new OpenDataDefinition().BuildRootNode(9, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，以學校每年報送之決算資料為基礎公告。" ),

            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}