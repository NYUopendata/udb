using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Configuration;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    public class SirdUniversityParticipationDefinitionCollection : DefinitionCollection
    {
        public SirdUniversityParticipationDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "SirdUniversityParticipation.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "SirdUniversityParticipation.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "SirdUniversityParticipation.json")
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
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Sub,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(7, DefinitionNodeType.Root, "學制班別：", "係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"參與競賽獲獎人次：","係指【在學學生】以學校名義參加主辦方【臺灣地區(含臺澎金馬)；大陸、港、澳地區；其他地區】等競賽之獲獎人次，每場競賽至少3間學校(含)以上參與，並以獲獎日期落於統計時間內為計算基準。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"學生論文出版及展演活動：","係指【在學學生】論文以專書出版或出版在具匿名審查制度之期刊、研討會發表(壁報)論文篇數及人次或校外展演活動數及人次，並以出版日期或實際展演日期落於統計時間內為計算基準。本表項目不包含學位論文、畢業展覽、系所自辦之研究生論文研討會。"),
                new OpenDataDefinition().BuildRootNode(10,DefinitionNodeType.Root,"在學學生出席國際會議人次：","係指【在學學生】出席國際會議之學生人次，主辦方為【臺灣地區(含臺澎金馬)；大陸、港、澳地區；其他地區】等，並以實際出席會議日期落於統計時間內為計算基準。"),
                new OpenDataDefinition()
                   .BuildRootNode(11, DefinitionNodeType.Root, "資料來源：", "資料由【教育部高教司大學校院校務資料庫】之「學19.學生參與競賽、論文出版等成效」、【教育部技職司技專校院校務資料庫】之「表4-8-4 學生參與競賽、論文出版等成效統計表」提供，每年10月統計前一學年度資料。")
            };
            AddVersion("Current", currentDefinitionList);
        
        }
    }
}