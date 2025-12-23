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
    public class AccountingPrivateTuitionsFeesIncomeDefinitionCollection : DefinitionCollection
    {
        public AccountingPrivateTuitionsFeesIncomeDefinitionCollection()
        {
            try
            {
                string jsonFilePath = GetJsonFilePath("AccountingPrivateTuitionsFeesIncome");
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
            List<IStatDefinition> ver109DefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：","係指【私立】大專校院等分類。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"學雜費收入：","係指學校【學雜費收入】，為私立學校決算「收支餘絀表」之「學雜費收入」。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"總收入：","係指學校【總收入】，為私立學校決算「收支餘絀表」之「各項收入(經常門) [不含財產交易賸餘]」+「現金收支概況表」之「出售資產現金收入(資本門)」。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "學雜費收入占總收入之比率(%)：","係指學校收入來源中，仰賴學雜費收入之比率，其比率愈高，顯示學校越容易受學生招生情形，影響學校整體收入。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root, "備註：","")

                 .AddSubDefinition(10,DefinitionNodeType.Sub,"1. 本表細數之和與總數或略有出入，係四捨五入關係。")
                 .AddSubDefinition(11,DefinitionNodeType.Sub,"2. 本表之各項金額數據以新臺幣「千元」為統計單位。")
                 .AddSubDefinition(12,DefinitionNodeType.Sub,"3. 112學年度資料不含112學年度起已停辦學校：和春技術學院、中州科技大學、台灣首府大學等3校。"),
                new OpenDataDefinition().BuildRootNode(13, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部會計處】提供，並以學校決算數為主。" ),
            };

            AddVersion("Current", ver109DefinitionList);
        }
    }
}