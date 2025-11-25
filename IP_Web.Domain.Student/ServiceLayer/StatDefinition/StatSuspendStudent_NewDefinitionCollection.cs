using IP_Web.Domain.Entities.Report;
using IP_Web.Domain.Entities.ReportDefinition;
using System;
using System.Configuration;
using System.IO;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Student.ServiceLayer.StatDefinition
{
    public class StatSuspendStudent_NewDefinitionCollection : DefinitionCollection
    {
        public StatSuspendStudent_NewDefinitionCollection()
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
                Path.Combine(baseDirectory, "Static", "udata", "json", academicYear, "學生類", "StatSuspendStudent_New.json"),
                Path.Combine(baseDirectory, "..", "..", "..", "..", "slnOpenInfo", "Static", "udata", "json", academicYear, "學生類", "StatSuspendStudent_New.json"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "Static", "udata", "json", academicYear, "學生類", "StatSuspendStudent_New.json")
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
                .AddSubDefinition(11,DefinitionNodeType.Sub,"本表在學學生人數係以各該系(所)當學年上學期(10月15日)正式學籍之在學學生【男、女】數，包括本國籍學生、僑生、外國學生(含雙聯學制學生)、大陸地區來台就讀之學位生等；但不包括選讀生、休退學生、學分班、交換生(非學位生)、保留入學資格或無學籍學生等。"),
                new OpenDataDefinition().BuildRootNode(12,DefinitionNodeType.Root,"於學年底處於休學狀態之人數：","")
                .AddSubDefinition(13,DefinitionNodeType.Sub,"1.	於學年底處於休學狀態之人數：係指截至該學年底仍處於休學狀態之人數，包括本學年內及本學年以前學生自請休學及學校勒令休學，但截至該學年底均未復學之人數。")
                .AddSubDefinition(14,DefinitionNodeType.Sub,"2.	休學人數之各類因素如下：")
                .AddSubDefinition(15,DefinitionNodeType.Sub,"   (1) 學生自請休學原因：")
                .AddSubDefinition(16,DefinitionNodeType.Sub,"A.	傷病：受傷或身心疾病。")
                .AddSubDefinition(17,DefinitionNodeType.Sub,"B.	經濟困難：無力負擔就學相關費用(如學費、住宿費等)，或需負擔家計無法繼續就學等經濟因素。")
                .AddSubDefinition(18,DefinitionNodeType.Sub,"C.	就讀學校、科系不符期待：就讀之學校或科系不理想、對就讀科系缺乏興趣、或該科系職涯發展受限等。")
                .AddSubDefinition(19,DefinitionNodeType.Sub,"D.	學業成績不佳：缺課、努力不足而致成績不佳，惟因缺乏興趣而致成績不佳者請歸入「就讀學校、科系不符期待」。")
                .AddSubDefinition(20,DefinitionNodeType.Sub,"E.	工作：因工作而休學，惟因經濟因素選擇工作放棄學業者請歸入「經濟困難」;參與青年教育與就業儲蓄帳戶方案中之「青年就業領航計畫」者，請歸入本項。")
                .AddSubDefinition(21,DefinitionNodeType.Sub,"F.	懷孕：懷孕、生(流)產之女性方可歸入此項。")
                .AddSubDefinition(22,DefinitionNodeType.Sub,"G.	育嬰：父母因需照顧嬰幼兒子女而休學。")
                .AddSubDefinition(23,DefinitionNodeType.Sub,"H.	兵役：欲先行入伍而休學；112學年起納入依「大學校院學士班學生就學期間服役彈性修業實施指引」申請就學期間服役彈性修業之休學者。")
                .AddSubDefinition(24,DefinitionNodeType.Sub,"I.	出國：留學、遊學、海外志工、移民等而休學。")
                .AddSubDefinition(25,DefinitionNodeType.Sub,"J.	論文撰寫：囿於修業年限而辦理休學撰寫論文。")
                .AddSubDefinition(26,DefinitionNodeType.Sub,"K.	就學環境：學校位置、氣候、設施、校地空間、校內人際關係等因素。")
                .AddSubDefinition(27,DefinitionNodeType.Sub,"L.	家務或家人照顧：處理家務或家人傷病、年邁(幼)需予照顧。")
                .AddSubDefinition(28,DefinitionNodeType.Sub,"M.	考試訓練：準備研究所、公職、就業、證照考試或參加培訓、職業訓練等。")
                .AddSubDefinition(29,DefinitionNodeType.Sub,"N.	其他：非屬上述原因之自請休學者，如所缺學分課程未開課、參與青年教育與就業儲蓄帳戶方案中之「青年體驗學習計畫」等。")
                .AddSubDefinition(30,DefinitionNodeType.Sub,"   (2) 學校勒令休學原因：")
                .AddSubDefinition(31,DefinitionNodeType.Sub,"A.	違反校規：學生行為違反學生獎懲辦法等規定，經學生獎懲委員會或學生事務委員會等會議決議而予休學者。")
                .AddSubDefinition(32,DefinitionNodeType.Sub,"B.	其他：非屬上述原因之學校勒令休學者，如已註冊學生應向學校繳納之學分費逾期未繳清、未辦理選課或選課未符各系(學位學程)規定、請假或缺課超過學校規定等而予休學者。"),
                new OpenDataDefinition().BuildRootNode(33,DefinitionNodeType.Root,"備註：","")
                .AddSubDefinition(34,DefinitionNodeType.Sub,"1.	使用者如欲引用本表數據逕行計算各校各學制休學比率時，若該學制之在學人數甚少或有下列情形，可能造成休學比率失真，應予注意：")
                .AddSelectedSubDefinition("備註：-34",34,DefinitionNodeType.Sub,"  (1)	休學人數無法區分休學時間點，若學生於當年10月15日前辦理休學者，因學生數不包含當年10月15日前之休學生，可能產生休學人數高於在學學生人數的情形。")
                .AddSelectedSubDefinition("備註：-34",35,DefinitionNodeType.Sub,"  (2)	學校部分學制已不招新生，惟仍殘留以前學年休學尚未復學之學生，故可能產生無學生數，卻有休學人數的情況。")
                .AddSubDefinition(35,DefinitionNodeType.Sub,"2.	本表含停辦學校資訊，請逕行下載檔案(如.xlsx/.ods/.csv檔)查詢；本表學校名稱之查詢清單，僅呈現存續學校名稱。"),

                new OpenDataDefinition().BuildRootNode(36,DefinitionNodeType.Root,"資料來源 ：","資料由【教育部高教司大學校院校務資料庫】之「學12.學生休學人數」、【教育部技職司技專校院校務資料庫】之「表4-18 休學人數暨原因資料表」產出，並由【教育部統計處】彙整提供，以每年10月統計前一學年資料為基準。"),
            };

            AddVersion("Current", current109DefinitionList);
        
        }
    }
}