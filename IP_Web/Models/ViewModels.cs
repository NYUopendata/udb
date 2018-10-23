using IP_Web.HtmlHelp;
using IP_Web.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;

namespace IP_Web.Models
{
    public class SiteBase
    {
        public static string HEIP = "高等教育校務資訊整合平台";
        public static string QUERY = "100學年度大學校院一覽表";
    }

    public class BrowseViewModels
    {
        public IQueryable<SYS_DEP_CODE> DISCIPLINE_Model { get; set; }
        public IQueryable<SYS_DEP_CODE> CITY_Model { get; set; }
        public DataTable MsterDataTable { get; set; }
        public DataTable FilterDataTable { get; set; }
        public DataTable SumDataTable { get; set; }
        public Statisticalform Form { get; set; }
        public IQueryable<Table> PagerResult { get; set; }
        public IQueryable<Table> SumResult { get; set; }
        public IQueryable<Table> TotalResult { get; set; }
        public IQueryable<Table> OrginResult { get; set; }
        public IQueryable<Table> Table_Model { get; set; }
        public IQueryable<UniversityClass> Orgin_School_List_Model { get; set; }
        public IQueryable<UniversityClass> Filter_School_List_Model { get; set; }

        //學年Checkbox
        public List<SelectListItem> CheckBoxList_YEAR_Model { get; set; }

        //學期Checkbox
        public List<SelectListItem> CheckBoxList_SEMESTER_Model { get; set; }

        public List<SelectListItem> CheckBoxList_Area_Model { get; set; }
        public List<SelectListItem> CheckBoxList_Kind_Model { get; set; }
        public List<SelectListItem> CheckBoxList_Type_Model { get; set; }
        public List<SelectListItem> CheckBoxList_DepDetName_Model { get; set; }
        public List<SelectListItem> CheckBoxList_School_Model { get; set; }

        //統計處代碼-三分類
        public List<SelectListItem> CheckBoxList_ThreeKind_Model { get; set; }
        public List<SelectListItem> CheckBoxList_dicDiscipline_Model { get; set; }
        public List<SelectListItem> CheckBoxList_ClassName_Model { get; set; }

        //新統計處代碼
        public List<SelectListItem> CheckBoxList_IscedLevel1_Model { get; set; }
        public List<SelectListItem> CheckBoxList_IscedLevel2_Model { get; set; }
        public List<SelectListItem> CheckBoxList_IscedLevel3_Model { get; set; }
        public List<SelectListItem> CheckBoxList_IscedLevel4_Model { get; set; }

        public List<SelectListItem> CheckBoxList_DEP_DET_ID_Model { get; set; }
        public List<SelectListItem> CheckBoxList_Grade_Model { get; set; }
        public List<SelectListItem> CheckBoxList_Nation_Model { get; set; }
        public List<SelectListItem> CheckBoxList_Position_Model { get; set; }
        public List<SelectListItem> CheckBoxList_Rank_Model { get; set; }
        public List<SelectListItem> CheckBoxList_HKNation_Model { get; set; }
        public List<SelectListItem> CheckBoxList_StudyType_Model { get; set; }
        public List<SelectListItem> CheckBoxList_CEFB1_Model { get; set; }
        public List<SelectListItem> CheckBoxList_Race_Model { get; set; }
        public List<SelectListItem> CheckBoxList_StudentStatus_Model { get; set; }
        public List<SelectListItem> CheckBoxList_State_Model { get; set; }
        public List<SelectListItem> CheckBoxList_Degree_Model { get; set; }
        public List<SelectListItem> CheckBoxList_DateType_Model { get; set; }

        //實習場所
        public List<SelectListItem> CheckBoxList_TrainArea_Model { get; set; }

        //證明文件
        public List<SelectListItem> CheckBoxList_Proof_Model { get; set; }

        //性別
        public List<SelectListItem> CheckBoxList_Gender_Model { get; set; }

        //身份類別(是否為原住民)
        public List<SelectListItem> CheckBoxList_IsRace_Model { get; set; }

        //統計處-等級別
        public List<SelectListItem> CheckBoxList_StaticLV_Model { get; set; }

        //統計處-日夜別
        public List<SelectListItem> CheckBoxList_StaticDNS_Model { get; set; }

        //類別("依就學辦法外國學生：Foreign 境外專班外國學生：Aborad 在臺雙聯學制外國學生：Domestic")
        public List<SelectListItem> CheckBoxList_AbroadKind_Model { get; set; }

        //是否有專業證照 checkbox
        public List<SelectListItem> CheckBoxList_License_Model { get; set; }

        //研究類-計畫類型
        public List<SelectListItem> CheckBoxList_Project_Type_Model { get; set; }

        //研究類-論文發表型式
        public List<SelectListItem> CheckBoxList_Publish_Type_Model { get; set; }

        //研究類-是否有審稿制度
        public List<SelectListItem> CheckBoxList_IsExam_Model { get; set; }

        //研究類-是否有ISBN
        public List<SelectListItem> CheckBoxList_ISBN_Model { get; set; }

        //研究類-是否公開發行
        public List<SelectListItem> CheckBoxList_IsPublish_Model { get; set; }

        //研究類-專書類型
        public List<SelectListItem> CheckBoxList_Book_Type_Model { get; set; }

        //研究類-專書使用語言
        public List<SelectListItem> CheckBoxList_Lang_Model { get; set; }

        //研究類-是否為通訊作者
        public List<SelectListItem> CheckBoxList_IsWriter_Model { get; set; }

        //校務類-校區
        public List<SelectListItem> CheckBoxList_Area_Name_Model { get; set; }

        //校務類-建築類別(自有、租賃)
        public List<SelectListItem> CheckBoxList_Building_Type_Model { get; set; }

        //校務類-助學措施
        public List<SelectListItem> CheckBoxList_Measures_Type_Model { get; set; }

        //存放學制的子標題
        public List<SelectListItem> CheckBoxList_UNIVERSITY_TYPE_Model { get; set; }

        //切換彙總 明細
        public bool ShowDetail { get; set; }

        //切換 教師-以學校為單位, 教師-以系所為單位,
        public string Which { get; set; }

        //通用型checkbox
        public List<SelectListItem> CheckBoxList_Filter1_Model { get; set; }

        public List<SelectListItem> CheckBoxList_Filter2_Model { get; set; }
        public List<SelectListItem> CheckBoxList_Filter3_Model { get; set; }
        public List<SelectListItem> CheckBoxList_Filter4_Model { get; set; }
        public List<SelectListItem> CheckBoxList_Filter5_Model { get; set; }
        public List<SelectListItem> CheckBoxList_Filter6_Model { get; set; }

        #region 分類學校清單

        public List<SelectListItem> Check_PubReg_School { get; set; }
        public List<SelectListItem> Check_PriReg_School { get; set; }
        public List<SelectListItem> Check_PubTech_School { get; set; }
        public List<SelectListItem> Check_PriTech_School { get; set; }
        public List<SelectListItem> Check_Rel_School { get; set; }
        public List<SelectListItem> Check_Air_School { get; set; }
        public List<SelectListItem> Check_Mil_School { get; set; }

        #endregion 分類學校清單

        public List<SelectListItem> Check_treekind_list { get; set; }

        #region 分類國別清單

        public List<SelectListItem> Check_State1_Nation { get; set; }
        public List<SelectListItem> Check_State2_Nation { get; set; }
        public List<SelectListItem> Check_State3_Nation { get; set; }
        public List<SelectListItem> Check_State4_Nation { get; set; }
        public List<SelectListItem> Check_State5_Nation { get; set; }
        public List<SelectListItem> Check_State6_Nation { get; set; }
        public List<SelectListItem> Check_State7_Nation { get; set; }
        public List<SelectListItem> Check_State8_Nation { get; set; }
        public List<SelectListItem> Check_State9_Nation { get; set; }

        #endregion 分類國別清單

        #region 分類台灣縣市清單

        public List<SelectListItem> Check_NArea_City { get; set; }
        public List<SelectListItem> Check_MArea_City { get; set; }
        public List<SelectListItem> Check_SArea_City { get; set; }
        public List<SelectListItem> Check_EArea_City { get; set; }
        public List<SelectListItem> Check_OArea_City { get; set; }

        #endregion 分類台灣縣市清單

        public Dictionary<string, string> Area { get; set; }
        public Dictionary<string, List<SYS_DEP_CODE>> dicDiscipline { get; set; }

        #region 記錄 checkbox 的狀態(是否勾選)

        public string[] CheckYEAR { get; set; }
        public string[] CheckSEMESTER { get; set; }
        public string[] CheckKind { get; set; }
        public string[] CheckType { get; set; }
        public string[] CheckSchool { get; set; }
        public string[] CheckThreeKind { get; set; }
        public string[] Checkdic { get; set; }
        public string[] CheckClass { get; set; }
        public string[] CheckDEP_DET_ID { get; set; }
        public string[] CheckGrade { get; set; }
        public string[] CheckNation { get; set; }
        public string[] CheckPosition { get; set; }
        public string[] CheckRank { get; set; }
        public string[] CheckHKNation { get; set; }
        public string[] CheckStudyType { get; set; }
        public string[] CheckCEFB1 { get; set; }
        public string[] CheckRace { get; set; }
        public string[] CheckStudentStatus { get; set; }
        public string[] CheckState { get; set; }
        public string[] CheckDegree { get; set; }
        public string[] CheckDateType { get; set; }
        public string[] CheckTrainArea { get; set; }
        public string[] CheckProof { get; set; }
        public string[] CheckGender { get; set; }
        public string[] CheckIsRace { get; set; }
        public string[] CheckStaticLV { get; set; }
        public string[] CheckStaticDNS { get; set; }
        public string[] CheckAbroadKind { get; set; }
        public string[] CheckLicense { get; set; }
        public string[] CheckProject_Type { get; set; }
        public string[] CheckPublish_Type { get; set; }
        public string[] CheckIsExam { get; set; }
        public string[] CheckBookType { get; set; }
        public string[] CheckLang { get; set; }
        public string[] CheckBuilding_Type { get; set; }
        public string[] CheckMeasures_Type { get; set; }
        public string[] CheckYesNo1 { get; set; }
        public string[] CheckYesNo2 { get; set; }
        public string[] CheckISBN { get; set; }
        public string[] CheckIsPublish { get; set; }
        public string[] CheckIsWriter { get; set; }
        public string[] CheckArea_Name { get; set; }
        public string[] CheckFilter1 { get; set; }
        public string[] CheckFilter2 { get; set; }
        public string[] CheckFilter3 { get; set; }
        public string[] CheckFilter4 { get; set; }
        public string[] CheckFilter5 { get; set; }
        public string[] CheckFilter6 { get; set; }

        #endregion 記錄 checkbox 的狀態(是否勾選)

        //表冊中文名
        public string TableChgName { get; set; }

        //表冊英文名
        public string TableEngName { get; set; }

        public bool TopSchoolClass { get; set; }

        public BrowseViewModels()
        {
            Area = new Dictionary<string, string>();
            Area.Add("N", "北部");
            Area.Add("M", "中部");
            Area.Add("S", "南部");
            Area.Add("E", "東部");
            Area.Add("O", "離島");
        }
    }

    public class StatisticsViewModels
    {
        public IQueryable<Statistics> Statistic_Model { get; set; }
    }

    public class Area
    {
        public string AREA_NAME { get; set; }
        public string ADDRESS { get; set; }
        public string U_PHONE { get; set; }
    }

    public class QueryResultViewModels
    {
        public List<Area> lstArea { get; set; }
        public int ColListCount = 0;
        public IQueryable<College_Management_Teacher> ColList { get; set; }
        public IQueryable<College_Management_Teacher> DepList { get; set; }
        public IQueryable<University_Management_Teacher> ManagerList { get; set; }
        public IQueryable<UniversityClass> Department { get; set; }
        public IQueryable<University_Management_Teacher> TotalTeacherList { get; set; }
        public IQueryable<University_Management_Teacher> PageTeacherList { get; set; }
        public IQueryable<EducationalSystem> EducationalSystem { get; set; }

        public QueryResultViewModels()
        {
        }
    }

    public class SimpleQueryViewModels
    {
        public Dictionary<string, Univerty> TestResult;
        public bool IsAdd { get; set; }
        public bool HasErrors { get; set; }
        public string Queryitem { get; set; }
        public string Keyword { get; set; }
        public int Count { get; set; }
        public string Result { get; set; }
        public List<string> lstCondition { get; set; }
        public Dictionary<string, string> QueryitemList { get; set; }
        public IQueryable<UniversityClass> PageResult { get; set; }
        public IQueryable<UniversityClass> TotalResult { get; set; }

        public SimpleQueryViewModels()
        {
            lstCondition = new List<string>();
            QueryitemList = new Dictionary<string, string>();
            TestResult = new Dictionary<string, Univerty>();
        }
    }

    public class IndexViewModel
    {
        public string ddlAreaId { get; set; }

        public List<SelectListItem> AreaValue { get; set; }

        public string ddlCityId { get; set; }

        public List<SelectListItem> CityValue { get; set; }

        public string BuildTypeid { get; set; }

        public SelectList BuildType { get; set; }

        public string UnivertyTypeid { get; set; }

        public SelectList UnivertyType { get; set; }

        public string DISCIPLINE_ID { get; set; }

        public List<SelectListItem> DISCIPLINE { get; set; }

        public string CLASSNAME_ID { get; set; }

        public List<SelectListItem> CLASSNAME { get; set; }

        public string Uniname { get; set; }

        public string Colname { get; set; }

        public string Depname { get; set; }

        public string Levelid { get; set; }

        public SelectList Level { get; set; }

        public IQueryable<CollegeClass> UniResult { get; set; }

        public IQueryable<CollegeClass> TotalUniResult { get; set; }

        public int ResultCount;

        public List<string> Condition;

        public IndexViewModel()
        {
            Condition = new List<string>();
        }
    }

    //教師查詢專用
    public class TeacherQueryViewModels
    {
        //public Dictionary<string, Univerty> TestResult;
        //public bool IsAdd { get; set; }
        //public bool HasErrors { get; set; }
        //public string Queryitem { get; set; }
        //public string Keyword { get; set; }
        //public int Count { get; set; }
        //public string Result { get; set; }
        //public List<string> lstCondition { get; set; }
        //public Dictionary<string, string> QueryitemList { get; set; }
        public IQueryable<TeacherQuery> OrginResult { get; set; }

        public IQueryable<TeacherQuery> PageResult { get; set; }
        public IQueryable<TeacherQuery> TotalResult { get; set; }

        public TeacherQueryViewModels()
        {
            //lstCondition = new List<string>();
            //QueryitemList = new Dictionary<string, string>();
            //TestResult = new Dictionary<string, Univerty>();
        }
    }

    //圖表專用
    public class ChartQueryViewModels : BrowseViewModels
    {
        //顯示 RadioBox
        public bool ShowSemester { get; set; }

        //存放要顯示的checkboxlist
        public List<string> CheckBoxMenu { get; set; }

        //顯示 年度/學年度 CheckBox的標題
        public string CheckBoxYearTitle { get; set; }

        //記錄現正處理的tabMenu(用於處理各個tab下的checkbox)
        public string WhichTabMenu { get; set; }

        //勾選最新一期的RadioBox
        public string RadioYear { get; set; }

        public string RadioSemester { get; set; }

        public string LineChartTitle { get; set; }
        public string BarPieChartTitle { get; set; }

        //判斷是否空圖
        public bool SeriesIsEmpty { get; set; }

        //用於圖表顯示 學年度/學期 的欄位名
        public string YearSemester { get; set; }

        //用於圖表欄位的加總
        public string Sum1 { get; set; }

        public string Sum2 { get; set; }
        public string Sum3 { get; set; }

        //表格說明
        public List<string> TableDefine { get; set; }

        //圖表說明
        public List<string> TableDefineForLineChart { get; set; }

        public List<string> TableDefineForBarChart { get; set; }
        public List<string> TableDefineForPieChart { get; set; }
        public List<string> TableDefineForCombineChart { get; set; }

        public IQueryable<ChartOutputFormat> OrginResult { get; set; }

        //存放圖表原始數據(經四捨五入)
        public IQueryable<ChartOutputFormat> OrginResultForChart { get; set; }

        //存放統計表的數據
        public IQueryable<ChartOutputFormat> PagerResult { get; set; }

        public IQueryable<ChartOutputFormat> TotalResult { get; set; }
        public IQueryable<ChartOutputFormat> TotalResult_Round1 { get; set; }

        public IQueryable<ChartOutputFormat> TempFilterOrginResult { get; set; }

        public ChartQueryViewModels()
        {
        }
    }

    public class DownloadViewModels
    {
        public string PathName { get; set; }
    }

    public class BrowseDataViewModels
    {
        public string AreaName { get; set; }
        public IQueryable<UniversityClass> UniResult { get; set; }
        public IQueryable<UniversityClass> TotalUniResult { get; set; }
        public List<UniversityClass> UniResults { get; set; }
        public List<UniversityClass> TotalUniResults { get; set; }
        public string CITY_ID { get; set; }
        public string CLASS_ID { get; set; }
        public string CLASS_NAME { get; set; }
        public string DISCIPLINE_ID { get; set; }
        public string DISCIPLINE_NAME { get; set; }
    }

    public class MapModel
    {
        public IQueryable<Map> MapList { get; set; }
        public IQueryable<City> CityList { get; set; }
        public IQueryable<UniversityType> UniversityType { get; set; }
    }

    public class Index
    {
        public IEnumerable<RssFeedItemModel> Notice { get; set; }
        public IEnumerable<RssFeedItemModel> EduPosts { get; set; }
        public List<SYS_DEP_CODE> Discipline { get; set; }
        public List<SYS_DEP_CODE> Area { get; set; }

        public List<StatisticsTable> Normal { get; set; }
        public List<StatisticsTable> Tech { get; set; }
        public List<StatisticsTable> Total { get; set; }
    }

    public class ContactUs
    {
        public string Name { get; set; }
        public string JobTitle { get; set; }

        //[Required, ValidateEmail(ErrorMessage = "電子郵件格式錯誤")]
        public string Email { get; set; }

        public string Subject { get; set; }
        public string Message { get; set; }
        public string FileName { get; set; }
        public string Account { get; set; }
        public string PassWord { get; set; }
    }

    public interface IEmailNotification
    {
        string To { get; }
        string Subject { get; }
        string Body { get; }
        string FileDownloadBody { get; }
        string ContactBody { get; }
        string Email { get; }
        ContactUs _view { get; set; }
    }

    public interface INotificationService
    {
        void Notify();

        string Send(string Type);
    }

    public class EmailNotification : IEmailNotification
    {
        public ContactUs _view { get; set; }

        public EmailNotification(ContactUs view)
        {
            _view = view;
        }

        public string To
        {
            get { return ConfigurationManager.AppSettings["ContactFormTo"]; }
        }

        public string Subject
        {
            get { return _view.Subject; }
        }

        public string Body
        {
            get
            {
                return string.Format(@"<html>
<head>
    <title>高等教育校務資訊整合平台</title>
</head>
<body>
    <p>{1} {2}您好：</p>
    <p style={0}margin-left:40px{0} >您的「高等教育校務資訊整合平台」之登入帳號已建立完成，</p>
<p>請依下方資訊登入整合平台，(<a href={0}https://heip.moe.edu.tw/{0} target={0}_blank{0}>https://heip.moe.edu.tw/</a>，本網站僅供教育部網域使用)並完成「密碼修改作業」</p>
<p>，即可使用整合平台各類資訊。謝謝。</p>
<br/>
<p>1.您的帳號: {3}</p>
<p>2.您的公務信箱: {4}</p>
<p>3.您的密碼: {5}</p>
<li>4.敬請配合遵守以下規範：</li>
<p style={0}margin-left:10px;text-indent:-25px;{0}>(1)	請申請者於登入前先行更改登入密碼（請以「英數」至少8碼為設定）後，方可使用本平台。</p>
<p style={0}margin-left:10px;text-indent:-25px;{0}>(2)	本帳號因公務而設立，僅提供申請人本人使用，請配合遵守「台灣學術網路管理規範」，勿將帳號借予他人使用、或是有任何營利之行為，如經查覺有借用情形，即停止該帳號使用權，本小組將不予提供原帳號申請人再行申請使用。</p>
<p style={0}margin-left:10px;text-indent:-25px;{0}>(3)  帳號使用期限：教育部各司處編制內人員至離職生效日止；借調、臨時人員等至聘約期限屆滿日止。</p>
<p style={0}margin-left:10px;text-indent:-25px;{0}>(4)	本整合平台資訊僅供教育部內部單位使用，爰僅受理具備教育部公務信箱者使用；職務調整時煩請知會教育部高教司業務承辦同仁及本作業小組。</p>
<br />
<p style={0}margin-left:60px{0}>敬請　道安</p>
<br />
<p style={0}float:right{0}>高等教育校務資訊整合平台作業小組 敬上</p>
<br />
<br/>
<br />
<table style={0}float:right{0}>
        <tr>
            <td>------------------------------------------------------------------</td>
        </tr>
        <tr>
            <td>高等教育校務資訊整合平台作業小組</td>
        </tr>
        <tr>
            <td>Tel：05-5342601#5375</td>
        </tr>
        <tr>
            <td>E-Mail：heipuser@yuntech.edu.tw</td>
        </tr>
        <tr>
            <td>Add：64002  雲林縣斗六市鎮南里16鄰大學路3段123號</td>
        </tr>
        <tr>
            <td>------------------------------------------------------------------</td>
        </tr>
    </table>
</body>
</html>"
                    , '"', _view.JobTitle, _view.Name, _view.Account
                    , _view.Email, _view.PassWord);
            }
        }

        public string FileDownloadBody
        {
            get
            {
                return string.Format(@"
<html>
<head>
    <title>高等教育校務資訊整合平台</title>
</head>
<body>
    <p>敬啟者　您好：</p>
<p style={0}margin-left:40px{0}>以下為您在「高等教育校務資訊整合平台」下載之「檔案名稱及密碼」，因下載資料係屬不對外公開資訊，煩請使用者妥善運用請勿外洩，謝謝。</p>

<br/>
    <p>1.下載表冊名稱：{1}</p>
    <p>2.下載檔案名稱：{2}</p>
<p>3.壓縮檔之密碼： {3}</p>
<p>4.請務必遵守以下規範：</p>
<p style={0}margin-left:10px;text-indent:-25px;{0}>(1)	請申請人詳閱「教育部本部資訊安全管理規範」（登載於教育部網站<a href={0}http://www.edu.tw{0} target={0}_blank{0}>http://www.edu.tw</a>下方），並於整合平台使用資料時配合遵守相關安全規定。</p>
<p style={0}margin-left:10px;text-indent:-25px;{0}>(2)	請申請者所取得之資料僅為完成委託工作之目的而使用，請勿作其他用途或將任何資料洩漏予其他人員或單位。</p>
<p style={0}margin-left:10px;text-indent:-25px;{0}>(3)	帳號使用期限：教育部各司處編制內人員至離職生效日止；借調、臨時人員等至聘約期限屆滿日止。</p>
<p style={0}margin-left:10px;text-indent:-25px;{0}>(4)	本整合平台資訊僅供教育部內部單位使用，爰僅受理具備教育部公務信箱者使用；職務調整時煩請知會教育部高教司業務承辦同仁及本作業小組。</p>
<br />
<p style={0}margin-left:60px{0}>敬請　道安</p>
<br />
<p style={0}float:right{0}>高等教育校務資訊整合平台作業小組 敬上</p>
<br />
<br/>
<br />
<table style={0}float:right{0}>
        <tr>
            <td>------------------------------------------------------------------</td>
        </tr>
        <tr>
            <td>高等教育校務資訊整合平台作業小組</td>
        </tr>
        <tr>
            <td>Tel：05-5342601#5375</td>
        </tr>
        <tr>
            <td>E-Mail：heipuser@yuntech.edu.tw</td>
        </tr>
        <tr>
            <td>Add：64002  雲林縣斗六市鎮南里16鄰大學路3段123號</td>
        </tr>
        <tr>
            <td>------------------------------------------------------------------</td>
        </tr>
    </table>
</body>
</html>
", '"', _view.Subject, _view.Message, _view.PassWord);
            }
        }

        public string ContactBody { get { return string.Format("{0}", _view.Message); } }

        public string Email
        {
            get { return _view.Email; }
        }

        public string Test
        {
            get { return string.Format(@"", ""); }
        }
    }

    public class NotificationException : Exception
    {
        private string _TestMessage;
        public string TestMessage { get { return _TestMessage; } set { _TestMessage = value; } }

        public NotificationException(string Message)
        {
            _TestMessage = Message;
        }
    }

    public class EmailNotificationService : INotificationService
    {
        private readonly IEmailNotification _emailNotification;

        public EmailNotificationService(IEmailNotification emailNotification)
        {
            _emailNotification = emailNotification;
        }

        public void Notify()
        {
            using (var mail = new MailMessage())
            {
                mail.To.Add(_emailNotification.To);
                mail.From = new MailAddress(_emailNotification.To);
                mail.Subject = _emailNotification.Subject;
                mail.Body = _emailNotification.Body;
                mail.IsBodyHtml = true;

                try
                {
                    SmtpClient smtpClient = new SmtpClient("127.0.0.1", 25);
                    smtpClient.Send(mail);
                }
                catch (SmtpException ex)
                {
                    throw new NotificationException(ex.Message);
                }
            }
        }

        public string Send(string Type)
        {
            using (var mail = new MailMessage())
            {
                string Body = string.Empty;
                try
                {
                    switch (Type)
                    {
                        case "File":
                            Body = _emailNotification.FileDownloadBody;
                            EmailNotificationService.SendTemplatedEmail(_emailNotification.To,
                       _emailNotification.Email, _emailNotification.Subject, Body, _emailNotification);
                            break;

                        case "Reg":
                            Body = _emailNotification.Body;
                            EmailNotificationService.SendTemplatedEmail(_emailNotification.To,
                       _emailNotification.Email, _emailNotification.Subject, Body, _emailNotification);
                            break;

                        case "Contact":
                            Body = _emailNotification.ContactBody;
                            EmailNotificationService.SendTemplatedEmail(_emailNotification.Email,
                       _emailNotification.To, _emailNotification.Subject, Body, _emailNotification);
                            break;
                    }
                }
                catch (SmtpException ex)
                {
                    //throw new NotificationException(ex.Message);
                    return string.Format("{0}{1}{2}", ex.Message, ex.InnerException, ex.StackTrace);
                }
            }
            return "密碼寄出成功";
        }

        public static void SendTemplatedEmail(string from, string to, string subject, string Body, IEmailNotification Data)
        {
            MailMessage mm = new MailMessage(from, to);
            mm.Subject = subject;
            mm.Body = Body;
            if (mm.Body != "")
            {
                mm.IsBodyHtml = true;
                
                SmtpClient smtp = new SmtpClient("127.0.0.1",25);
                smtp.Host = "webmail.yuntech.edu.tw";
                smtp.Credentials = new System.Net.NetworkCredential("heipuser@yuntech.edu.tw", "9yL#2qdi");
                smtp.EnableSsl = false;
                //smtp.DeliveryMethod = SmtpDeliveryMethod.PickupDirectoryFromIis;
                smtp.Send(mm);
            }
        }

        public static string GetEmailBody(string templatePath)
        {
            System.Net.WebClient objWebClient = new System.Net.WebClient();
            byte[] aRequestedHTML = null;
            string strRequestedHTML = null;
            aRequestedHTML = objWebClient.DownloadData(templatePath);
            System.Text.UTF8Encoding objUTF8 = new System.Text.UTF8Encoding();
            strRequestedHTML = objUTF8.GetString(aRequestedHTML);
            return strRequestedHTML;
        }
    }
}