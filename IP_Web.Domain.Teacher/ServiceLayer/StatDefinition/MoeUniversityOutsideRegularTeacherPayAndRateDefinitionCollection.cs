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
    public class MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection : DefinitionCollection
    {
        public MoeUniversityOutsideRegularTeacherPayAndRateDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "教職類",  "MoeUniversityOutsideRegularTeacherPayAndRate.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "教職類",  "MoeUniversityOutsideRegularTeacherPayAndRate.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "教職類",  "MoeUniversityOutsideRegularTeacherPayAndRate.json")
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
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "教師類別：","係指學校聘任編制外專任教師之【專案教學人員、專業技術人員、專業技術教師】等教師類別。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"編制外專任教師支給數額情形：","")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"1.編制外專任教師支給數額之平均支給數額：係指學校聘任「編制外」【專案教學人員、專業技術人員、專業技術教師】之各聘任職級之【教授、副教授、助理教授、講師(聘書職級)】，並以本薪及學術研究加給(實際支給總額除以支給人數)之合計月支數額。")

                .AddSubDefinition(10,DefinitionNodeType.Sub,"2.與公立學校支給數額相較之比率：係指學校編制外各職級教師【平均支給數額】占【公立學校支給數額】之比率，計算後之數值超過100％者，將以100呈現，其中「公立學校」支給數額，簡述如下：")
                .AddSelectedSubDefinition("編制外專任教師支給數額情形：-10",11,DefinitionNodeType.Sub,"(1)	係依公立大專校院編制內各職級教師【教授、副教授、助理教授、講師(聘書職級)】本薪最低一級及學術研究加給之合計月支數額為基準。")
                .AddSelectedSubDefinition("編制外專任教師支給數額情形：-10",12,DefinitionNodeType.Sub,"(2)	依教育部113年1月10日臺教人(四)字第1130001912C號函轉行政院核定之各職級教師本薪及學術研究加給支給標準：教授115,270元；副教授92,610元；助理教授81,250元；講師62,930元。"),
                new OpenDataDefinition().BuildRootNode(14, DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司】、【教育部技職司】提供，並以每年10月15日為統計基準日。" ),
                new OpenDataDefinition().BuildRootNode(13, DefinitionNodeType.Root,"備註 ：",OpenDataShardDefinition.RemarksCurrency ),

            };
            AddVersion("Current", currentDefinitionList);
        
        }
    }
}