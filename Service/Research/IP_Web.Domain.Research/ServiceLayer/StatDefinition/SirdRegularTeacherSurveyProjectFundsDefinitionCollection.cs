using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Research.ServiceLayer.StatDefinition
{
    public class SirdRegularTeacherSurveyProjectFundsDefinitionCollection : DefinitionCollection
    {
        public SirdRegularTeacherSurveyProjectFundsDefinitionCollection()
        {
            try
            {
                string jsonFilePath = GetJsonFilePath("SirdRegularTeacherSurveyProjectFunds");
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
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Static", "udata", "json", academicYear, "研究類", $"{fileName}.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "json", academicYear, "研究類", $"{fileName}.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, academicYear, "研究類", $"{fileName}.json")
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
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"年度[歷史資料]：","係指【年度】為篩選條件。"),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"專任教師數：","")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"1.	專任教師：係指學校依據「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「專科學校專業及技術教師遴聘辦法」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師數，包括任教中、帶職帶薪、留職停薪及借調到政府單位、學校聘任之境內、外之專任教師，但不包括借調至他校或民間以及僅授課於「附設進修學院及附設進修專校」之專任教師。")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"2.  專任教師數以每年10月15日為資料統計基準日。例：學校承接「學術研究」計畫經費為105年度者，其專任教師數以當年度10月15日之資料統計數據呈現。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root, "學術研究計畫經費-政府部門資助：","係指學校辦理學術研究計畫之經費來源為中央政府或地方政府資助，政府部門包含由國科會所訂定之「中華民國科技機構名錄」之總統府及行政院各部會所屬科技機構部分，例如：中央研究院、教育部、經濟部、農業部、國科會…等。計畫經費細分調查各部會資助金額，其中包括教育部、國科會、經濟部、勞動部、農業部及其他。"),
                new OpenDataDefinition().BuildRootNode(10,DefinitionNodeType.Root, "學術研究計畫經費-企業部門資助：","係指學校辦理學術研究計畫之經費來源為企業部門資助，企業部門包括國營與民營企業。"),
                new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root, "學術研究計畫經費-其他單位資助：","係指學校辦理學術研究計畫之經費來源為其他大專校院及其附設醫院和育成中心、法人機構、學會、專業學術團體及其他非營利機構、國外機構等資助，例如：財團法人工業技術研究院、各級醫療院所、農會、漁會、信用合作社等。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root, "學術研究計畫經費-學校自籌經費：","係指學校辦理學術研究計畫之經費來源為學校自籌經費，亦即學校自行提撥辦理經費，非向校外其他單位申請之經費。"),
                new OpenDataDefinition().BuildRootNode(13,DefinitionNodeType.Root, "專任教師每師平均-承接政府、企業及其他部門資助學術研究計畫經費：","係指學校獲【政府部門、企業部門及其他單位資助「學術研究計畫」總經費】除以【全校專任教師數】。"),
                new OpenDataDefinition().BuildRootNode(14,DefinitionNodeType.Root, "專任教師每師平均-承接學校自籌補助學術研究計畫經費：","係指學校【自籌「學術研究計畫」總經費】除以【全校專任教師數】。"),
                new OpenDataDefinition().BuildRootNode(16, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部統計處】、【教育部高教司大學校院校務資料庫】之「研4.學校學術研究計畫成效」、【教育部技職司技專校院校務資料庫】之「表1-8 教師承接政府部門計畫案、產學計畫案及技術服務案資料表」、「表6-2 非由教師承接之產學合作資料表」提供，並以每年3月統計前一年度資料為主，其中專任教師數以前一年度10月15日為資料統計基準日。" ),
                new OpenDataDefinition().BuildRootNode(17,DefinitionNodeType.Root,"備註","")
                .AddSubDefinition(18,DefinitionNodeType.Sub,"1.本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。")
                .AddSubDefinition(19,DefinitionNodeType.Sub,"2.本表之各項金額數據以新臺幣「元」為統計單位。"),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}