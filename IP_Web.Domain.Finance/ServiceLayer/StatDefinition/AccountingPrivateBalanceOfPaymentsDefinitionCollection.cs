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
    public class AccountingPrivateBalanceOfPaymentsDefinitionCollection : DefinitionCollection
    {
        public AccountingPrivateBalanceOfPaymentsDefinitionCollection()
        {
            try
            {
                string jsonFilePath = GetJsonFilePath("AccountingPrivateBalanceOfPayments");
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
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"各項收入：","凡該學年度交易或其他事項所產生之資產增加或負債減少等各種收益或利得。包括學雜費收入、推廣教育收入、產學合作收入、其他教學活動收入、補助及受贈收入、附屬機構收益、財務收入、銷貨收入、其他收入。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "各項支出：","凡該學年度交易或其他事項所產生之資產減少或負債增加等各種費用或短絀。包括董事會支出、行政管理支出、教學研究及訓輔支出、獎助學金支出、推廣教育支出、產學合作支出、其他教學活動支出、附屬機構損失、財務費用、銷貨成本、其他支出。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "本期餘絀：","凡學校該學年度賸餘或短絀者屬之。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root, "累積餘絀：","凡學校截至本期止累積之賸餘或累積之短絀，與會計政策變動及前期錯誤更正累積影響數等屬之。(108首次新增)"),

                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "備註：","112學年度資料不含112學年度起已停辦學校：高美醫護管理專科學校、亞太學校財團法人亞太創意技術學院、南榮科技大學、臺灣觀光學院、稻江科技暨管理學院、蘭陽技術學院、春技術學院、中州科技大學、台灣首府大學等9校。"),
                new OpenDataDefinition().BuildRootNode(11, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，並以學校決算數為主。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}