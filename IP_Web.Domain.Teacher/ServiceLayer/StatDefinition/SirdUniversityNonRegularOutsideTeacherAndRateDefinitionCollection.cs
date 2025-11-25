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
    public class SirdUniversityNonRegularOutsideTeacherAndRateDefinitionCollection : DefinitionCollection
    {
        public SirdUniversityNonRegularOutsideTeacherAndRateDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityNonRegularOutsideTeacherAndRate.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityNonRegularOutsideTeacherAndRate.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "教職類",  "SirdUniversityNonRegularOutsideTeacherAndRate.json")
            };

            foreach (var path in possiblePaths)
            {
                string fullPath = Path.GetFullPath(path);
                if (File.Exists(fullPath)) return fullPath;
            }
            return possiblePaths[0];
        }

        private void LoadDefaultDefinitions()
        { var currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"專任教師數(不含其他教師)(A)：","係指學校依「教師法」、「教育人員任用條例」、「大學聘任專業技術人員擔任教學辦法」、「國立大學校務基金進用教學人員研究人員及工作人員實施原則」、「專科學校專業及技術教師遴聘辦法」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師人數，包括任教中、帶職帶薪、留職停薪及借調到政府單位之專任教師，但不包括借調至他校或民間之專任教師及其他教師(軍訓教官、護理教師、運動教練)等。"),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"編制外專任教師各職級人數(不含其他教師)：","")
                  .AddSubDefinition(7,DefinitionNodeType.Sub,"1.	係指學校依相關規定「聘任」之編制外專任教師人數，包括專案教學人員、專業技術人員及專業技術教師等類別教師，但不包括其他教師(軍訓教官、護理教師、運動教練)，並按學校「聘任」之【教授、副教授、助理教授、講師(聘書職級)】職級呈現。")
                  .AddSubDefinition(7,DefinitionNodeType.Sub,"2.	各職級(教授、副教授、助理教授、講師)及各類編制外專任教師(專案教學人員、專業技術人員及專業技術教師)占【專任教師數(不含其他教師)】之比率，如：")
                  .AddSubDefinition(7,DefinitionNodeType.Sub,"(1)	各職級專案教學人員小計(B)占【專任教師數(不含其他教師) (A)】之比率。")
                  .AddSubDefinition(7,DefinitionNodeType.Sub,"(2)	各職級專業技術人員小計(C)占【專任教師數(不含其他教師) (A)】之比率。")
                  .AddSubDefinition(7,DefinitionNodeType.Sub,"(3)	各職級專業技術教師小計(D)占【專任教師數(不含其他教師) (A)】之比率。")
                  .AddSubDefinition(7,DefinitionNodeType.Sub,"3.	總數(E)係指各職級之專案教學人員小計(B)、專業技術人員小計(C)、專業技術教師小計(D)之合計數。")
                ,
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root, "編制外專任教師比率(%)(F)：","係指學校【編制外專任教師各職級人數(不含其他教師)總數(E)】占【專任教師數(不含其他教師)(A)】之比率。"),
                new OpenDataDefinition().BuildRootNode(8, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「教1. 專兼任教師明細表」、【教育部技職司技專校院校務資料庫】之「表1-1教師基本資料表」產出，並由【教育部高教司】、【教育部技職司】彙整提供，以每年10月15日為統計基準日。" ),
            };
            AddVersion("Current", currentDefinitionList);
        
        }
    }
}