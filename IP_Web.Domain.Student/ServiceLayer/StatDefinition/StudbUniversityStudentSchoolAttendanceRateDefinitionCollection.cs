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
    public class StudbUniversityStudentSchoolAttendanceRateDefinitionCollection : DefinitionCollection
    {
        public StudbUniversityStudentSchoolAttendanceRateDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "StudbUniversityStudentSchoolAttendanceRate.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "StudbUniversityStudentSchoolAttendanceRate.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "StudbUniversityStudentSchoolAttendanceRate.json")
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
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Sub,"學年度：","係指【學年度】為篩選條件。例如：107學年度公布106學年度學校錄取具備正式學籍之1年級學生資料，以此類推。"),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校名稱：","係指【學校校名】，本表以最新學年學校名稱為主呈現。"),
                new OpenDataDefinition().BuildRootNode(7, DefinitionNodeType.Root, "學制班別：", "本表僅統計學校日間學制在學學生就學穩定率，包括【二專(日間)、五專、學士班(日間)】：其中學士班(日間)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"前一學年度錄取1年級在學學生人數(A)：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"1.	係指學校前一學年度(10月15日)錄取具備正式學籍日間學士班以下「1年級」本國籍學生人數，不包括境外學生(外國學生、僑生、港澳生及大陸地區來臺學生等)、選讀生、學分班、無正式學籍學生及保留入學資格之學生、境外專班、外國專班、香港二技專班。例如：107學年度公布106學年度錄取具備正式學籍日間學士班以下「1年級」本國籍學生人數，以此類推。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"2.	本表不包括學校附設進修專校、附設進修學院、國立臺北商業大學附設空中進修學院及國立臺中科技大學附設空中進修學院之在學學生數人數。"),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root,"當學年度2年級在學學生數(B)：","")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"1.	係指學校當學年度(10月15日)具備正式學籍日間學士班以下「2年級」本國籍學生人數，且於「前一學年度」錄取具備正式學籍日間學士班以下「1年級」本國籍學生者(亦即當學年度2年級在學學生且為前一學年度錄取為1年級學生之人數)，不包括境外學生(外國學生、僑生、港澳生及大陸地區來臺學生等)、選讀生、學分班、無正式學籍學生及保留入學資格之學生、境外專班、外國專班、香港二技專班。例如：107學年度公布107學年度具備正式學籍日間學士班以下「2年級」本國籍學生人數，以此類推。")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"2.	本表不包括學校附設進修專校、附設進修學院、國立臺北商業大學附設空中進修學院及國立臺中科技大學附設空中進修學院之在學學生數人數。"),
                new OpenDataDefinition().BuildRootNode(14,DefinitionNodeType.Root,"前一學年度學生就學穩定率(C)(C=B/A)*100％：","")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"1.	係指學校(當學年度2年級在學學生且為前一學年度錄取為1年級學生之人數/前一學年度錄取1年級在學學生人數)*100％。")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"2.	計算後之數值若超過100%者，將以100％呈現。"),
                new OpenDataDefinition().BuildRootNode(17,DefinitionNodeType.Root,"備註：","大專校院學校升格改制等異動資訊，請逕至教育部統計處網站(https://depart.moe.edu.tw/ED4500/Default.aspx)→學校基本資料→各級學校名錄→歷年各級學校名錄及異動一覽表參考。"),
                new OpenDataDefinition().BuildRootNode(18, DefinitionNodeType.Root, "資料來源：", "資料由【大專校院學生基本資料庫】之「在學學生明細表」進行資訊勾稽與計算，並以每年10月15日為統計基準日。")
            };

            List<IStatDefinition> current108DefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Sub,"學年度：","係指【學年度】為篩選條件。例如：108學年度公布107學年度學校錄取具備正式學籍之1年級學生資料，以此類推。"),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校名稱：","係指【學校校名】，本表以最新學年學校名稱為主呈現。"),
                new OpenDataDefinition().BuildRootNode(7, DefinitionNodeType.Root, "學制班別：", "係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技) 及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"前一學年度錄取1年級在學學生人數(A)：","")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"1.	係指學校前一學年度(10月15日)錄取具備正式學籍日間、進修學士班以下「1年級」本國籍學生人數，不包括境外學生(外國學生、僑生、港澳生及大陸地區來臺學生等)、選讀生、學分班、無正式學籍學生及保留入學資格之學生、境外專班、外國專班、香港二技專班。例如：108學年度公布107學年度錄取具備正式學籍日間、進修學士班以下「1年級」本國籍學生人數，以此類推。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"2.	本表不包括學校附設進修專校、附設進修學院、國立臺北商業大學附設空中進修學院及國立臺中科技大學附設空中進修學院之在學學生數人數。"),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root,"當學年度2年級在學學生數(B)：","")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"1.	係指學校當學年度(10月15日)具備正式學籍日間、進修學士班以下「2年級」本國籍學生人數，且於「前一學年度」錄取具備正式學籍日間、進修學士班以下「1年級」本國籍學生者(亦即當學年度2年級在學學生且為前一學年度錄取為1年級學生之人數)，不包括境外學生(外國學生、僑生、港澳生及大陸地區來臺學生等)、選讀生、學分班、無正式學籍學生及保留入學資格之學生、境外專班、外國專班、香港二技專班。例如：108學年度公布108學年度具備正式學籍日間、進修學士班以下「2年級」本國籍學生人數，以此類推。")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"2.	本表不包括學校附設進修專校、附設進修學院、國立臺北商業大學附設空中進修學院及國立臺中科技大學附設空中進修學院之在學學生數人數。"),
                new OpenDataDefinition().BuildRootNode(14,DefinitionNodeType.Root,"前一學年度學生就學穩定率(C)(C=B/A)*100％：","")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"1.	係指學校(當學年度2年級在學學生且為前一學年度錄取為1年級學生之人數/前一學年度錄取1年級在學學生人數)*100％。")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"2.	計算後之數值若超過100%者，將以100％呈現。"),
                new OpenDataDefinition().BuildRootNode(17,DefinitionNodeType.Root,"備註：","")
                 .AddSubDefinition(18,DefinitionNodeType.Sub,"1.	本表107學年度僅統計學校日間學制學士班以下在學學生就學穩定率；自108學年度起增加蒐集進修學制學士班以下就學穩定率。")
                .AddSubDefinition(19,DefinitionNodeType.Sub,"2.	大專校院學校升格改制等異動資訊，請逕至教育部統計處網站(https://depart.moe.edu.tw/ED4500/Default.aspx)→學校基本資料→各級學校名錄→歷年各級學校名錄及異動一覽表參考。"),
                new OpenDataDefinition().BuildRootNode(20, DefinitionNodeType.Root, "資料來源：", "資料由【大專校院學生基本資料庫】之「在學學生明細表」進行資訊勾稽與計算，並以每年10月15日為統計基準日。")
            };

            AddVersion("Current", current108DefinitionList);
            AddVersion("Outdated", currentDefinitionList);
        
        }
    }
}