using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Teacher.ServiceLayer.StatDefinition
{
    public class SirdUniversityFullTeacherLvUpAndRateDefinitionCollection : DefinitionCollection
    {
        public SirdUniversityFullTeacherLvUpAndRateDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "是否為教育部全部授權自審學校：","係指學校依「教育部授權專科以上學校自行審查教師資格作業要點」第3點規定，經教育部全部授權自行審查「各等級教師資格」者(含授權自審觀察期)，則為【是】；若僅經教育部授權「部分教師等級」自審者或未經教育部授權者，則為【否】。"),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"專任教師升等方式：","")
                 .AddSubDefinition(7,DefinitionNodeType.Sub,"專任教師升等方式：係指學校專任教師依「專科以上學校教師資格審定辦法」(審定辦法)條文送審之類別，包括【學位論文(文憑送審)；專門著作(學術)；專門著作(教學實踐研究)；文藝創作展演(作品及成就)；技術研發(技術報告)；體育競賽(作品及成就)；教學實踐研究(技術報告)】等：")
                .AddSubDefinition(8,DefinitionNodeType.Sub,"1.	學位論文(文憑送審)：係指符合「專科以上學校教師資格審定辦法」第19條規定送審。")
                .AddSubDefinition(9,DefinitionNodeType.Sub,"2.	專門著作(學術)：係指符合「專科以上學校教師資格審定辦法」第14條規定送審。")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"3.	專門著作(教學實踐研究)：係指符合「專科以上學校教師資格審定辦法」辦法第16條送審。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"4.	文藝創作展演(作品及成就)：係指符合「專科以上學校教師資格審定辦法」第17條規定送審。")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"5.	技術研發(技術報告)：係指符合「專科以上學校教師資格審定辦法」第15條規定送審。")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"6.	體育競賽(作品及成就)：係指符合「專科以上學校教師資格審定辦法」第18條規定送審。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"7.	教學實踐研究(技術報告)：係指符合「專科以上學校教師資格審定辦法」辦法第16條送審。"),
                new OpenDataDefinition().BuildRootNode(14,DefinitionNodeType.Root,"專任教師申請升等之人數 ：","")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"1. 專任教師升等人數：係指學校依據「教師法」、「教育人員任用條例」、「專科以上學校進用編制外專任教學人員實施原則」、「專科學校專業及技術教師遴聘辦法」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師，包括任教中、帶職帶薪、留職停薪及借調到政府單位之專任教師申請升等人數，不包括借調至他校或民間之專任教師升等人數。")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"2. 專任教師申請升等之人數：係指符合前揭定義之學校專任教師【申請各等級教師升等審查】人數。"),
                new OpenDataDefinition().BuildRootNode(17, DefinitionNodeType.Root,"專任教師通過升等之各職級人數：","係指學校專任教師通過並獲教育部核發【教授；副教授；助理教授】證書之各等級升等人數。"),
                new OpenDataDefinition().BuildRootNode(18,DefinitionNodeType.Root, "專任教師通過升等比率(%)：","係指學校【通過升等專任教師人數】占【申請升等之專任教師人數】之比率，計算後之數值超過100％者，將以100呈現。"),
                new OpenDataDefinition().BuildRootNode(18,DefinitionNodeType.Root, "備註：","自111學年度起，專任教師升等方式之專門著作區分為【專門著作(學術)】及【專門著作(教學實踐研究)】。"),
                new OpenDataDefinition().BuildRootNode(19, DefinitionNodeType.Root,"資料來源：","資料由【教育部高教司大學校院校務資料庫】之「教3.專任教師通過升等明細表」、【教育部技職司技專校院校務資料庫】之「表1-5.教師升等資料表」提供，每年10月統計前一學年度資料。" ),
            };
            AddVersion("Current", currentDefinitionList);


            //List<IStatDefinition> testDefinitionList = new List<IStatDefinition>
            //{
            //    new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
            //    new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription),
            //    new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
            //    new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
            //    new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root, "學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
            //    new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root, "是否為教育部全部授權自審學校：","係指學校依「教育部授權專科以上學校自行審查教師資格作業要點」第3點規定，經教育部全部授權自行審查「各等級教師資格」者(含授權自審觀察期)，則為【是】；若僅經教育部授權「部分教師等級」自審者或未經教育部授權者，則為【否】。"),
            //    new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"專任教師升等方式：","")
            //     .AddSubDefinition(7,DefinitionNodeType.Sub,"專任教師升等方式：係指學校專任教師依「專科以上學校教師資格審定辦法」(審定辦法)條文送審之類別，包括【學位論文(文憑送審)；專門著作(學術)；專門著作(教學實踐研究)；文藝創作展演(作品及成就)；技術研發(技術報告)；體育競賽(作品及成就)；教學實踐研究(技術報告)】等：")
            //    .AddSubDefinition(8,DefinitionNodeType.Sub,"1.	學位論文(文憑送審)：係指符合「專科以上學校教師資格審定辦法」第19條規定送審。")
            //    .AddSubDefinition(9,DefinitionNodeType.Sub,"2.	專門著作(學術)：係指符合「專科以上學校教師資格審定辦法」第14條規定送審。")
            //    .AddSubDefinition(10,DefinitionNodeType.Sub,"3.	專門著作(教學實踐研究)：係指符合「專科以上學校教師資格審定辦法」辦法第16條送審。")
            //    .AddSubDefinition(11,DefinitionNodeType.Sub,"4.	文藝創作展演(作品及成就)：係指符合「專科以上學校教師資格審定辦法」第17條規定送審。")
            //    .AddSubDefinition(12,DefinitionNodeType.Sub,"5.	技術研發(技術報告)：係指符合「專科以上學校教師資格審定辦法」第15條規定送審。")
            //    .AddSubDefinition(13,DefinitionNodeType.Sub,"6.	體育競賽(作品及成就)：係指符合「專科以上學校教師資格審定辦法」第18條規定送審。")
            //    .AddSubDefinition(14,DefinitionNodeType.Sub,"7.	教學實踐研究(技術報告)：係指符合「專科以上學校教師資格審定辦法」辦法第16條送審。"),
            //    new OpenDataDefinition().BuildRootNode(14,DefinitionNodeType.Root,"專任教師申請升等之人數 ：","")
            //    .AddSubDefinition(15,DefinitionNodeType.Sub,"1. 專任教師升等人數：係指學校依據「教師法」、「教育人員任用條例」、「專科以上學校進用編制外專任教學人員實施原則」、「專科學校專業及技術教師遴聘辦法」、「學校教職員退休條例」、「學校法人及其所屬私立學校教職員退休撫卹離職資遣條例」、「公立專科以上學校辦理教授副教授延長服務案件處理要點」、學校制定「專任教師基本授課時數」等相關規定聘任之專任教師，包括任教中、帶職帶薪、留職停薪及借調到政府單位之專任教師申請升等人數，不包括借調至他校或民間之專任教師升等人數。")
            //    .AddSubDefinition(16,DefinitionNodeType.Sub,"2. 專任教師申請升等之人數：係指符合前揭定義之學校專任教師【申請各等級教師升等審查】人數。"),
            //    new OpenDataDefinition().BuildRootNode(17, DefinitionNodeType.Root,"專任教師通過升等之各職級人數：","係指學校專任教師通過並獲教育部核發【教授；副教授；助理教授】證書之各等級升等人數。"),
            //    new OpenDataDefinition().BuildRootNode(18,DefinitionNodeType.Root, "專任教師通過升等比率(%)：","係指學校【通過升等專任教師人數】占【申請升等之專任教師人數】之比率，計算後之數值超過100％者，將以100呈現。"),
            //    new OpenDataDefinition().BuildRootNode(18,DefinitionNodeType.Root, "備註：","自111學年度起，專任教師升等方式之專門著作區分為【專門著作(學術)】及【專門著作(教學實踐研究)】。"),
            //    new OpenDataDefinition().BuildRootNode(19, DefinitionNodeType.Root,"資料來源：","資料由【教育部高教司大學校院校務資料庫】之「教3.專任教師通過升等明細表」、【教育部技職司技專校院校務資料庫】之「表1-5.教師升等資料表」提供，每年10月統計前一學年度資料。" ),
            //};
            //AddVersion("Test", testDefinitionList);--待2月發布(第二階段)-->2024/2/23(已更新)
        }
    }
}