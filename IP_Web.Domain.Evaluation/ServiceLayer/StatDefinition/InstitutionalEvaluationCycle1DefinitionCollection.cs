using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Evaluation.ServiceLayer.StatDefinition
{
    public class InstitutionalEvaluationCycle1DefinitionCollection : DefinitionCollection
    {
        public InstitutionalEvaluationCycle1DefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"設立別：","係指【查核年度】為篩選條件。"),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root, "大學校院校務評鑑：","")
                .AddSubDefinition(3,DefinitionNodeType.Sub,"1.依據大學法第5規定(略以)教育部為促進大學發展，設置財團法人高等教育評鑑中心基金會(簡稱高評中心)定期辦理大學評鑑，並公告結果，作為學校調整發展之依據；其評鑑應符合多元與專業原則，相關辦法由教育部訂定。")
                .AddSubDefinition(4,DefinitionNodeType.Sub,"2.大學校院校務評鑑以改善並確保教育品質為出發點，期待藉由各校自我評鑑及實地訪評，確認是否每一項功能運作達成學校設立宗旨與目標，協助學校自我定位、發現優劣勢並強化發展特色，促進自我改進為目的。"),


                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "大學校院校務評鑑第一週期(100年)","")
                .AddSubDefinition(6,DefinitionNodeType.Sub,"1.大學校院校務評鑑第一週期(100年)：以改善並確保教育品質為出發點，目的在確認是否每一項功能運作有助於達成學校之設立宗旨與目標，協助學校自我定位、發現優劣勢並強化發展特色，促進自我改進(詳細內容請參閱高評中心大學校院校務評鑑第一週期(100年)實施計畫，請參閱附件)。")
                .AddSubDefinition(7,DefinitionNodeType.Sub,"2.本表公布大學校院校務評鑑第一週期(100年)對象，以教育部高等教育司所屬一般大學共70校為主，清單如下(依受評時間及排列，不包括國立空中大學及高雄市立空中大學)：")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"(1)100年度上半年(計37校)：大同大學、中原大學、元智大學、玄奘大學、佛光大學、亞洲大學、東吳大學、明道大學、長庚大學、長榮大學、國立中山大學、國立中央大學、國立中正大學、國立中興大學、國立交通大學(國立陽明交通大學)、國立宜蘭大學、國立高雄大學、國立清華大學、國立陽明大學(國立陽明交通大學)、國立新竹教育大學(國立清華大學)、國立彰化師範大學、國立臺中教育大學、國立臺東大學、國立臺南大學、國立臺南藝術大學、國立臺灣師範大學、國立臺灣海洋大學、國立聯合大學、淡江大學、慈濟大學、義守大學、臺北市立教育大學、臺北市立體育學院(臺北市立大學)、輔仁大學、銘傳大學、稻江科技暨管理學院、興國管理學院(中信金融管理學院)。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"(2)100年度下半年(計33校)：大葉大學、中山醫學大學、中國文化大學、中國醫藥大學、中華大學、世新大學、立德大學(康寧大學)、東海大學、南華大學、致遠管理學院(台灣首府大學)、真理大學、馬偕醫學院(馬偕醫學大學)、高雄醫學大學、國立成功大學、國立東華大學、國立屏東教育大學(國立屏東大學)、國立政治大學、國立高雄師範大學、國立嘉義大學、國立暨南國際大學、國立臺北大學、國立臺北教育大學、國立臺北藝術大學、國立臺灣大學、國立臺灣藝術大學、國立臺灣體育學院(國立臺灣體育運動大學)、國立體育大學、逢甲大學、開南大學、靜宜大學、實踐大學、華梵大學、臺北醫學大學。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"(3)國立金門大學→計畫書無此校，但網頁上有校務評鑑102年下半年之認可結果，請確認。"),

                 new OpenDataDefinition().BuildRootNode(11,DefinitionNodeType.Root, "大學校院校務評鑑第一週期(100年)指標及認可結果","")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"1.大學校院校務評鑑第一週期(100年)指標，共分為5大評鑑項目，簡述如下：")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"(1)學校自我定位：係指大學應依據校務發展目標，分析內外部環境以確立定位，並因應國際化與市場化需求，制定發展願景與計畫，設置相關系所與學術單位，訂定學生核心能力。同時，應設專責單位推動標竿學習與策略規劃，建立追蹤與考核機制，以確保校務方向清晰，教育品質持續提升，並有效達成整體目標。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"(2)校務治理與經營：係指大學依校務發展計畫建立行政管理體系與人力配置，確保組織運作有效並符合法規，財務規劃健全以維持永續發展。同時，透過會議制度與檢核機制提升治理效能，並推動教師學術合作與學生國際交流，擴展國際視野。學校亦應定期公開校務資訊，落實社會責任，確保治理透明並提升教育品質。")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"(3)教學與學習資源：係指大學應提供充足專業之教學人力，建立教師評核與獎勵機制，以提升教學品質；並規劃健全課程架構與合理學習空間，營造安全、友善及無障礙之校園環境。同時，完善資訊、圖書、運動、住宿與實驗設施，以支援教學研究與學習發展；並透過導師制、輔導機制、社團與生涯服務，結合多元獎助學金與工讀機會，促進學生全面成長。")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"(4)績效與社會責任：係指大學應建立完善之評量機制，以確保學生在學期間學習成效，畢業時具備基本素養與核心能力；並要求教師在教學、研究與服務方面展現專業績效，持續提升教育品質與學術聲望。學校亦應定期檢視與改善相關資料與制度，作為品質保證之依據。同時，應善盡社會公民責任，關懷弱勢學生，回應社會期待，以塑造高聲望之教育機構。")
                .AddSubDefinition(17,DefinitionNodeType.Sub,"(5)持續改善與品質保證機制：係指大學應依校務發展計畫，落實「計畫-執行-檢核-行動」（PDCA）精神，建立自我評鑑制度，以檢視辦學績效並推動持續改善。同時，應透過標竿學習與行動方案強化品質管理，確保校務願景與目標達成。對外則需定期蒐集學生、教師、家長、畢業生與企業雇主等利害關係人之意見，作為改善與發展之依據，以確保校務永續精進。")
                .AddSubDefinition(18,DefinitionNodeType.Sub,"2.大學校院評鑑第一週期(100年)結果採認可制，各評鑑項目結果區分為「通過」、「有條件通過」及「未通過」等3種認可結果，其各類結果之處理方式與有效年數：")
                .AddSubDefinition(19,DefinitionNodeType.Sub,"(1)通過：提出自我改善計畫與執行成果，報財團法人高等教育評鑑中心基金會備查。")
                .AddSubDefinition(20,DefinitionNodeType.Sub,"(2)有條件通過：")
                .AddSubDefinition(21,DefinitionNodeType.Sub,"A.提出自我改善計畫與執行成果，接受「追蹤評鑑」。")
                .AddSubDefinition(22,DefinitionNodeType.Sub,"B.追蹤評鑑內容僅針對評鑑結果所提問題與缺失。")
                .AddSubDefinition(23,DefinitionNodeType.Sub,"(3)未通過：")
                .AddSubDefinition(24,DefinitionNodeType.Sub,"A.提出自我改善計畫與執行成果，接受再評鑑。")
                .AddSubDefinition(25,DefinitionNodeType.Sub,"B.再評鑑作業根據評鑑項目，提出自我評鑑報告，重新進行評鑑。")
                .AddSubDefinition(26,DefinitionNodeType.Sub,"(4)備註：")
                .AddSubDefinition(27,DefinitionNodeType.Sub,"A.認可有效期限為5年。")
                .AddSubDefinition(28,DefinitionNodeType.Sub,"B.各種處理方式均以評鑑結果。")
                .AddSubDefinition(29,DefinitionNodeType.Sub,"C.正式公布日起1年為改善期追蹤評鑑或再評鑑通過後，有效期間為本次5年評鑑循環剩餘時間。"),

                new OpenDataDefinition().BuildRootNode(30,DefinitionNodeType.Root,"備註：","若對於本表公告資訊有相關疑義或建議者，請逕洽財團法人高等教育評鑑中心基金會， 電話：(02)3343-1200；服務信箱：service@heeact.edu.tw。"),
                new OpenDataDefinition().BuildRootNode(31, DefinitionNodeType.Root,"資料來源 ：","本表公布資訊，將由【財團法人高等教育評鑑中心基金會】彙整提供，若有相關問題可洽詢該會。" ),
            };
            AddVersion("Current", currentDefinitionList);
        }
    }
}