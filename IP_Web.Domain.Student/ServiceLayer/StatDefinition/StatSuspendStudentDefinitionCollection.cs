using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    public class StatSuspendStudentDefinitionCollection : DefinitionCollection
    {
        public StatSuspendStudentDefinitionCollection()
        {
           
            List<IStatDefinition> current109DefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription),
              
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription) ,
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"系所名稱：","係指【學校系、所、學位學程之名稱】。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"學制班別：","係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"性別：","係指學生性別【男、女】。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"在學學生數：","")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"1.	本表105學年度之在學學生人數係以學校當學年度上、下學期各該系(所)有實質休學生人數者，始呈現該系(所)當學年之學生人數。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"2.	本表106學年度起在學學生人數，係以各該系(所)當學年上學期(10月15日)正式學籍之在學學生【男、女】數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來台就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root,"於學年底處於休學狀態之人數：","")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"1.	於學年底處於休學狀態之人數：係指截至該學年底仍處於休學狀態之人數，包括本學年內及本學年以前申辦休學，但截至該學年底均未復學之人數。")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"2.	休學人數之各類因素如下：")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"(1) 因傷病：係指因受傷、生病、身心狀況不佳等因素而休學者。")
                .AddSubDefinition(17,DefinitionNodeType.Sub,"(2) 因經濟困難：係指因考量經濟狀況而休學者。")
                .AddSubDefinition(18,DefinitionNodeType.Sub,"(3) 因學業成績不佳：係指因學業困難或成績不佳因素而休學者。（106年3月開始增蒐）")
                .AddSubDefinition(19,DefinitionNodeType.Sub,"(4) 因志趣不合：係指因志趣不合(含就讀科系不符期待、重考、轉學)而休學者。（106年3月開始增蒐）")
                .AddSubDefinition(20,DefinitionNodeType.Sub,"(5) 因工作需求：係指因工作而辦理休學者。")
                .AddSubDefinition(21,DefinitionNodeType.Sub,"(6) 因懷孕：係指女性因懷孕相關原因而辦理休學者。")
                .AddSubDefinition(22,DefinitionNodeType.Sub,"(7) 因育嬰：係指因育嬰而辦理休學者。")
                .AddSubDefinition(23,DefinitionNodeType.Sub,"(8) 因兵役：係指因兵役而辦理休學者。（107年3月開始增蒐）")
                .AddSubDefinition(24,DefinitionNodeType.Sub,"(9) 因出國：係指因出國（如留學、遊學、海外志工、移民…等）而辦理休學者。（107年3月開始增蒐）")
                .AddSubDefinition(25,DefinitionNodeType.Sub,"(10) 因論文撰寫：係指因論文撰寫而辦理休學者。（107年3月開始增蒐）")
                .AddSubDefinition(26,DefinitionNodeType.Sub,"(11) 因適應不良：係指因人際關係互動不佳、學校環境適應不良而辦理休學者。（107年3月開始增蒐）")
                .AddSubDefinition(27,DefinitionNodeType.Sub,"(12) 因家人傷病：係指因家人傷病，例如家人意外受傷，照顧家人(家庭)而辦理休學者。（107年3月開始增蒐）")
                .AddSubDefinition(28,DefinitionNodeType.Sub,"(13) 因考試訓練：係指因準備研究所、公職、就業、證照考試或參加職業訓練而辦理休學者。(107年3月開始增蒐)")
                .AddSubDefinition(29,DefinitionNodeType.Sub,"(14) 因逾期未註冊、繳費、選課：係指逾期未完成學校規定註冊程序、未繳學雜費、未繳學分費、未如期完成選課、選課學分不足、所缺學分課程未開課等原因。（109年3月開始增蒐）")
                .AddSubDefinition(30,DefinitionNodeType.Sub,"(15) 其他：係指非屬上述原因者歸之。"),
                new OpenDataDefinition().BuildRootNode(32,DefinitionNodeType.Root,"備註：","")
                .AddSubDefinition(33,DefinitionNodeType.Sub,"1.	使用者如欲引用本表數據逕行計算各校各學制休學比率時，若該學制之在學人數甚少或有下列情形，可能造成休學比率失真，應予注意：")
                .AddSelectedSubDefinition("備註：-33",34,DefinitionNodeType.Sub,"(1)	休學人數無法區分休學時間點，若學生於當年10月15日前辦理休學者，因學生數不包含當年10月15日前之休學生，可能產生休學人數高於在學學生人數的情形。")
                .AddSelectedSubDefinition("備註：-33",35,DefinitionNodeType.Sub,"(2)	學校部分學制已不招新生，惟仍殘留以前學年休學尚未復學之學生，故可能產生無學生數，卻有休學人數的情況。")
                .AddSubDefinition(34,DefinitionNodeType.Sub,"2. 自111學年起公布前一學年度(110學年)停辦學校之本表資訊，請逕行下載檔案(如.xlsx/.ods/.csv檔)查詢；本表學校名稱之查詢清單，僅呈現存續學校名稱。"),

                new OpenDataDefinition().BuildRootNode(35,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「學12. 學生休學人數統計表」、【教育部技職司技專校院校務資料庫】之「表4-4-1 休、退學人數暨原因資料表」產出，並由【教育部統計處】彙整提供，以每年10月統計前一學年資料為基準。"),
            };
           
            AddVersion("Current", current109DefinitionList);



            List<IStatDefinition> testDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription),

                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription) ,
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"系所名稱：","係指【學校系、所、學位學程之名稱】。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"學制班別：","係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"性別：","係指學生性別【男、女】。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"在學學生數：","")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"1.	本表105學年度之在學學生人數係以學校當學年度上、下學期各該系(所)有實質休學生人數者，始呈現該系(所)當學年之學生人數。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"2.	本表106學年度起在學學生人數，係以各該系(所)當學年上學期(10月15日)正式學籍之在學學生【男、女】數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來台就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root,"於學年底處於休學狀態之人數：","")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"1.	於學年底處於休學狀態之人數：係指截至該學年底仍處於休學狀態之人數，包括本學年內及本學年以前申辦休學，但截至該學年底均未復學之人數。")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"2.	休學人數之各類因素如下：")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"(1) 因傷病：係指因受傷、生病、身心狀況不佳等因素而休學者。")
                .AddSubDefinition(17,DefinitionNodeType.Sub,"(2) 因經濟困難：係指因考量經濟狀況而休學者。")
                .AddSubDefinition(18,DefinitionNodeType.Sub,"(3) 因學業成績不佳：係指因學業困難或成績不佳因素而休學者。（106年3月開始增蒐）")
                .AddSubDefinition(19,DefinitionNodeType.Sub,"(4) 因志趣不合：係指因志趣不合(含就讀科系不符期待、重考、轉學)而休學者。（106年3月開始增蒐）")
                .AddSubDefinition(20,DefinitionNodeType.Sub,"(5) 因工作需求：係指因工作而辦理休學者。")
                .AddSubDefinition(21,DefinitionNodeType.Sub,"(6) 因懷孕：係指女性因懷孕相關原因而辦理休學者。")
                .AddSubDefinition(22,DefinitionNodeType.Sub,"(7) 因育嬰：係指因育嬰而辦理休學者。")
                .AddSubDefinition(23,DefinitionNodeType.Sub,"(8) 因兵役：係指因兵役而辦理休學者。（107年3月開始增蒐）")
                .AddSubDefinition(24,DefinitionNodeType.Sub,"(9) 因出國：係指因出國（如留學、遊學、海外志工、移民…等）而辦理休學者。（107年3月開始增蒐）")
                .AddSubDefinition(25,DefinitionNodeType.Sub,"(10) 因論文撰寫：係指因論文撰寫而辦理休學者。（107年3月開始增蒐）")
                .AddSubDefinition(26,DefinitionNodeType.Sub,"(11) 因適應不良：係指因人際關係互動不佳、學校環境適應不良而辦理休學者。（107年3月開始增蒐）")
                .AddSubDefinition(27,DefinitionNodeType.Sub,"(12) 因家人傷病：係指因家人傷病，例如家人意外受傷，照顧家人(家庭)而辦理休學者。（107年3月開始增蒐）")
                .AddSubDefinition(28,DefinitionNodeType.Sub,"(13) 因考試訓練：係指因準備研究所、公職、就業、證照考試或參加職業訓練而辦理休學者。(107年3月開始增蒐)")
                .AddSubDefinition(29,DefinitionNodeType.Sub,"(14) 因逾期未註冊、繳費、選課：係指逾期未完成學校規定註冊程序、未繳學雜費、未繳學分費、未如期完成選課、選課學分不足、所缺學分課程未開課等原因。（109年3月開始增蒐）")
                .AddSubDefinition(30,DefinitionNodeType.Sub,"(15) 其他：係指非屬上述原因者歸之。"),
                new OpenDataDefinition().BuildRootNode(32,DefinitionNodeType.Root,"備註：","")
                .AddSubDefinition(33,DefinitionNodeType.Sub,"1.	使用者如欲引用本表數據逕行計算各校各學制休學比率時，若該學制之在學人數甚少或有下列情形，可能造成休學比率失真，應予注意：")
                .AddSelectedSubDefinition("備註：-33",34,DefinitionNodeType.Sub,"(1)	休學人數無法區分休學時間點，若學生於當年10月15日前辦理休學者，因學生數不包含當年10月15日前之休學生，可能產生休學人數高於在學學生人數的情形。")
                .AddSelectedSubDefinition("備註：-33",35,DefinitionNodeType.Sub,"(2)	學校部分學制已不招新生，惟仍殘留以前學年休學尚未復學之學生，故可能產生無學生數，卻有休學人數的情況。")
                .AddSubDefinition(34,DefinitionNodeType.Sub,"2.	本表110學年含停辦學校資訊，請逕行下載檔案(如.xlsx/.ods/.csv檔)查詢；本表學校名稱之查詢清單，僅呈現存續學校名稱。"),

                new OpenDataDefinition().BuildRootNode(35,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「學12. 學生休學人數統計表」、【教育部技職司技專校院校務資料庫】之「表4-4-1 休、退學人數暨原因資料表」產出，並由【教育部統計處】彙整提供，以每年10月統計前一學年資料為基準。"),
            };

            AddVersion("Test", testDefinitionList);
        }
    }
}