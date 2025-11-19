using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    public class SirdStudySituationInterscholasticDefinitionCollection : DefinitionCollection
    {
        public SirdStudySituationInterscholasticDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "SirdStudySituationInterscholastic.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "SirdStudySituationInterscholastic.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "SirdStudySituationInterscholastic.json")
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
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"學期：",OpenDataShardDefinition.SemesterDescription) ,
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription) ,
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"系所名稱：","係指【學校系、所、學位學程】之名稱。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"學制班別：","係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"修讀校際選課人次：","係指在學學生參與校際選課(跨校選修)之實際修課學生【男、女】人次，並以課程為計算人次，惟選修之課程需為具學分之正式課程。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「學9.校際選課、輔系、雙主修及學分學程學生」、【教育部技職司技專校院校務資料庫】之「表4-6 在學學生修讀輔系、雙主修、學分學程及校際選課人次資料表」提供，每年3月及10月統計前一學期資料。"),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}