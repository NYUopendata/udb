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
    public class SirdDirectorAndSupervisorListDefinitionCollection : DefinitionCollection
    {
        public SirdDirectorAndSupervisorListDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "校務類", "SirdDirectorAndSupervisorList.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "校務類", "SirdDirectorAndSupervisorList.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "校務類", "SirdDirectorAndSupervisorList.json")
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
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：","係指【私立】大專校院等分類。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校財團法人名稱：","係指學校所屬之【財團法人名稱】，即為各法人捐助章程所訂名稱。財團法人名稱：係指依私立學校法第2條、第8條規定設立各級各類私立學校之法人。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "類別：","係指學校【董事長、董事、監察人、公益監察人】等類別。董事長、董事、監察人、公益監察人名稱：係指依私立學校法第15條、第19條、學校財團法人公益監察人指派辦法。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "性別：","係指學校董事長、董事、監察人、公益監察人之【男、女】別。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root, "姓名：","係指學校之【董事長、董事、監察人、公益監察人】之【姓名】。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root, "屆數：","係指學校之【董事】之屆數。董事之屆數：係指依私立學校法第17條規定，每屆任期為四年所計算之屆數。"),
                new OpenDataDefinition().BuildRootNode(10,DefinitionNodeType.Root, "任期起迄年月日：","係指上述身分之【任期起迄年月日】。董事、監察人任期係指：依私立學校法第21條第1項、第23條第2項由法人主管機關核定之任期起迄年月日。公益監察人依學校財團法人公益監察人指派辦法第5條，由法人主管機關指派公益監察人之任期。"),
                new OpenDataDefinition().BuildRootNode(10,DefinitionNodeType.Root, "備註：","110年中國文化大學110學年度董事會相關資料，由教育部111年1月17日臺教高(三)字第1110002391號函暨111年2月17日臺教高(三)字第1110013770號函核定彙整。"),
                new OpenDataDefinition().BuildRootNode(11, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「校25.私立學校董事、監察人名單及其任期資訊」以及【教育部技職司技專校院校務資料庫】之「表10-2 學校董事會暨財團法人現況明細表」提供，以每年10月15日為統計基準日。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}