using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WijmoMvcQuery.Models
{
    public abstract class BaseTable
    {
        [StringLength(1, MinimumLength = 1)]
        [Display(Name = "資料狀態")]
        //[RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed")]
        [ScaffoldColumn(false)]
        public string ACTIVE { get; set; }

        [StringLength(19, MinimumLength = 19)]
        [Display(Name = "最後修改日期")]
        [ScaffoldColumn(false)]
        public string TRX_DATE { get; set; }

        [StringLength(12, MinimumLength = 12)]
        [Display(Name = "最後修改人員")]
        //[RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed")]
        [ScaffoldColumn(false)]
        public string TRX_USER_KEY { get; set; }

        [Display(Name = "最後修改人員次數")]
        //[RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed")]
        [ScaffoldColumn(false)]
        public int TRX_USER_SERIAL_KEY { get; set; }
    }

    #region 系統

    /// <summary>
    /// 序號
    /// </summary>
    public class SYS_SEQ
    {
        [Key]
        public string ID { get; set; }

        public string DESCRIPTION { get; set; }
        public long NOW_VALUE { get; set; }
        public int START_VAL { get; set; }
        public long MAX_VAL { get; set; }
        public int ID_LEN { get; set; }
    }

    /// <summary>
    /// 公告
    /// </summary>
    public class SYS_B_NOTICE : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        //[RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string NOTICE_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int NOTICE_SERIAL_KEY { get; set; }

        [Required]
        [Display(Name = "網站呈現")]
        //[RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string WEB_SITE { get; set; }

        [Required]
        [Display(Name = "公告標題")]
        //[RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string NOTICE_TITLE { get; set; }

        [Required]
        [Display(Name = "抬頭")]
        public string CONTENT_TITLE { get; set; }

        [Required]
        [Display(Name = "內容")]
        public string NOTICE_CONTENT { get; set; }

        [Required]
        [Display(Name = "公告分類")]
        public string NOTICE_GROUP { get; set; }

        [Display(Name = "末啟詞")]
        public string REGARDS { get; set; }

        [Display(Name = "單位")]
        //[RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string UNIT { get; set; }
    }

    /// <summary>
    /// 下拉式清單項目
    /// </summary>
    public class SSYS_COMBOBOX_LIST : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string COMBOBOX_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int COMBOBOX_SERIAL_KEY { get; set; }

        [Required]
        [Display(Name = "清單分類項目代碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string DATA_TYPE { get; set; }

        [Required]
        [Display(Name = "清單項目代碼")]
        public string DATA_ID { get; set; }

        [Required]
        [Display(Name = "清單項目名稱")]
        public string DATA_NAME { get; set; }

        [Required]
        [Display(Name = "排列順序")]
        public int SORTING_CODE { get; set; }

        [Display(Name = "預設值")]
        public string DEFAULT_VALUE { get; set; }

        [Display(Name = "保留欄位")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string RESERVE { get; set; }
    }

    /// <summary>
    /// 統計處學門學類分類
    /// </summary>
    public class SYS_DEP_CODE : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string DEP_CODE_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int DEP_CODE_SERIAL_KEY { get; set; }

        [Display(Name = "領域代碼")]
        public string AREA_ID { get; set; }

        [Display(Name = "領域名稱")]
        public string AREA_NAME { get; set; }

        [Display(Name = "學門代碼")]
        public string DISCIPLINE_ID { get; set; }

        [Display(Name = "學門名稱")]
        public string DISCIPLINE_NAME { get; set; }

        [Display(Name = "學類代碼")]
        public string CLASS_ID { get; set; }

        [Display(Name = "學類名稱")]
        public string CLASS_NAME { get; set; }

        [Display(Name = "說明")]
        public string COMMENT { get; set; }
    }

    /// <summary>
    /// 統計處新學門學類分類
    /// </summary>
    public class STAT_ISCED : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public int RPT_SEQ { get; set; }

        [Display(Name = "修改次數")]
        public int ISCED_F_SERIAL_KEY { get; set; }

        [Display(Name = "單位代碼層級")]
        public string ISCED_LEVEL { get; set; }

        [Display(Name = "單位代碼")]
        public string ISCED_ID { get; set; }

        [Display(Name = "單位代碼名稱")]
        public string CHT_NAME { get; set; }
                
        [Display(Name = "說明")]
        public string COMMENT { get; set; }
    }

    /// <summary>
    /// 學制明細表
    /// </summary>
    public class SYS_SYSTEM_DET : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string SYSTEM_DET_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int SYSTEM_DET_SERIAL_KEY { get; set; }

        [Display(Name = "學制代碼")]
        public string SCHOOL_SYSTEM { get; set; }

        [Display(Name = "學制名稱")]
        public string SYSTEM_NAME { get; set; }

        [Display(Name = "日夜間")]
        public string SYSTEM_TYPE { get; set; }

        [Display(Name = "學位代碼")]
        public string DATA_ID { get; set; }

        [Display(Name = "排序")]
        public string SORTING { get; set; }
    }

    /// <summary>
    /// 一覽表學制整合
    /// </summary>
    public class SYS_QUERY_EDU_SYSTEM
    {
        [Key]
        [Display(Name = "識別碼")]
        public string EDU_SYSTEM_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int EDU_SYSTEM_SERIAL_KEY { get; set; }

        [Display(Name = "一覽表學制名稱")]
        public string QUERY_EDU_SYSTEM { get; set; }

        [Display(Name = "一覽表學制名稱")]
        public string QUERY_EDU_SYSTEM_NAME { get; set; }

        [Display(Name = "學制代碼")]
        public string BASIC_EDU_SYSTEM { get; set; }

        [Display(Name = "排序")]
        public string SORING_CODE { get; set; }

        [Display(Name = "學位")]
        public string LEVEL { get; set; }
    }

    public class SYS_DOWNLOAD_LOG
    {
        [Key]
        public string DOWNLOAD_LOG_KEY { get; set; }

        public int DOWNLOAD_LOG_SERIAL_KEY { get; set; }
        public string USER_ID { get; set; }
        public string IP_ADR { get; set; }
        public string RPT_NAME { get; set; }
        public string ACTIVE { get; set; }
        public string TRX_DATE { get; set; }
        public string TRX_USER_KEY { get; set; }
        public int TRX_USER_SERIAL_KEY { get; set; }
    }

    public class SYS_DOWNLOAD_DETAIL_LOG
    {
        [Key]
        public string DETAIL_LOG_KEY { get; set; }

        public int DETAIL_LOG_SERIAL_KEY { get; set; }
        public string IP_ADR { get; set; }
        public string COUNTRY_CODE { get; set; }
        public string COUNTRY_NAME { get; set; }
        public string REGION_CODE { get; set; }
        public string REGION_NAME { get; set; }
        public string CITY { get; set; }
        public string ACTIVE { get; set; }
        public string TRX_DATE { get; set; }
        public string TRX_USER_KEY { get; set; }
        public int TRX_USER_SERIAL_KEY { get; set; }
    }

    public class DISPLAY_COMBOBOX
    {
        public string DisplayName { get; set; }
        public string DisplayValue { get; set; }
    }

    #endregion 系統

    #region 一覽表資料
    
    /// <summary>
    /// 資料蒐集時間
    /// </summary>
    public class SYS_B_PERIOD : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string PERIOD_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int PERIOD_SERIAL_KEY { get; set; }

        [Display(Name = "學年度")]
        public string YEAR { get; set; }

        [Display(Name = "學期")]
        public string SEMESTER { get; set; }
    }
    /// <summary>
    /// 學校
    /// </summary>
    public class SYS_B_UNIVERSITY : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string UNIVERSITY_KEY { get; set; }

        [Display(Name = "時間識別碼")]
        public string RPT_MST_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int UNIVERSITY_SERIAL_KEY { get; set; }

        [Display(Name = "資料庫自定義代碼")]
        public string CUSTOMIEZ_UNIVERSITY_ID { get; set; }

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }

        [Display(Name = "學校中文名稱")]
        public string UNIVERSITY_NAME { get; set; }

        [Display(Name = "學校簡稱")]
        public string SHORT_NAME { get; set; }

        [Display(Name = "學校英文名稱")]
        public string ENGLISH_NAME { get; set; }

        [Display(Name = "體制")]
        public string UNIVERSITY_TYPE { get; set; }

        [Display(Name = "分類")]
        public string UNIVERSITY_SORT { get; set; }

        [Display(Name = "公私立")]
        public string UNIVERSITY_KIND { get; set; }

        [Display(Name = "學校網址")]
        public string WEB_ADDRESS { get; set; }

        [Display(Name = "學校簡史")]
        public string COMMENT { get; set; }

        [Display(Name = "匯入序數")]
        public string IMPORT_TYPE { get; set; }
    }

    /// <summary>
    /// 校區
    /// </summary>
    public class SYS_B_UNIVERSITY_AREA : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string UNIVERSITY_AREA_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int UNIVERSITY_AREA_SERIAL_KEY { get; set; }

        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }

        [Display(Name = "校區名稱")]
        public string AREA_NAME { get; set; }

        [Display(Name = "校區類別")]
        public string UNIVERSITY_TYPE { get; set; }

        [Display(Name = "郵遞區號")]
        public string ADDRESS_NUMBER { get; set; }

        [Display(Name = "地址")]
        public string ADDRESS { get; set; }

        [Display(Name = "電話區碼")]
        public string AREA_PHONE_NUMBER { get; set; }

        [Display(Name = "電話號碼")]
        public string PHONE { get; set; }

        [Display(Name = "網址")]
        public string WEB_ADDRESS { get; set; }

        [Display(Name = "傳真區碼")]
        public string AREA_FAX_NUMBER { get; set; }

        [Display(Name = "傳真號碼")]
        public string FAX { get; set; }

        [Display(Name = "分機號碼")]
        public string EXTENSION { get; set; }

        [Display(Name = "縣市別代碼")]
        public string COUNTY_ID { get; set; }

        [Display(Name = "")]
        public string COL_OF_LEETER { get; set; }
    }

    /// <summary>
    /// 沿革
    /// </summary>
    public class SYS_B_UNIVERSITY_DETAIL : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string DETAIL_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int DETAIL_SERIAL_KEY { get; set; }

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_KEY { get; set; }

        [Display(Name = "沿革類型")]
        public string MODFIY_TYPE { get; set; }

        [Display(Name = "日期")]
        public string DATE { get; set; }

        [Display(Name = "備註")]
        public string COMMENT { get; set; }
    }

    /// <summary>
    /// 學院
    /// </summary>
    public class SYS_B_COLLEGE : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string COLLEGE_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int COLLEGE_SERIAL_KEY { get; set; }

        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }

        [Display(Name = "學院資料庫識別碼")]
        public string CUSTOMIEZ_COLLEGE_ID { get; set; }

        [Display(Name = "學院名稱")]
        public string COLLEGE_NAME { get; set; }

        [Display(Name = "電話")]
        public string PHONE { get; set; }

        [Display(Name = "網址")]
        public string WEB_ADDRESS { get; set; }
    }

    /// <summary>
    /// 學系群組
    /// </summary>
    public class SYS_B_COLLEGE_GROUP : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string COLLEGE_GROUP_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int COLLEGE_GROUP_SERIAL_KEY { get; set; }

        [Display(Name = "學院識別碼")]
        public string COLLEGE_KEY { get; set; }

        [Display(Name = "學系識別碼")]
        public string DEPARTMENT_KEY { get; set; }
    }

    /// <summary>
    /// 學系
    /// </summary>
    public class SYS_B_DEPARTMENT : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string DEPARTMENT_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int DEPARTMENT_SERIAL_KEY { get; set; }

        [Display(Name = "學系資料庫識別碼")]
        public string CUSTOMIEZ_DEPARTMENT_ID { get; set; }

        [Display(Name = "學系代碼")]
        public string DEPARTMENT_ID { get; set; }

        [Display(Name = "學系名稱")]
        public string DEPARTMENT_NAME { get; set; }

        [Display(Name = "電子郵件")]
        public string E_MAIL { get; set; }

        [Display(Name = "傳真區碼")]
        public string AREA_FAX_NUMBER { get; set; }

        [Display(Name = "傳真號碼")]
        public string FAX { get; set; }

        [Display(Name = "電話區碼")]
        public string AREA_PHONE_NUMBER { get; set; }

        [Display(Name = "電話號碼")]
        public string PHONE { get; set; }

        [Display(Name = "分機號碼")]
        public string EXTENSION { get; set; }

        [Display(Name = "學校網址")]
        public string WEB_ADDRESS { get; set; }
    }

    /// <summary>
    /// 學制
    /// </summary>
    public class SYS_B_DEP_DET : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string DEP_DET_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int DEP_DET_SERIAL_KEY { get; set; }

        [Display(Name = "資料庫學制識別碼")]
        public string CUSTOMIEZ_SYSTEM_ID { get; set; }

        [Display(Name = "學系識別碼")]
        public string DEPARTMENT_KEY { get; set; }

        [Display(Name = "學制代碼")]
        public string DEP_DET_ID { get; set; }

        [Display(Name = "班別名稱")]
        public string DEP_CLASS_NAME { get; set; }

        [Display(Name = "資料庫學制名稱")]
        public string DEP_DET_NAME { get; set; }

        [Display(Name = "停招狀態")]
        public string STATUS { get; set; }

        [Display(Name = "學位")]
        public string DEGREE { get; set; }

        [Display(Name = "總班級數")]
        public string TOTAL_CLASS { get; set; }

        [Display(Name = "最高修業年限")]
        public string MAX_REQUIRED_CREDIT { get; set; }

        [Display(Name = "一般修業年限")]
        public string REQUIRED_CREDIT { get; set; }

        [Display(Name = "最高畢業學分")]
        public string MAX_REQUIRED_YEAR { get; set; }

        [Display(Name = "一般畢業學分")]
        public string REQUIRED_YEAR { get; set; }

        [Display(Name = "備註")]
        public string COMMENT { get; set; }
    }

    /// <summary>
    /// 教師查詢資料表
    /// </summary>
    public class SYS_RPT_TEACHER_QUERY : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string TEACHER_QUERY_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int TEACHER_QUERY_SERIAL_KEY { get; set; }

        [Display(Name = "公私立代碼")]
        public string UKIND { get; set; }

        [Display(Name = "體制別代碼")]
        public string UTYPE { get; set; }

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }

        [Display(Name = "公私立")]
        public string UNIVERSITY_KIND { get; set; }

        [Display(Name = "體制")]
        public string UNIVERSITY_TYPE { get; set; }

        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }

        [Display(Name = "學系代碼")]
        public string DEPARTMENT_ID { get; set; }

        [Display(Name = "單位名稱")]
        public string DEPARTMENT_NAME { get; set; }

        [Display(Name = "專兼任")]
        public string REGULAR { get; set; }

        [Display(Name = "專兼任代碼")]
        public string POSITION { get; set; }

        [Display(Name = "借調")]
        public string TRANSFER { get; set; }

        [Display(Name = "聘書職級代碼")]
        public string RANKNO { get; set; }

        [Display(Name = "聘書職級")]
        public string RANK { get; set; }

        [Display(Name = "教師姓名")]
        public string TEACHER_NAME { get; set; }

        [Display(Name = "學術專長")]
        public string EXPERTISE { get; set; }

        [Display(Name = "網址")]
        public string WEB_ADDRESS { get; set; }

        [Display(Name = "檢核狀態")]
        public string CHECK_STATUS { get; set; }
    }

    public class NormalView : BaseTable
    {
        public string University_Kind_Id { get; set; }
        public string University_Kind { get; set; }
        public string University_Type_Id { get; set; }
        public string University_Type { get; set; }
        public string University_Key { get; set; }
        public string University_Id { get; set; }
        public string University_Name { get; set; }
        public string County { get; set; }
        public string Area { get; set; }
        public string Address_Number { get; set; }
        public string Address { get; set; }
        public string College_Key { get; set; }
        public string CollegeName { get; set; }
        public string Department_Key { get; set; }
        public string Department_Id { get; set; }
        public string Department_Name { get; set; }
        public string Department_Det { get; set; }
        public string Level { get; set; }
        public List<Department_Det> CombineDet { get; set; }
        public string Web_Address { get; set; }
    }

    public class ManagerView
    {
        public string CollegeName { get; set; }
        public string DepartmentName { get; set; }
        public string JobTitle { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Extension { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
    }

    public class DepartmentView
    {
        public string UniversityKey { get; set; }
        public string UniversityName { get; set; }
        public string CollegeName { get; set; }
        public string DepartmentKey { get; set; }
        public string DisciplineName { get; set; }
        public string ClassName { get; set; }
        public string ClassDetailName { get; set; }
        public string AreaName { get; set; }
        public string DepartmentName { get; set; }
        public string SystemType { get; set; }
        public string DepDetName { get; set; }
        public string degree { get; set; }
        public decimal RequiredCredit { get; set; }
        public decimal RequiredYear { get; set; }
        public decimal MaxRequiredYear { get; set; }
        public string Phone { get; set; }
        public string Extension { get; set; }
        public string Fax { get; set; }
        public string Email { get; set; }
        public string Webdress { get; set; }
    }
    //學校單位聯絡資訊
    public class UnitView
    {
        public string UNIT_NAME { get; set; }        
        public string PHONE { get; set; }
        public string EXTENSION { get; set; }
        public string FAX { get; set; }
        public string E_MAIL { get; set; }
        public string WEB_ADDRESS { get; set; }
    }

    public class TeacherView
    {
        public string DepartmentName { get; set; }
        public string Jobtitle { get; set; }
        public string is_Regular { get; set; }
        public string Name { get; set; }
        public string Expertise { get; set; }
    }

    #endregion 一覽表資料
}