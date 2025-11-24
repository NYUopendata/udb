using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.School.ServiceLayer.StatDefinition
{
    public class SirdTuitionTollCollegeDefinitionCollection : DefinitionCollection
    {
        public SirdTuitionTollCollegeDefinitionCollection()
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
                Console.WriteLine($"載入 JSON 定義失敗: {ex.Message}，使用預設定義。");
                LoadDefaultDefinitions();
            }
        }

        private string GetJsonFilePath()
        {
            string academicYear = ConfigurationManager.AppSettings["AcademicYear"] ?? "113";
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string[] possiblePaths = new[]
            {
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "校務類", "SirdTuitionTollCollege.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "校務類", "SirdTuitionTollCollege.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "校務類", "SirdTuitionTollCollege.json")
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
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"日間學制學士班：","")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"1. 日間【學士班】，包括大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"2. 本表資料僅呈現學校【醫學系、牙醫學系、醫學院、工學院、理農學院、商學院、文法學院以及其他】等分類之學雜費收費基準。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"日間學制副學士：","")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"1. 日間【副學士】，包括日間二專、五專等學制班別。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"2. 本表資料僅呈現學校【工業類、商管類、醫護類、其他】等分類之學雜費收費基準。"),
                new OpenDataDefinition().BuildRootNode(12, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司】、【教育部技職司】提供，以每年10月15日為統計基準日。" ),

                new OpenDataDefinition().BuildRootNode( new OpenDataDefinition{Seq=13, NodeType= DefinitionNodeType.Root,
                    Title ="備註：", Content ="1.	本表之各項金額數據以新臺幣「元」為統計單位。<br>" +
                    "2.  配合教育部政策及111學年度日間副學士(五專)學雜費收費標準分類，由4類【工業類、商管類、醫護類、其他】" +
                    "調整為8類【護理類、衛生類、家事類、商業類、工業類、農業與食品類、餐旅類、藝術與設計類】，" +
                    "故本表自111學年度起另以「/link/」公布。", AttachedName ="校1-2(111學年度起)", AttachedLink="https://udb.moe.edu.tw/udata/DetailReportList/%E6%A0%A1%E5%8B%99%E9%A1%9E/SirdTuitionTollCollege_New/Index"}),


            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}