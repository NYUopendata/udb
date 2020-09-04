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
            List<IStatDefinition> currentDefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"學期：",OpenDataShardDefinition.SemesterDescription) ,
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription) ,
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"系所名稱：","係指【學校系、所、學位學程之名稱】。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"學制班別：","係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"性別：","係指學生性別【男、女】。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"在學學生數：","")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"1.	本表105學年度之在學學生人數係以學校當學年度上、下學期各該系(所)有實質休學生人數者，始呈現該系(所)當學年之學生人數。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"2.	本表106學年度起在學學生人數，係以各該系(所)當學年上學期(10月15日)正式學籍之在學學生【男、女】數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來台就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root,"學期內新辦理休學人數：","")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"1.	學期內新辦理休學人數：係指於資料蒐集之學期內新申辦之休學人數，不包括本學期提出繼續休學者。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"2.  學期內新辦理休學人數之各類因素如下：")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",15,DefinitionNodeType.Sub,"(1) 因病：係指因為身心狀況不佳而休學者。")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",16,DefinitionNodeType.Sub,"(2) 因經濟困難：係指考量經濟狀況而休學者。")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",17,DefinitionNodeType.Sub,"(3) 因學業成績：係指因學業困難而休學者（106年3月開始增蒐）。")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",18,DefinitionNodeType.Sub,"(4) 因志趣不合：係指因志趣不合(含重考、轉學)而休學者（106年3月開始增蒐）")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",19,DefinitionNodeType.Sub,"(5) 因工作需求：係指因工作而辦理休學者。")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",20,DefinitionNodeType.Sub,"(6) 因懷孕：係指女性因懷孕而辦理休學者。")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",21,DefinitionNodeType.Sub,"(7) 因育嬰：係指因育嬰而辦理休學者。")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",22,DefinitionNodeType.Sub,"(8)	因兵役：係指因服兵役而辦理休學者。（107年3月開始增蒐）")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",23,DefinitionNodeType.Sub,"(9) 因出國因素：係指因出國（如留學、遊學、海外志工、移民…等）而辦理休學者。（107年3月開始增蒐）")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",24,DefinitionNodeType.Sub,"(10)    因論文因素：係指因論文撰寫而辦理休學者。（107年3月開始增蒐）")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",25,DefinitionNodeType.Sub,"(11)    因適應不良因素：係指因人際互動、學校環境適應不良而辦理休學者。（107年3月開始增蒐）")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",26,DefinitionNodeType.Sub,"(12)    因家人傷病因素：係指因家人傷病，照顧家人而辦理休學者。（107年3月開始增蒐）")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",27,DefinitionNodeType.Sub,"(13)    因考試訓練因素：係指因準備研究所、公職、就業、證照考試或參加職業訓練而辦理休學者。(107年3月開始增蒐)")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",28,DefinitionNodeType.Sub,"(14) 其他：係指非屬上述原因者歸之。"),
                new OpenDataDefinition().BuildRootNode(29,DefinitionNodeType.Root,"至學期底總休學人數：","")
                .AddSubDefinition(30,DefinitionNodeType.Sub,"1.	至學期底總休學人數：係指至學期底仍為「休學」之學生人數，亦即包含本學期內新增辦理休學人數及以前學期休學尚未復學之人數。")
                .AddSubDefinition(31,DefinitionNodeType.Sub,"2.  本表無論全學年休學或僅休1個學期（亦即上學期或下學期休學）者，均列計入。"),
                new OpenDataDefinition().BuildRootNode(32,DefinitionNodeType.Root,"備註：","")
                .AddSubDefinition(33,DefinitionNodeType.Sub,"1.  使用者如欲引用本表數據逕行計算各校各學制休學比率時，若該學制之在學人數甚少或有下列情形，可能造成休學比率失真，應予注意：")
                .AddSelectedSubDefinition("備註：-33",34,DefinitionNodeType.Sub,"(1) 休學人數無法區分休學時間點，若學生於當年10月15日前辦理休學者，因學生數不包含當年10月15日前之休學生，可能產生休學人數高於在學學生人數的情形，例如某校日間部二專共有4位學生，其中3人於10月15日前休學(即8月1日至10月14日休學)，依定義學生數計為1人，第1學期內新增休學人數計為3人。")
                .AddSelectedSubDefinition("備註：-33",35,DefinitionNodeType.Sub,"(2) 學校部分學制已不招新生，累至當學年學生數為0，惟仍殘留當學期新增或以前年度休學尚未復學之學生，若學生復學後，該校可能以現有學制之相關科系所讓學生以隨班附讀方式上課，故可能產生無學生數，卻有休學人數的情況。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「學12. 學生休學人數統計表」、【教育部技職司技專校院校務資料庫】之「表4-4-1 休、退學人數暨原因資料表」產出，並由【教育部統計處】彙整提供，以每年3月、10月統計前一學期資料為基準。"),
            };
            List<IStatDefinition> current109DefinitionList = new List<IStatDefinition>
            {
                new OpenDataDefinition().BuildRootNode(0,DefinitionNodeType.Root,"統計說明",""),
                new OpenDataDefinition().BuildRootNode(1,DefinitionNodeType.Root,"學年度[歷史資料]：",OpenDataShardDefinition.AcademicYearDescription),
                new OpenDataDefinition().BuildRootNode(2,DefinitionNodeType.Root,"學期：",OpenDataShardDefinition.SemesterDescription) ,
                new OpenDataDefinition().BuildRootNode(3,DefinitionNodeType.Root,"設立別：",OpenDataShardDefinition.BuildTypeDescription) ,
                new OpenDataDefinition().BuildRootNode(4,DefinitionNodeType.Root,"學校類別：",OpenDataShardDefinition.UniversityTypeDescription),
                new OpenDataDefinition().BuildRootNode(5,DefinitionNodeType.Root,"學校名稱：",OpenDataShardDefinition.UniversityNameDescription),
                new OpenDataDefinition().BuildRootNode(6,DefinitionNodeType.Root,"系所名稱：","係指【學校系、所、學位學程之名稱】。"),
                new OpenDataDefinition().BuildRootNode(7,DefinitionNodeType.Root,"學制班別：","係指【二專(日間)、二專(進修)、五專、學士班(日間)、學士班(進修)、碩士班(日間)、碩士在職專班、博士班】；其中學士班(日間)及學士班(進修)包含大學四年制(或四技)、大學二年制(或二技)及學士後第二專長學位學程。"),
                new OpenDataDefinition().BuildRootNode(8,DefinitionNodeType.Root,"性別：","係指學生性別【男、女】。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"在學學生數：","")
                .AddSubDefinition(10,DefinitionNodeType.Sub,"1.	本表105學年度之在學學生人數係以學校當學年度上、下學期各該系(所)有實質休學生人數者，始呈現該系(所)當學年之學生人數。")
                .AddSubDefinition(11,DefinitionNodeType.Sub,"2.	本表106學年度起在學學生人數，係以各該系(所)當學年上學期(10月15日)正式學籍之在學學生【男、女】數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來台就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root,"學期內新辦理休學人數：","")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"1.	學期內新辦理休學人數：係指於資料蒐集之學期內新申辦之休學人數，不包括本學期提出繼續休學者。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"2.  學期內新辦理休學人數之各類因素如下：")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",15,DefinitionNodeType.Sub,"(1) 因傷病：係指因受傷、生病、身心狀況不佳等因素而休學者。（109年3月開始納入因受傷因素）")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",16,DefinitionNodeType.Sub,"(2) 因經濟困難：係指考量經濟狀況而休學者。")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",17,DefinitionNodeType.Sub,"(3) 因學業成績：係指因學業困難或成績不佳因素而休學者（106年3月開始增蒐）。")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",18,DefinitionNodeType.Sub,"(4) 因志趣不合：係指因志趣不合(含就讀科系不符期待、重考、轉學)而休學者（106年3月開始增蒐）")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",19,DefinitionNodeType.Sub,"(5) 因工作需求：係指因工作而辦理休學者。")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",20,DefinitionNodeType.Sub,"(6) 因懷孕：係指女性因懷孕相關原因而辦理休學者。")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",21,DefinitionNodeType.Sub,"(7) 因育嬰：係指因育嬰而辦理休學者。")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",22,DefinitionNodeType.Sub,"(8)	因兵役：係指因兵役而辦理休學者。（107年3月開始增蒐）")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",23,DefinitionNodeType.Sub,"(9) 因出國：係指因出國（如留學、遊學、海外志工、移民…等）而辦理休學者。（107年3月開始增蒐）")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",24,DefinitionNodeType.Sub,"(10)    因論文：係指因論文撰寫而辦理休學者。（107年3月開始增蒐）")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",25,DefinitionNodeType.Sub,"(11)    因適應不良：係指因人際關係互動不佳、學校環境適應不良而辦理休學者。（107年3月開始增蒐）")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",26,DefinitionNodeType.Sub,"(12)    因家人傷病：係指因家人傷病，例如家人意外受傷，照顧家人(家庭)而辦理休學者。（107年3月開始增蒐）")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",27,DefinitionNodeType.Sub,"(13)    因考試訓練：係指因準備研究所、公職、就業、證照考試或參加職業訓練而辦理休學者。(107年3月開始增蒐)")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",28,DefinitionNodeType.Sub,"(14)    因逾期未註冊、繳費、選課：係指逾期未完成學校規定註冊程序、未繳學雜費、未繳學分費、未如期完成選課、選課學分不足、所缺學分課程未開課等原因。（109年3月開始增蒐）")
                .AddSelectedSubDefinition("學期內新辦理休學人數：-14",28,DefinitionNodeType.Sub,"(15) 其他：係指非屬上述原因者歸之。"),
                new OpenDataDefinition().BuildRootNode(29,DefinitionNodeType.Root,"截至學期底休學人數：","")
                .AddSubDefinition(30,DefinitionNodeType.Sub,"1.	 截至學期底休學人數：係指至學期底仍為「休學」之學生人數，亦即包含本學期內新增辦理休學人數及以前學期休學尚未復學之人數。")
                .AddSubDefinition(31,DefinitionNodeType.Sub,"2.  本表無論全學年休學或僅休1個學期（亦即上學期或下學期休學）者，均列計入。"),
                new OpenDataDefinition().BuildRootNode(32,DefinitionNodeType.Root,"備註：","")
                .AddSubDefinition(33,DefinitionNodeType.Sub,"1.  使用者如欲引用本表數據逕行計算各校各學制休學比率時，若該學制之在學人數甚少或有下列情形，可能造成休學比率失真，應予注意：")
                .AddSelectedSubDefinition("備註：-33",34,DefinitionNodeType.Sub,"(1) 休學人數無法區分休學時間點，若學生於當年10月15日前辦理休學者，因學生數不包含當年10月15日前之休學生，可能產生休學人數高於在學學生人數的情形，例如某校日間部二專共有4位學生，其中3人於10月15日前休學(即8月1日至10月14日休學)，依定義學生數計為1人，第1學期內新增休學人數計為3人。")
                .AddSelectedSubDefinition("備註：-33",35,DefinitionNodeType.Sub,"(2) 學校部分學制已不招新生，累至當學年學生數為0，惟仍殘留當學期新增或以前年度休學尚未復學之學生，若學生復學後，該校可能以現有學制之相關科系所讓學生以隨班附讀方式上課，故可能產生無學生數，卻有休學人數的情況。"),
                new OpenDataDefinition().BuildRootNode(9,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「學12. 學生休學人數統計表」、【教育部技職司技專校院校務資料庫】之「表4-4-1 休、退學人數暨原因資料表」產出，並由【教育部統計處】彙整提供，以每年3月、10月統計前一學期資料為基準。"),
            };
            AddVersion("Current", currentDefinitionList);
            AddVersion("Test", current109DefinitionList);
        }
    }
}