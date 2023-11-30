using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    public class SirdInternshipRightsProtectionDefinitionCollection : DefinitionCollection
    {
        public SirdInternshipRightsProtectionDefinitionCollection()
        {
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
               new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明"," "),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription ),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Sub,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Sub,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Sub,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),

                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Sub,"系所名稱：",OpenDataShardDefinition.DepartmentNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Sub,"學制班別：",OpenDataShardDefinition.EduSystemDescription),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Sub,"實習機構行業別：","係指實習機構對照行政院第10次修訂「行業標準分類」(105年1月)之類型，包含【農、林、漁、牧業；礦業及土石採取業；製造業；電力及燃氣供應業；用水供應及污染整治業；營建工程業；批發及零售業；運輸及倉儲業；住宿及餐飲業；出版、影音製作、傳播及資通訊服務業；金融及保險業；不動產業；專業、科學及技術服務業；支援服務業；公共行政及國防、強制性社會安全；教育業；醫療保健及社會工作服務業；藝術、娛樂及休閒服務業；其他服務業】。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Sub,"實習機構數：","係指學校系所當年度安排學生前往實習之機構數。"),
    
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"投保情形(人次)：","")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"係指依據「勞工保險或大專校院校外實習學生團體保險」等相關規定辦理【僅勞保；僅校外實習保險；兩者皆有；兩者皆無】之投保情形人次：")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"1.	僅勞保：係指學生於實習期間，「僅」投保「勞工保險」。")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"2.	僅校外實習保險：係指學生於實習期間，「僅」投保「大專校院校外實習學生團體保險」。")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"3.	兩者皆有：係指學生於實習期間，同時投保「勞工保險」和「大專校院校外實習學生團體保險」。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"4.	兩者皆無：係指學生於實習期間，「未」投保「勞工保險」和「大專校院校外實習學生團體保險」等任一種保險。"),

                new OpenDataDefinition().BuildRootNode(15,DefinitionNodeType.Root,"實習待遇(人次)：","")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"係指學生於實習期間獲取【工資；獎學金；津貼；無】之實習待遇人次：")
                .AddSubDefinition(17,DefinitionNodeType.Sub,"1.	工資：係指學生實習之機構按照「勞動基準法」規定，給予學生符合最低基本月薪工資之待遇。")
                .AddSubDefinition(18,DefinitionNodeType.Sub,"2.	獎學金：係指學生實習之機構「給予」實習學生一定金額的獎勵金。")
                .AddSubDefinition(19,DefinitionNodeType.Sub,"3.	津貼：係指學生實習之機構「給予」基本保障的各類津貼(如生活津貼、實習津貼)。")
                .AddSubDefinition(20,DefinitionNodeType.Sub,"4.	無：係指學生實習之機構並未提供任何待遇。"),

                new OpenDataDefinition().BuildRootNode(21 , DefinitionNodeType.Root, "資料來源：", "資料由【教育部高教司大學校院校務資料庫】之「學 10-2. 學生實習機構及權益保障」、【教育部技職司技專校院校務資料庫】之「表4-7-4 實習機構及實習條件表」產出，並由【教育部高教司】、【教育部技職司】彙整提供，以每年10月15日為統計基準日。")
            }; 
            AddVersion("Current", currentDefinitionList);



            List<IStatDefinition> testDefinitionList = new List<IStatDefinition>
            {
               new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明"," "),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription ),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Sub,"設立別：",OpenDataShardDefinition.BuildTypeDescription),
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Sub,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Sub,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),

                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Sub,"系所名稱：",OpenDataShardDefinition.DepartmentNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Sub,"學制班別：",OpenDataShardDefinition.EduSystemDescription),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Sub,"實習機構行業別：","係指實習機構對照行政院最新修訂「行業標準分類」之類型，包含【農、林、漁、牧業；礦業及土石採取業；製造業；電力及燃氣供應業；用水供應及污染整治業；營建工程業；批發及零售業；運輸及倉儲業；住宿及餐飲業；出版影音及資通訊業；金融及保險業；不動產業；專業、科學及技術服務業；支援服務業；公共行政及國防、強制性社會安全；教育業；醫療保健及社會工作服務業；藝術、娛樂及休閒服務業；其他服務業】。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Sub,"實習機構數：","係指學校系所當年度安排學生前往實習之機構數。"),

                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"投保情形(人次)：","")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"係指依據「勞工保險或大專校院校外實習學生團體保險」等相關規定辦理【僅勞保；僅校外實習保險；兩者皆有；兩者皆無】之投保情形人次：")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"1.	僅勞保：係指學生於實習期間，「僅」投保「勞工保險」。")
                .AddSubDefinition(12,DefinitionNodeType.Sub,"2.	僅校外實習保險：係指學生於實習期間，「僅」投保「大專校院校外實習學生團體保險」或學校自行投保「其他意外險」，惟不包含學生平安險。")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"3.	兩者皆有：係指學生於實習期間，同時投保「勞工保險」和「大專校院校外實習學生團體保險」。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"4.	兩者皆無：係指學生於實習期間，「未」投保「勞工保險」和「大專校院校外實習學生團體保險」等任一種保險。"),

                new OpenDataDefinition().BuildRootNode(15,DefinitionNodeType.Root,"實習待遇(人次)：","")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"係指學生於實習期間獲取【工資；獎學金；津貼；無】之實習待遇人次：")
                .AddSubDefinition(17,DefinitionNodeType.Sub,"1.	工資：係指學生實習之機構按照「勞動基準法」規定，給予學生符合最低基本月薪工資之待遇。")
                .AddSubDefinition(18,DefinitionNodeType.Sub,"2.	獎學金：係指學生實習之機構「給予」實習學生一定金額的獎勵金。")
                .AddSubDefinition(19,DefinitionNodeType.Sub,"3.	津貼：係指學生實習之機構「給予」基本保障的各類津貼(如生活津貼、實習津貼)。")
                .AddSubDefinition(20,DefinitionNodeType.Sub,"4.	無：係指學生實習之機構並未提供任何待遇。"),

                new OpenDataDefinition().BuildRootNode(21 , DefinitionNodeType.Root, "資料來源：", "資料由【教育部高教司大學校院校務資料庫】之「學10-2.學生實習機構及權益保障」、【教育部技職司技專校院校務資料庫】之「表4-7-4 實習機構及實習條件表」產出，並由【教育部高教司】、【教育部技職司】彙整提供，以每年10月15日為統計基準日。")
            };
            AddVersion("Test", testDefinitionList);
        }
    }
}