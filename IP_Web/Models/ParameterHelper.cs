using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace IP_Web.Models
{    
    public class ParameterHelper
    {
        public Dictionary<string, string> FormNameList = new Dictionary<string, string>();
        public ParameterHelper()
        {
            InitialFormName();            
        }
        
        private void InitialFormName()
        {
            #region 基本資料類表冊名稱
            FormNameList.Add("CountDepartment", "5.大專校院科系所數統計表");
            #endregion
            #region 學生類表冊名稱            
            FormNameList.Add("Student01-1", "1.正式學籍在學學生人數統計表(3、10月)");
            FormNameList.Add("Student01-1-2", "2.正式學籍在學學生人數統計表-以「學制」統計(3、10月)");
            FormNameList.Add("Student01-1-3", "3.正式學籍在學學生人數統計表-以「系、所」統計(3、10月)");
            FormNameList.Add("Student01-1-4", "4.正式學籍在學學生人數統計表-以「23學門」統計(3、10月)");
            FormNameList.Add("Student01-2", "5.正式學籍在學學生人數明細表(3、10月)");
            FormNameList.Add("Student02-1", "6.轉學生、延畢生、全學年度均於國外之學生人數統計表(3、10月)");
            FormNameList.Add("Student02-2", "7.轉學生、延畢生、全學年度均於國外之學生人數明細表(3、10月)");
            FormNameList.Add("Student03-1", "8.一般修業年限及延修生之學生人數統計表(3、10月)");
            FormNameList.Add("Student03-2", "9.一般修業年限及延修生之學生人數明細表(3、10月)");
            FormNameList.Add("Student04-1", "10.原住民學生人數統計表(10月)");
            FormNameList.Add("Student04-2", "11.原住民學生人數明細表(10月)");
            FormNameList.Add("Student05-1", "12.僑生、港澳生及大陸地區來臺學生人數統計表(3、10月)");
            FormNameList.Add("Student05-2", "13.僑生、港澳生及大陸地區來臺學生人數明細表(3、10月)");
            FormNameList.Add("Student06-1", "14.外國學生人數統計表-以「校」統計(10月)");
            FormNameList.Add("Student06-1-1", "15.外國學生人數統計表-以「洲別、國別」統計(10月)");
            FormNameList.Add("Student06-2", "16.外國學生人數明細表-以「系、所」統計(10月)");
            FormNameList.Add("Student07-1", "17.雙聯學制學生人數統計表-以「校」統計(3、10月)");
            FormNameList.Add("Student07-1-1", "18.雙聯學制學生人數統計表-以「洲別、國別」統計(3、10月)");
            FormNameList.Add("Student07-2", "19.雙聯學制學生人數明細表-以「系、所」統計(3、10月)");
            FormNameList.Add("Student08-1", "20.外國(境外)學生「非學位生」進修、交流統計表-以「校」統計(3、10月)");
            FormNameList.Add("Student08-1-1", "21.外國(境外)學生「非學位生」進修、交流統計表-以「洲別、國別」統計(3、10月)");
            FormNameList.Add("Student08-2", "22.外國(境外)學生「非學位生」進修、交流明細表-以「系、所」統計(3、10月)");
            FormNameList.Add("Student09-1", "23.本國學生出國進修、交流統計表-以「校」統計(3、10月)");
            FormNameList.Add("Student09-1-1", "24.本國學生出國進修、交流統計表-以「洲別、國別」統計(3、10月)");
            FormNameList.Add("Student09-2", "25.本國學生出國進修、交流明細表(3、10月)");
            FormNameList.Add("Student10-1", "26.校際選課、輔系、雙主修、學分學程人次統計表-以「校」統計(3、10月)");
            FormNameList.Add("Student10-2", "27.校際選課、輔系、雙主修、學分學程人次明細表(3、10月)");
            FormNameList.Add("Student11-1", "28.實習學生人數及時數統計表 (10月)");
            FormNameList.Add("Student11-2", "29.實習學生人數及時數明細表(10月)");
            FormNameList.Add("Student12-1", "30.學生休學人數統計表 (3、10月)");
            FormNameList.Add("Student12-2", "31.學生休學人數明細表(3、10月)");
            FormNameList.Add("Student13-1", "32.學生退學人數統計表 (3、10月)");
            FormNameList.Add("Student13-2", "33.學生退學人數明細表(3、10月)");
            FormNameList.Add("Student13-3", "34.在學生、休、退學學生統計表(3、10月)");
            FormNameList.Add("Student14-1", "35.年齡別學生人數統計表(10月)");
            FormNameList.Add("Student14-2", "36.年齡別學生人數明細表(10月)");
            FormNameList.Add("Student15-1", "37.學生通過公職考試情形統計表(10月)");
            FormNameList.Add("Student15-2", "38.學生通過公職考試情形明細表(10月)");
            FormNameList.Add("Student16-1", "39.學生通過證照情形統計表(10月)");
            FormNameList.Add("Student16-2", "40.學生通過證照情形明細表(10月)");
            FormNameList.Add("Student17-0-1", "41.學生通過英語類語文證照成效統計表-達CEF B1等級之人次(10月)");
            FormNameList.Add("Student17-0-2", "42.學生通過英語類語文證照成效統計表-考試情形(10月)");
            FormNameList.Add("Student17-1", "43.學生通過英語類語文證照成效統計表(10月)");
            FormNameList.Add("Student17-2", "44.學生通過英語類語文證照成效明細表(10月)");
            FormNameList.Add("Student18-1", "45.學生通過非英語類語文證照成效統計表 (10月)");
            FormNameList.Add("Student18-2", "46.學生通過非英語類語文證照成效明細表(10月)");
            FormNameList.Add("StudentContest01-2", "47.學生參與競賽、論文出版等成效明細表(10月)");
            FormNameList.Add("Student19-1", "48.畢業生人數統計表 (10月)");
            FormNameList.Add("Student19-2-1", "49.畢業生人數明細表(10月)");
            //FormNameList.Add("Student19-2-2", "49.畢業原住民及僑生人數明細表(10月)");
            //FormNameList.Add("Student19-2-3", "50.畢業外國學生人數明細表(10月)");
            FormNameList.Add("Student20-1", "50.大專校院學生輔導情形統計表 (3、10月)");
            FormNameList.Add("Student21-0", "51.日間學制學士班(含副學士)一年級入學新生來源統計表(10月)");
            FormNameList.Add("Student21-1", "52.日間學制學士班(含副學士)一年級入學新生來源明細表(10月)");
            FormNameList.Add("Student22-1-1", "53.博士畢業滿1年學生工作情形統計表(10月)");
            FormNameList.Add("Student22-2-1", "54.博士畢業滿1年學生工作情形明細表(10月)");
            //FormNameList.Add("Student22-1-2", "54.學校「博士畢業滿1年學生」自行創業、軍職義務役及待業統計表(10月)");
            //FormNameList.Add("Student22-2-2", "55.學校「博士畢業滿1年學生」自行創業、軍職義務役及待業明細表(10月)");
            FormNameList.Add("Student22-3-0", "55.「應屆」博士畢業生工作情形統計表(10月)");
            FormNameList.Add("Student22-3", "56.「應屆」博士畢業生工作情形明細表(10月)");

            FormNameList.Add("Student53", "58.博士畢業生畢業於23學門之統計表-以「校」統計(10月)");
            
            FormNameList.Add("Student61", "61.日間學制學士班(含副學士)學生延長修業年限統計表-以「校」統計(3、10月)");
            FormNameList.Add("Student62", "62.日間學制學士班(含副學士)學生延長修業年限統計表-以「系、學制別」統計(3、10月)");
            FormNameList.Add("Student63", "63.日間學制學士班(含副學士)學生延長修業年限明細表 (3、10月)");
            FormNameList.Add("StudentSchoolEngAbility01-1", "64.日間學士班(含副學士)畢業生通過全校性英語能力統計表(10月)");
            FormNameList.Add("StudentSchoolEngAbility01-2", "65.日間學士班(含副學士)畢業生通過全校性英語能力明細表(10月)");
            FormNameList.Add("StudentDepartmentEngAbility01-1", "66.日間學士班(含副學士)畢業生通過各系(學位學程)英語能力統計表(10月)");
            FormNameList.Add("StudentDepartmentEngAbility01-2", "67.日間學士班(含副學士)畢業生通過各系(學位學程)英語能力明細表(10月)");

            FormNameList.Add("Student48", "A.各校核定招生名額總量內新生註冊率統計表(統計處公布版) (10月)");
            FormNameList.Add("Student48-1-1", "B.各學制核定招生名額總量內新生註冊率統計表(統計處公布版) (10月)");
            FormNameList.Add("Student48-0", "C.系、所、學位學程核定招生名額總量內新生註冊率統計表(統計處公布版)(10月)");
            FormNameList.Add("Student48-1-2", "D.大學校院核定招生名額「總量內新生註冊率」明細表(10月)");
            FormNameList.Add("Student57-0", "E.碩士(含碩士在職)班、博士班總量內核定招生情形調查-實際註冊人數表(10月)");
            FormNameList.Add("Student58", "F.碩士(含碩士在職)班、博士班總量內核定招生情形調查表-以「校」統計(10月)");
            FormNameList.Add("Student59", "G.碩士(含碩士在職)班、博士班總量內核定招生情形調查表-以「學制」統計(10月)");
            FormNameList.Add("Student57", "H.碩士(含碩士在職)班、博士班總量內核定招生情形調查明細表(10月)");
            #endregion
            #region 教職類表冊名稱            
            FormNameList.Add("Teacher03-0", "3.專、兼任教師類別統計表-以「校」統計(3月、10月)");
            FormNameList.Add("Teacher03-1", "4.「聘書職級」之專、兼任教師表-以「校」統計(3月、10月)");
            FormNameList.Add("Teacher04-1", "5.「聘書職級」專、兼任教師表-以「系、所」統計(3月、10月)");
            FormNameList.Add("Teacher04-2", "6.「聘書職級及部頒教師證書」之專、兼任教師表-以「校」統計(3月、10月)");
            FormNameList.Add("Teacher04-3", "7.「聘書職級及部頒教師證書」之任教中專、兼任教師表-以「校」統計(3月、10月)");
            FormNameList.Add("Teacher18", "8.「聘書職級」之教師授課時數明細表(3月、10月)");
            FormNameList.Add("Teacher19", "9.「聘書職級」之專任講師以上教師之任職狀態統計表(3月、10月)");
            FormNameList.Add("Teacher20", "10.「聘書職級」之專任講師以上之教師借調狀態統計表(3月、10月)");
            FormNameList.Add("Teacher01_3-1", "12.專任教師數-按單齡資料分布-以「學校類別」統計(10月)");
            FormNameList.Add("Teacher01_3-2", "13.專任教師數-按單齡資料分布-以「學門」統計(10月)");
            FormNameList.Add("Teacher08-1", "18.聘任「第1次擔任專任助理教授」之明細表-以「校」統計(10月)");
            FormNameList.Add("Teacher05-1", "19.初次任職學校專任助理教授並支領彈性薪資人數表(3、10月)");
            FormNameList.Add("TeacherEng", "20.全校英語授課教師人數表(3、10月)");
            FormNameList.Add("TeacherPartStatus01-1", "A.兼任教師聘任情形統計表(3、10月)");
            FormNameList.Add("TeacherPartStatus01-2", "B.兼任教師聘任情形統計表(3、10月)");
            FormNameList.Add("TeacherPartUnemploy01-1", "21.兼任教師不予再聘人數統計表(3、10月)");
            FormNameList.Add("TeacherPartUnemploy01-2", "22.兼任教師不予再聘理由統計表(3、10月)");
            FormNameList.Add("Teacher06-1", "23.職技人員統計表(10月)");
            FormNameList.Add("Teacher06-2", "24.職技人員明細表(10月)");
            FormNameList.Add("Teacher10-2", "25.輔導人員統計表(3、10月)");
            FormNameList.Add("Teacher11-1", "26.專任研究人員及博士後研究人員統計表(3、10月)");
            FormNameList.Add("Teacher11-2", "27.專任研究人員及博士後研究人員明細表(3、10月)");
            #endregion
            #region 研究類表冊名稱
            FormNameList.Add("Research02-1", "1.專任教師獲頒榮譽獎項統計表(3月)");
            FormNameList.Add("Research03-1", "2.專任教師獲Fellow會士、院士榮譽獎項統計表(3月)");
            FormNameList.Add("Research03-2", "3.專任教師獲Fellow會士、院士榮譽獎項明細表(3月)");
            FormNameList.Add("Research04-1", "4.學校承接學術研究計畫成效統計表(3月)");
            FormNameList.Add("Research04-2", "5.學校承接學術研究計畫成效明細表(3月)");
            //FormNameList.Add("Research04-0", "6.專任教師承接學術研究計畫成效統計表-以「校」統計(3月)");
            FormNameList.Add("Research05-0-1", "6.學校辦理國際及兩岸學術研討會統計表-以「校」統計(10月)");
            FormNameList.Add("Research05-0-2", "7.學校辦理國際及兩岸學術研討會統計表-以「洲別、國別」統計");
            //FormNameList.Add("Research05-1", "9.學校辦理國際及兩岸學術研討會統計表-以地區統計(10月)");
            FormNameList.Add("Research05-2", "8.學校辦理國際及兩岸學術研討會明細表(10月)");
            FormNameList.Add("Research06-0-1", "9.學校辦理國際及兩岸學術交流活動統計表-以「校」統計(10月)");
            FormNameList.Add("Research06-0-2", "10.學校辦理國際及兩岸學術交流活動統計表-以「洲別、國別」統計(10月)");
            //FormNameList.Add("Research06-1", "13.學校辦理國際及兩岸學術交流活動統計表-以「地區」統計(10月)");
            FormNameList.Add("Research07-1", "11.學校承接產學計畫經費統計表(3月)");
            FormNameList.Add("Research08-1", "12.學校承接產學計畫案件數表(3月)");
            FormNameList.Add("Research09-1", "13.學校產學合作單位統計表(3月)");
            FormNameList.Add("Research10-1", "14.專利、新品種、授權件數表(3月)");
            FormNameList.Add("Research11-1", "15.各種智慧財產權衍生運用總金額表(3月)");
            FormNameList.Add("Research13-1", "16.擔任產學合作計畫／委訓計畫主持人數統計表(3月)");
            FormNameList.Add("Research14-1", "17.專任教師發表專業學術期刊或學報論文統計表(3月)");
            FormNameList.Add("Research14-2", "18.專任教師發表專業學術期刊或學報論文明細表(3月)");
            FormNameList.Add("Research15-1", "19.專任教師發表研討會論文統計表(3月)");
            FormNameList.Add("Research15-2", "20.專任教師發表研討會論文明細表(3月)");
            FormNameList.Add("Research16-1", "21.專任教師發表專書(含創作作品集)資料統計表");
            FormNameList.Add("Research16-2", "22.專任教師發表專書(含創作作品集)資料明細表(3月)");
            FormNameList.Add("Research17-0-1", "23.專任教師展演活動統計表-以「校」統計(3月)");
            FormNameList.Add("Research17-0-2", "24.專任教師展演活動統計表-以「洲別、國別」統計(3月)");
            FormNameList.Add("Research17-2", "25.專任教師展演活動明細表(3月)");
            FormNameList.Add("Research31-1", "26.推動創新育成及技術移轉績效統計表(3月)");
            FormNameList.Add("Research31-2", "A.推動創新育成及技術移轉績效明細表(3月)");
            FormNameList.Add("Research32-1", "27.學校師生創新創業明細表(3月)");
            FormNameList.Add("Research33-1", "28.學校衍生企業明細表(3月)");

            FormNameList.Add("Research12-1", "19.新創公司數統計表(僅收錄100-102年度)(3月)");
            //FormNameList.Add("Research17-1", "29.專任教師展演活動統計表-以「地區」統計(3月)");            

            #endregion
            #region 校務類表冊名稱
            //FormNameList.Add("SchoolStuff01-1", "1.校舍建築物面積統計表(3月)");
            FormNameList.Add("SchoolStuff01-2", "1.校舍建築物面積統計表(3月)");
            FormNameList.Add("SchoolStuff02-1", "2.校地校舍面積統計表(10月)");
            //FormNameList.Add("SchoolStuff02-2", "2-2.校地校舍面積明細表(10月)");
            FormNameList.Add("SchoolStuff03-1", "3.學校自有學生宿舍統計表(10月)");
            FormNameList.Add("SchoolStuff03-2", "4.學校自有學生宿舍明細表(10月)");
            FormNameList.Add("SchoolStuff04-1", "5.學校租用學生宿舍統計表(10月)");
            //FormNameList.Add("SchoolStuff04-2", "4-2.學校租用學生宿舍明細表(10月)");
            FormNameList.Add("SchoolStuff05-1", "6.學校學生住宿狀況統計表(10月)");
            //FormNameList.Add("SchoolStuff05-2", "5-2.學校學生住宿狀況明細表(10月)");
            FormNameList.Add("SchoolStuff06-1", "7.學校圖書收藏冊數、非書資料及現期書報統計表(10月)");
            FormNameList.Add("SchoolStuff06-2", "8.學校圖書收藏冊數、非書資料及現期書報明細表(10月)");
            FormNameList.Add("SchoolStuff07-1", "9.圖書館服務及館際合作情形統計表(10月)");
            FormNameList.Add("SchoolStuff08-1", "10.就學優待減免學雜費補助統計(含軍公教及原住民籍)(10月)");

            FormNameList.Add("SchoolStuff08-FULL", "就學優待減免學雜費補助統計表");

            FormNameList.Add("SchoolStuff09-1", "11.就學優待減免學雜費補助統計表(身心障礙)(10月)");
            FormNameList.Add("SchoolStuff10-1", "12.就學優待減免學雜費補助統計表(低收入、中低收入、特殊境遇)(10月)");
            //FormNameList.Add("SchoolStuff11-0", "14.弱勢學生助學金之實際補助統計表-以「校」統計(10月)");
            FormNameList.Add("SchoolStuff11-1", "13.補助弱勢學生助學金及人數統計表(10月)");
            FormNameList.Add("SchoolStuff11-1-1", "14.弱勢學生助學計畫之其他助學措施人次統計表-以「人次、總經費」統計(10月)");
            FormNameList.Add("SchoolStuff11-1-2", "15.大專校院弱勢學生助學計畫之其他助學措施經費統計表-以「人次、經費來源」統計(10月)");
            //FormNameList.Add("SchoolStuff11-2", "18.配合大專校院弱勢學生助學計畫之其他助學措施統計表(10月)");
            FormNameList.Add("SchoolStuff12-1", "16.學校辦理推廣教育服務資料統計表(10月)");
            FormNameList.Add("SchoolStuffEngCourse01-1", "17.開設全外語授課之院、系所、學位學程統計表(10月)");
            FormNameList.Add("SchoolStuffCourseCredits01-1", "18.系所專業必、選修實際開設學分數統計表(3月、10月)");
            FormNameList.Add("SchoolStuffGraduateCreditStructure01-1", "19.畢業學分結構表(10月)");
            FormNameList.Add("SchoolStuffAssistantFund01-1", "A.學生兼任助理人數及經費統計表(10月)");
            FormNameList.Add("SchoolStuffAssistantFundSource01-1", "B.勞僱型兼任助理之雇主負擔經費來源表(10月)");
            FormNameList.Add("SchoolStuffStipendImplementationEffect01-1", "C.學校執行「工讀及生活」助學金情形(10月)");
            FormNameList.Add("SchoolStuffAvgMonthlyExpensesOfAssistant01-1", "D.兼任助理平均每月支給金額人數統計表(10月)");
            FormNameList.Add("SchoolStuffMonthlyOfQuotasForSpecialPersonnel01-1", "E.學校「每月」身心障礙進用員額暨繳交代金統計表(10月)");
            #endregion
            #region 財務類表冊名稱
            FormNameList.Add("Finance20", "教育經費收支預、決算統計表");
            FormNameList.Add("Finance01-1", "1.公立大專校院教育經費「收支預算」統計表-以「年度」統計(3月)");
            //FormNameList.Add("Finance01-2", "2.私立大專校院教育經費收支預、決算統計表(12月)");
            FormNameList.Add("Finance02-1", "2.公立大專校院教育經費「收支決算」統計表-以「年度」統計(3月)");
            //FormNameList.Add("Finance02-2", "4.私立大專校院收入經費預、決算表(12月)");
            FormNameList.Add("Finance03-1", "3.私立大專校院教育經費「收支預算」統計表-以「學年度」統計 (12月)");
            //FormNameList.Add("Finance03-2", "6.私立大專校院支出經費預、決算表(12月)");
            FormNameList.Add("Finance04-1", "4.私立大專校院教育經費「收支決算」統計表-以「學年度」統計(12月)");
            //FormNameList.Add("Finance04-2", "8.私立大專校院扣除折舊、折耗、攤銷之支出預、決算表(12月)");
            #endregion
            #region 綜合類表冊名稱
            FormNameList.Add("Composite01-1", "1.各校大專校院學士班入學新生占正式學籍學士班在學學生人數比率");
            FormNameList.Add("Composite02-1", "2.各校正式學籍在學學生平均圖書收藏冊數");
            FormNameList.Add("Composite03-1", "3.各校大專校院延畢學生占正式學籍在學學生人數比率");
            FormNameList.Add("Composite04-1", "4.各校大專校院延修學生占正式學籍在學學生人數比率");
            #endregion

            #region 用於excel匯出sheetName            
            FormNameList.Add("Student", "學生類");
            FormNameList.Add("Teacher", "教職類");
            FormNameList.Add("Research", "研究類");
            FormNameList.Add("SchoolStuff", "校務類");
            FormNameList.Add("Finance", "財務類");
            FormNameList.Add("Composite", "綜合類");
            #endregion

        }

        public string ReturnFormName(string key)
        {
            return FormNameList[key];
        }

        private static ParameterHelper _ParameterHelper;
        public static ParameterHelper Parameters
        {
            get
            {
                if (_ParameterHelper == null)
                {
                    _ParameterHelper = new ParameterHelper();
                }
                return _ParameterHelper;
            }
        }
    }
}