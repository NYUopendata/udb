using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Evaluation.ServiceLayer.StatDefinition
{
    public class InstitutionalEvaluationCycle2DefinitionCollection : DefinitionCollection
    {
        public InstitutionalEvaluationCycle2DefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root, "大學校院校務評鑑：","")
                .AddSubDefinition(3,DefinitionNodeType.Sub,"1.依據大學法第5規定(略以)教育部為促進大學發展，設置財團法人高等教育評鑑中心基金會(簡稱高評中心)定期辦理大學評鑑，並公告結果，作為學校調整發展之依據；其評鑑應符合多元與專業原則，相關辦法由教育部訂定。")
                .AddSubDefinition(4,DefinitionNodeType.Sub,"2.大學校院校務評鑑以改善並確保教育品質為出發點，期待藉由各校自我評鑑及實地訪評，確認是否每一項功能運作達成學校設立宗旨與目標，協助學校自我定位、發現優劣勢並強化發展特色，促進自我改進為目的。"),


                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "大學校院校務評鑑第二週期(106至107年)","")
                .AddSubDefinition(6,DefinitionNodeType.Sub,"1.大學校院校務評鑑第二週期(106至107年)：延續第一週期大學校務評鑑宗旨，透過自我評鑑與專家訪評，檢視校務治理、教學、研究、服務及學生學習成果，確保學校符合設立宗旨與目標。評鑑採專業認可模式，尊重各校自我定位，避免量化排名，並強調 PDCA 品質循環，以推動持續改進。評鑑除展現辦學成效與特色，亦要求善盡社會責任，並提供高等教育發展建議，作為政策制定依據(詳細內容請參閱高評中心大學校院校務評鑑第二週期(106年至107年)實施計畫，請參閱附件)。")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"2.本表公布大學校院校務評鑑第二週期(106至107年) 採分年(2年)評鑑，並僅公布教育部高等教育司所屬一般大學及宗教研修學院共75校為主，清單如下(依受授評時間及排列，不包括國立空中大學及高雄市立空中大學)：")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"(1)106年度上半年(計12校)：中信金融管理學院、台灣首府大學、明道大學、法鼓文理學院、真理大學、國立金門大學、基督教台灣浸會神學院、開南大學、臺北市立大學、臺北基督學院、稻江科技暨管理學院、康寧大學。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"(2)106年度下半年(計12校)：大同大學、中國文化大學、佛光大學、馬偕醫學院(馬偕醫學大學)、國立中正大學、國立高雄大學、國立臺東大學、國立臺南藝術大學、國立臺灣藝術大學、國立臺灣體育運動大學、國立聯合大學、國立體育大學。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"(3)107年度上半年(計24校)：大葉大學、中山醫學大學、中原大學、中華大學、元智大學、玄奘大學、亞洲大學、長榮大學、南華大學、國立中山大學、國立中央大學、國立中興大學、國立東華大學、國立屏東大學、國立高雄師範大學、國立嘉義大學、國立臺北教育大學、國立臺北藝術大學、國立臺灣海洋大學、逢甲大學、慈濟大學、義守大學、實踐大學、靜宜大學。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"(4)107年度下半年(計27校)：中國醫藥大學、一貫道天皇學院、一貫道崇德學院、世新大學、台灣神學研究學院、東吳大學、東海大學、長庚大學、高雄醫學大學、國立交通大學(國立陽明交通大學)、國立成功大學、國立宜蘭大學、國立政治大學、國立清華大學、國立陽明大學(國立陽明交通大學)、國立彰化師範大學、國立暨南國際大學、國立臺中教育大學、國立臺北大學、國立臺南大學、國立臺灣大學、國立臺灣師範大學、淡江大學、華梵大學、臺北醫學大學、輔仁大學、銘傳大學。"),

                 new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root, "大學校院校務評鑑第二週期(106至107年)指標及認可結果","")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"1.大學校院校務評鑑第二週期(106至107年)指標，共分為4大評鑑項目，簡述如下：")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"(1)校務治理與經營：係指大學應依自我定位與校務發展計畫，建立行政決策與運作架構，進行資源配置，並透過有效治理機制確保校務品質。同時，應結合產官學合作以強化辦學特色，善盡社會責任，提供多元教育機會與支持弱勢學生，以培養優質人才並確保學習成效。")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"(2)校務資源與支持系統：係指學校應依校務發展計畫妥善規劃財力、物力與人力資源，確保教學與研究需求。建立教師評核與獎勵機制，促進專業成長；並透過導師制、學習輔導及管理機制支持學生，掌握學習歷程與成效。藉由完善的資源運用，確保教育目標落實。")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"(3)辦學成效：係指學校辦學成效主體包括治理與經營成效、教師教學與學術成效、學生學習成效以及資訊公開成效。同時，確保辦學承諾能被完全履行，並能準確地達成預期之教育成效。")
                .AddSubDefinition(17,DefinitionNodeType.Sub,"(4)自我改善與永續發展：係指學校應建立自我評鑑制度，持續檢視行政與教學表現，並據以推動改進，提升教育品質。應善用校務與系所評鑑結果作為改善依據，並發展創新與永續策略，在財務健全下保障教職員生權益，使全體成員共享成果，確保學校長期穩健發展。")
                .AddSubDefinition(18,DefinitionNodeType.Sub,"2.大學校院校務評鑑第二週期(106至107年)結果採認可制，各評鑑項目結果區分為「通過」、「有條件通過」及「未通過」等3種認可結果，其各類結果之處理方式與有效年數")
                .AddSubDefinition(20,DefinitionNodeType.Sub,"(1)通過：提出自我改善計畫與執行成果，報財團法人高等教育評鑑中心基金會備查。")
                .AddSubDefinition(21,DefinitionNodeType.Sub,"(2)有條件通過：")
                .AddSubDefinition(22,DefinitionNodeType.Sub,"A.提出自我改善計畫與執行成果，接受「追蹤評鑑」。")
                .AddSubDefinition(22,DefinitionNodeType.Sub,"B.追蹤評鑑內容僅針對評鑑結果所提問題與缺失。")
                .AddSubDefinition(23,DefinitionNodeType.Sub,"(3)未通過：")
                .AddSubDefinition(24,DefinitionNodeType.Sub,"A.提出自我改善計畫與執行成果，接受再評鑑。")
                .AddSubDefinition(25,DefinitionNodeType.Sub,"B.再評鑑作業根據評鑑項目，提出自我評鑑報告，重新進行評鑑。")
                .AddSubDefinition(26,DefinitionNodeType.Sub,"(4)備註：")
                .AddSubDefinition(27,DefinitionNodeType.Sub,"A.認可有效期限為6年。")
                .AddSubDefinition(28,DefinitionNodeType.Sub,"B.各種處理方式均以評鑑結果正式公布日起1年為改善期。")
                .AddSubDefinition(29,DefinitionNodeType.Sub,"C.追蹤評鑑或再評鑑通過後，有效期間為本次6年評鑑循環剩餘時間。"),

                new OpenDataDefinition().BuildRootNode(30,DefinitionNodeType.Root,"備註：","若對於本表公告資訊有相關疑義或建議者，請逕洽財團法人高等教育評鑑中心基金會， 電話：(02)3343-1200；服務信箱：service@heeact.edu.tw。"),
                new OpenDataDefinition().BuildRootNode(31, DefinitionNodeType.Root,"資料來源 ：","本表公布資訊，將由【財團法人高等教育評鑑中心基金會】彙整提供，若有相關問題可洽詢該會。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}