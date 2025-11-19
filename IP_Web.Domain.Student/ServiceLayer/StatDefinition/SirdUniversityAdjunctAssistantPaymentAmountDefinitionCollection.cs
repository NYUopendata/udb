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
    public class SirdUniversityAdjunctAssistantPaymentAmountDefinitionCollection : DefinitionCollection
    {
        public SirdUniversityAdjunctAssistantPaymentAmountDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "SirdUniversityAdjunctAssistantPaymentAmount.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "SirdUniversityAdjunctAssistantPaymentAmount.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "SirdUniversityAdjunctAssistantPaymentAmount.json")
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
               new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明"," "),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription ),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Sub,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Sub,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Sub,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Sub,"工作月數：","係以「投保月數」區分，若未滿1個月者，則以1個月列計。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Sub,"獎助生、勞僱型學生兼任助理之月支領金額人數：","")
                  .AddSubDefinition(7,DefinitionNodeType.Sub,"1.	獎助生：係指學生擔任【研究獎助生、附服務負擔助學生】等未具僱傭關係之各類獎助生。")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"2.	勞僱型學生兼任助理：係指學校(雇主)依法投保勞工保險、全民健康保險及提撥勞退者，且具僱傭關係之【研究助理、教學助理、工讀生】等各類勞僱型學生兼任助理。")
                 .AddSubDefinition(9,DefinitionNodeType.Sub,"3.	依學生擔任【獎助生；勞僱型學生兼任助理】等類型，以平均每月支給金額為【月領3,000元以下；月領3,001至6,000元以下；月領6,001至9,000元以下；月領9,001~基本工資一半以下；月領基本工資一半以上~未達基本工資以下；月領基本工資以上】呈現其人數。")
                  .AddSubDefinition(9,DefinitionNodeType.Sub,"4.	學生身兼數職時，其工作月數以【從事類型相同，其月數不可重複累計；從事類型不同，其月數分別列計】等方式計算，而「月數」之計算以「投保月數」計，若未滿1個月者，則以1個月計算。")
                 ,
              new OpenDataDefinition().BuildRootNode(10 , DefinitionNodeType.Root, "資料來源：", "資料由【教育部高教司大學校院校務資料庫】之「校22. 兼任助理平均每月支給金額人數」、【教育部技職司技專校院校務資料庫】之「表7-10兼任助理平均每月支給金額人數統計表」產出，並由【教育部高教司】、【教育部技職司】彙整提供，並以每年10月統計前一學年度資料。"),
              new OpenDataDefinition().BuildRootNode(11 , DefinitionNodeType.Root, "備註：", "")
                  .AddSubDefinition(12,DefinitionNodeType.Sub,"1.	各年度基本工資金額，可依勞動部https://www.mol.gov.tw/topic/3067/5990/13171/19154/公告資訊進行查詢。")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"2.	本表之各項金額數據以新臺幣「元」為統計單位。")

            }; 
            AddVersion("Current", currentDefinitionList);
        }
    }
}