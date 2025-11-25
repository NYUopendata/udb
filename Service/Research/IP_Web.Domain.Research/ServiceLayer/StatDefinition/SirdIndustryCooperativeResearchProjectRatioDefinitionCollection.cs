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
    public class SirdIndustryCooperativeResearchProjectRatioDefinitionCollection : DefinitionCollection
    {
        public SirdIndustryCooperativeResearchProjectRatioDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "研究類", "SirdIndustryCooperativeResearchProjectRatio.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "研究類", "SirdIndustryCooperativeResearchProjectRatio.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "研究類", "SirdIndustryCooperativeResearchProjectRatio.json")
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
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"年度[歷史資料]：",OpenDataShardDefinition.YearDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"專任教師數：","")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"1.	專任教師：係指學校依據「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「專科學校專業及技術教師遴聘辦法」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師數，包括任教中、帶職帶薪、留職停薪及借調到政府單位、學校聘任之境內、外之專任教師，但不包括借調至他校或民間以及僅授課於「附設進修學院及附設進修專校」之專任教師。")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"2.	專任教師數以每年10月15日為資料統計基準日。例：學校承接計畫經費為105年度者，其專任教師數以當年度10月15日之資料統計數據呈現。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"全校總經費：","係指統計每年1月1日至每年12月31日學校各式收入之總和，以「財務報表－收入明細表」之總計為準(例如：學雜費收入、推廣教育收入、產學合作收入、其他教學活動收入、補助及捐贈收入、作業收益、財務收入、其他收入)。"),
                new OpenDataDefinition().BuildRootNode(10,DefinitionNodeType.Root,"學校承接計畫經費-政府部門資助：","")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"1.	學校承接計畫：包括產學合作計畫、產學合作基礎/環境建構之補助計畫、學術研究計畫、委訓計畫及其他計畫等項。")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"2.	政府部門資助計畫經費：係指學校承接計畫之經費來源為中央政府或地方政府，政府部門包含由國科會所訂定之「中華民國科技機構名錄」之總統府及行政院各部會所屬科技機構部分，例如：中央研究院、教育部、經濟部、農業部、國科會…等。")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"3. 經費：係指為每年3月統計學校前一年度承接政府部門資助之計畫經費。"),
                new OpenDataDefinition().BuildRootNode(14,DefinitionNodeType.Root,"學校承接計畫經費-企業部門資助：","")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"1. 係指學校承接計畫之經費來源為企業部門，而企業部門包括國營與民營企業。")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"2.  經費：係指為每年3月統計學校前一年度承接企業部門資助之計畫經費。"),
                new OpenDataDefinition().BuildRootNode(17,DefinitionNodeType.Root,"學校承接計畫經費-其他單位資助：","")
                .AddSubDefinition(18,DefinitionNodeType.Sub,"1.係指學校承接計畫之經費來源為其他大專校院及其附設醫院和育成中心、法人機構、學會、專業學術團體及其他非營利機構、國外機構等承接計畫，例如：財團法人工業技術研究院、各級醫療院所、農會、漁會、信用合作社等。")
                .AddSubDefinition(19,DefinitionNodeType.Sub,"2.經費：係指為每年3月統計學校前一年度承接其他部門資助之計畫經費。"),
                new OpenDataDefinition().BuildRootNode(20,DefinitionNodeType.Root, "承接計畫總經費佔全校總經費比率(%)：","係指學校承接【政府部門、企業部門及其他單位資助「各類計畫」總經費】占【全校總經費】之比率。"),
                new OpenDataDefinition().BuildRootNode(21,DefinitionNodeType.Root, "專任教師每師平均承接計畫總經費：","係指學校承接【政府部門、企業部門及其他單位資助「各類計畫」總經費】除以【全校專任教師數】。"),

                new OpenDataDefinition().BuildRootNode(22, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部統計處】、【教育部高教司大學校院校務資料庫】之「研9.學校、研究學院承接產學計畫經費」、【教育部技職司技專校院校務資料庫】之「表14-1 學校承接產學計畫經費與全校總經費資料表」提供，並以每年3月統計前一年度資料為主，其中專任教師數以前一年度10月15日為資料統計基準日。" ),
                new OpenDataDefinition().BuildRootNode(23,DefinitionNodeType.Root,"備註","")
                .AddSubDefinition(24,DefinitionNodeType.Sub,"1.本表自113學年度學校納入「國家重點領域產學合作及人才培育創新條例」核定之研究學院進行統計計算。")
                .AddSubDefinition(25,DefinitionNodeType.Sub,"2.本表之各項金額數據以新臺幣「元」為統計單位。"),
            };
            AddVersion("Current", currentDefinitionList);

        }
    }
}