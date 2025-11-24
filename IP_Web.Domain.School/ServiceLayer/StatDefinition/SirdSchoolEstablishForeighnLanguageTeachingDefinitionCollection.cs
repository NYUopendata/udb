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
    public class SirdSchoolEstablishForeighnLanguageTeachingDefinitionCollection : DefinitionCollection
    {
        public SirdSchoolEstablishForeighnLanguageTeachingDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "校務類", "SirdSchoolEstablishForeighnLanguageTeaching.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "校務類", "SirdSchoolEstablishForeighnLanguageTeaching.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "校務類", "SirdSchoolEstablishForeighnLanguageTeaching.json")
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
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                 new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "單位名稱：","係指學校各院、系、所、學位學程內「所有課程」，「皆以英（外）語」授課之院、系、所、學位學程之中文名稱。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "學制班別：","係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root, "授課語言：","係指外語授課所使用之語言，例如英語、日語、西班牙語…等。"),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root, "修習全外語院、系所、學位學程之學生人數：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"1. 係指修習全外語院、系所、學位學程之【本國學生、境外學生】男、女人數。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"2. 本表境外學生包括【外國學生、僑生、港澳生、大陸地區】男、女人數。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"3. 本表108學年度起首次公布前一學年度(如107學年度)大專校院「本國或境外學生」修讀校內以「外語」授課之院、系所、學位學程之人數，其中「全外語授課」係指該院、系、所、學位學程內「所有課程(含共同課程)」，皆以英(外)語授課者，不包括以「中文或中外語交雜上課」之學院、系所、學位學程。"),
                new OpenDataDefinition().BuildRootNode(12, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「校11.開設全外語授課之院、系所、學位學程」、【教育部技職司技專校院校務資料庫】之「表15-1 全英（外）語授課（含學位學程、專班、系所）資料表」提供，並以每年10月統計前一學年度資料為主。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}