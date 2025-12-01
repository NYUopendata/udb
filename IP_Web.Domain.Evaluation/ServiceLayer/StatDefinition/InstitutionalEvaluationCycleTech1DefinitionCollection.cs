using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Evaluation.ServiceLayer.StatDefinition
{
    public class InstitutionalEvaluationCycleTech1DefinitionCollection : DefinitionCollection
    {
        public InstitutionalEvaluationCycleTech1DefinitionCollection()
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
            string academicYear = ConfigurationManager.AppSettings["AcademicYear"] ?? "114";
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string[] possiblePaths = new[]
            {
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "校務評鑑", "InstitutionalEvaluationCycleTech1.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "校務評鑑", "InstitutionalEvaluationCycleTech1.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "校務評鑑", "InstitutionalEvaluationCycleTech1.json")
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
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root, "技專校院校務評鑑","")
                .AddSubDefinition(3,DefinitionNodeType.Sub,"1.依據大學法第5條規定及專科學校法第12條規定(略以)教育部為促進大學及專科學校發展，依行政程序法第16條委請社團法人台灣評鑑協會(簡稱台評會)定期辦理技專校院校務評鑑，並公告結果，作為學校調整發展之依據；其評鑑應符合多元與專業原則，相關辦法由教育部訂定。")
                .AddSubDefinition(4,DefinitionNodeType.Sub,"2.技專校院校務評鑑以改善並確保教育品質為出發點，期待藉由各校自我評鑑及實地訪評，確認是否每一項功能運作達成學校設立宗旨與目標，協助學校自我定位、發現優劣勢並強化發展特色，促進自我改進為目的。"),

                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "技專校院校務評鑑新週期-第一週期(108至112學年度)","")
                .AddSubDefinition(new OpenDataDefinition{ Seq=6, NodeType =DefinitionNodeType.Sub, Content ="技專校院校務評鑑新週期-第一週期(108至112學年度)：技專校院評鑑相關工作自108學年度邁入新一輪評鑑週期起，即秉持務實致用與降低學用落差之精神，針對當年度各受評學校進行校務評鑑作業，促使學校精實校務治理並發揮自我監督的精神，強化學校自身特色發展，以確立自我定位與目標，並重視校內各系所教學品質與持續自我精進，裨益教學回歸以實現學生良好學習成果為導向，鏈結產業發展趨勢為學生培育重點，以達技職教育務實致用之宗旨(詳細內容請參閱台評會技專校院校務評鑑新週期-第一週期(108至112學年度)實施計畫，請參閱/link/)。" ,AttachedName="附件",AttachedLink =OpenDataShardDefinition.EvaluationListPdf})
                .AddSubDefinition(7,DefinitionNodeType.Sub,"1.科技大學、技術學院及專科學校-108學年度前各學制評鑑週期不同：")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"(1)科技校院自98學年度起評鑑週期調整為5年，科技大學近4次評鑑週期分別為98-102學年度、103-107學年度、108-112學年度及113-107學年度(辦理中)；技術學院評鑑近4次評鑑週期分別為99-103學年度、104-108學年度、108-112學年度及113-107學年度(辦理中)，因108學年度無技術學院受評，爰104-108學年度次一評鑑週期自108學年度起調整為108-112學年度，以與科技大學評鑑週期一致。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"(2)專科學校前1評鑑週期為4年(即105-108學年度，107及108學年度無受評學校)，自108學年度起調整評鑑週期為5年，爰專科學校得於108學年度調整評鑑週期為108至112學年度，以與科技大學及技術學院評鑑週期齊一。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"2.科技大學、技術學院及專科學校-108學年度後各學制評鑑週期齊一：")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"(1)因科技大學、技術學院及專科學校院分別自103學年度、104學年度及108學年度起均採取認可制評鑑，復因技專校院各學制評鑑週期得規劃於108學年度規劃為齊一辦理，爰本案已於106年11月22日奉核後依規劃時程辦理。")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"(2)技專校院108學年度各學制評鑑週期統整後之校務評鑑週期，簡稱為「技專校院校務評鑑新週期」。"),

                 new OpenDataDefinition().BuildRootNode(13,DefinitionNodeType.Root, "技專校院校務評鑑新週期-第一週期(108至112學年度)指標及評鑑結果","")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"1.技專校院校務評鑑新週期-第一週期(108至112學年度)指標，共分為四大評鑑項目，簡述如下：")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"(1)校務經營與發展：學校能闡明清楚且明確的使命、該使命所期待的成果、以及如何實現這些成果的策略，並能訂定未來持續改善和創新的行動來符合這個使命、預期成果和策略。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"(2)課程與教學：學校能配合教育目標，進行課程規劃與師資聘任，並投入各項資源與提供支援措施，以提升教師教學成效。")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"(3)學生學習確保與成效：學生學習目標與成果能反映利害關係人(含產企業、校友、學生及家長、大學社區、政策決策者等)的期望，並與學校的使命、策略和預期成果相一致。")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"(4)校務經營績效與自我改善：學校展現自我定位下之辦學績效，並能建立及落實自我改善機制。")
                .AddSubDefinition(18,DefinitionNodeType.Sub,"2.技專校院校務評鑑新週期-第一週期(108至112學年度)評鑑結果採認可制，採每一評鑑項目分別認可，分為「通過」、「有條件通過」及「未通過」3種結果：")
                .AddSubDefinition(19,DefinitionNodeType.Sub,"(1)通過：受評學校於評鑑結果公告後1年內，提出「自我改善計畫與執行成果」。")
                .AddSubDefinition(20,DefinitionNodeType.Sub,"(2)有條件通過：受評學校於評鑑結果公告後1年內，提出「自我改善計畫與執行成果」，並於當年度接受追蹤評鑑，針對評鑑結果中待改善事項進行檢視。")
                .AddSubDefinition(21,DefinitionNodeType.Sub,"(3)未通過：受評學校於評鑑結果公告後1年內，提出「自我改善計畫與執行成果」，並於當年度接受再評鑑，根據評鑑項目提出自評報告，重新進行評鑑。")
                .AddSubDefinition(22,DefinitionNodeType.Sub,"(4)備註：")
                .AddSubDefinition(23,DefinitionNodeType.Sub,"A.評鑑結果有效期間為5年(自評鑑結果公布次學年度起算5年)。")
                .AddSubDefinition(24,DefinitionNodeType.Sub,"B.技專校院校務評鑑由本部每年行政委託評鑑機構辦理，並每年公告評鑑實施計畫。各校於5年評鑑週期內分年輪評，評鑑週期內之追蹤評鑑及再評鑑學校評鑑結果如更新，有效期間為評鑑學校本次5年評鑑週期之剩餘時間。")
                .AddSubDefinition(25,DefinitionNodeType.Sub,"3.關於技專校院校務評鑑新週期前(即107學年度(包含107學年度)之前)之學校評鑑結果資料，請參閱社團法人台灣評鑑協會網站。"),

                new OpenDataDefinition().BuildRootNode(30,DefinitionNodeType.Root,"備註：","若對於本表公告資訊有相關疑義或建議者，請逕洽社團法人台灣評鑑協會，電話：(02)3343-1113；服務信箱：ins-eval@twaea.org.tw。"),
                new OpenDataDefinition().BuildRootNode(31, DefinitionNodeType.Root,"資料來源 ：","本表公布資訊，將由【社團法人台灣評鑑協會】彙整提供，若有相關問題可洽詢該會。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}