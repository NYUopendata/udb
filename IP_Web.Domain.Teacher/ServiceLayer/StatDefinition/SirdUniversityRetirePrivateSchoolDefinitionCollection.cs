using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Configuration;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.StatDefinition
{
    public class SirdUniversityRetirePrivateSchoolDefinitionCollection : DefinitionCollection
    {
        public SirdUniversityRetirePrivateSchoolDefinitionCollection()
        {
            try
            {
                string jsonFilePath = GetJsonFilePath();
                if (File.Exists(jsonFilePath))
                {
                    LoadFromJson(jsonFilePath, "Current");
                }
                else
                {
                    LoadDefaultDefinitions();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Loading JSON definition failed: {ex.Message}, using default definitions.");
                LoadDefaultDefinitions();
            }
        }

        private string GetJsonFilePath()
        {
            string academicYear = ConfigurationManager.AppSettings["AcademicYear"] ?? "113";
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string[] possiblePaths = new[]
            {
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityRetirePrivateSchool.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityRetirePrivateSchool.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityRetirePrivateSchool.json")
            };

            foreach (var path in possiblePaths)
            {
                string fullPath = Path.GetFullPath(path);
                if (File.Exists(fullPath)) return fullPath;
            }
            return possiblePaths[0];
        }

        private void LoadDefaultDefinitions()
        {
            var currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeByPrivateDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),

                new OpenDataDefinition().BuildRootNode(5, DefinitionNodeType.Root,"再任私立學校人數-再任專任教師人數 ：","係指自各級教育階段之公立學校、政府機關及其附屬機構與公立醫療院所等機關退休且領有退休金(俸)後，再至私立學校任專任編制內符合「教師法」、「教育人員任用條例」、「 專科以上學校教師資格審定辦法」、「專科學校專業及技術教師遴聘辦法」或「大學聘任專業技術人員擔任教學辦法」之相關規定者之人數。" ),
                new OpenDataDefinition().BuildRootNode(6, DefinitionNodeType.Root,"再任私立學校人數-再任專任職員人數 ：","係指自各級教育階段之公立學校、政府機關及其附屬機構與公立醫療院所等機關退休且領有退休金(俸)後，再至私立學校任專任編制內職員之人數。" ),
                new OpenDataDefinition().BuildRootNode(7, DefinitionNodeType.Root,"再任私立學校人數-再任專任研究人員人數 ：","係指自各級教育階段之公立學校、政府機關及其附屬機構與公立醫療院所等機關退休且領有退休金(俸)後，再至私立學校任專任編制內依「大學研究人員聘任辦法」聘任之研究人員人數。" ),
                new OpenDataDefinition().BuildRootNode(8 , DefinitionNodeType.Root, "備註：", "本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。"),
                new OpenDataDefinition().BuildRootNode(9, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「教1. 專兼任教師」、「職1.職技人員」、「職5.專任研究人員及博士後研究人員」、【教育部技職司技專校院校務資料庫】之「表1-1教師基本資料表」、「表1-14 職技資料表」、「表1-15公私立大專校院專任研究人員」產出，並由【教育部人事處】彙整提供，以每年10月15日為統計基準日。" ),
            };
            AddVersion("Current", currentDefinitionList);
        
        }
    }
}