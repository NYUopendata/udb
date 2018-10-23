using Microsoft.AspNet.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace C1MvcQueryCheck.Models
{
    public abstract class BaseTable
    {

        [StringLength(1, MinimumLength = 1)]
        [Display(Name = "資料狀態")]
        [RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed")]
        [ScaffoldColumn(false)]
        public string ACTIVE { get; set; }

        [StringLength(19, MinimumLength = 19)]
        [Display(Name = "最後修改日期")]
        [ScaffoldColumn(false)]
        public string TRX_DATE { get; set; }

        [StringLength(12)]
        [Display(Name = "最後修改人員")]
        [RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed")]
        [ScaffoldColumn(false)]
        public string TRX_USER_KEY { get; set; }

        [Display(Name = "最後修改人員次數")]
        [RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed")]
        [ScaffoldColumn(false)]
        public int TRX_USER_SERIAL_KEY { get; set; }
    }

    public abstract class BaseLogTable
    {
        [StringLength(1, MinimumLength = 1)]
        [Display(Name = "資料狀態")]
        [RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed")]
        [ScaffoldColumn(false)]
        public string ACTIVE { get; set; }

        [StringLength(10)]
        [Display(Name = "交易模式")]
        [ScaffoldColumn(false)]
        public string TRX_MODE { get; set; }

        [StringLength(19, MinimumLength = 19)]
        [Display(Name = "最後修改日期")]
        [ScaffoldColumn(false)]
        public string TRX_DATE { get; set; }

        [StringLength(12, MinimumLength = 12)]
        [Display(Name = "最後修改人員")]
        [RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed")]
        [ScaffoldColumn(false)]
        public string TRX_USER_KEY { get; set; }

        [Display(Name = "最後修改人員次數")]
        [RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed")]
        [ScaffoldColumn(false)]
        public int TRX_USER_SERIAL_KEY { get; set; }

        [StringLength(15)]
        [Display(Name = "最後修改人員IP位址")]
        [ScaffoldColumn(false)]
        public string LOCAL_HOST_IP { get; set; }

        [StringLength(100)]
        [Display(Name = "最後修改人員主機名稱")]
        [ScaffoldColumn(false)]
        public string LOCAL_HOST_NAME { get; set; }
    }

    #region System
    /// <summary>
    /// 序號
    /// </summary>
    public class SYS_SEQ
    {
       [Key]
       public string ID{get;set;}
        public string DESCRIPTION {get;set;}
        public long NOW_VALUE{get;set;}
        public int START_VAL{get;set;}
        public long MAX_VAL { get; set; }
        public int ID_LEN { get; set; }

    }
    /// <summary>
    /// 期數設定
    /// </summary>
   // public class SYS_B_PERIOD : BaseTable
   //{

   //    [Key]
   //     [Display(Name = "識別碼")]
   //     [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
   //     public string PERIOD_KEY { get; set; }

   //     [Display(Name = "修改次數")]
   //     public int PERIOD_SERIAL_KEY { get; set; }

   //     [Required]
   //     [Display(Name = "學年")]
   //     [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
   //     public int YEAR { get; set; }

   //     [Required]
   //     [Display(Name = "學期")]
   //     public int SEMESTER { get; set; }
   //}

    //public class SYS_B_PERIOD_LOG : BaseLogTable
    //{
    //    [Key]
    //    [Display(Name = "識別碼")]
    //    [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
    //    public string PERIOD_LOG_KEY { get; set; }

    //    [Display(Name = "修改次數")]
    //    public int PERIOD_LOG_SERIAL_KEY { get; set; }

    //    [Required]
    //    [Display(Name = "學年")]
    //    [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
    //    public int YEAR { get; set; }

    //    [Required]
    //    [Display(Name = "學期")]
    //    public int SEMESTER { get; set; }
    //}

    /// <summary>
    /// 下拉式清單類型
    /// </summary>
    //public class SSYS_COMBOBOX_LIST_TYPE
    //{
    //    [Key]
    //    [Required]
    //    [Display(Name = "選單分類代碼")]
    //    [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
    //    public string DATA_TYPE { get; set; }
    //    [Required]
    //    [Display(Name = "選單分類名稱")]
    //    [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
    //    public string DATA_TYPE_NAME{set;get;}
    //    [Required]
    //    [Display(Name = "是否可顯示於選單中")]
    //    [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
    //    public string DATA_TYPE_DISPLAN { get; set; }
    //    [Required]
    //    [Display(Name = "碼長")]
    //    public int DATA_LENGTH { get; set; }

    //    [Display(Name = "預留欄位")]
    //    public string RESERVE { get; set; }

    //    [Display(Name = "清單項目")]
    //    public virtual ICollection<SSYS_COMBOBOX_LIST> ComboBoxlist { get; set; }
    //}
    /// <summary>
    /// 下拉式清單項目
    /// </summary>
    //public class SSYS_COMBOBOX_LIST : BaseTable
    //{
    //    [Key]
    //    [Display(Name = "識別碼")]
    //    [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
    //    public string COMBOBOX_KEY { get; set; }

    //    [Display(Name = "修改次數")]
    //    public int COMBOBOX_SERIAL_KEY { get; set; }

    //    [Required]
    //    [Display(Name = "清單分類項目代碼")]
    //    [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
    //    public string DATA_TYPE { get; set; }

    //    [Required]
    //    [Display(Name = "清單項目代碼")]
    //    public string DATA_ID { get; set; }

    //    [Required]
    //    [Display(Name = "清單項目名稱")]
    //    public string DATA_NAME { get; set; }

    //    [Required]
    //    [Display(Name = "排列順序")]
    //    public int SORTING_CODE { get; set; }

    //    [Display(Name = "預設值")]
    //    public string DEFAULT_VALUE { get; set; }

    //    [Display(Name = "保留欄位")]
    //    [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
    //    public string RESERVE { get; set; }
    //}

    public class SYS_SYSTEM_DET:BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string SYSTEM_DET_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int SYSTEM_DET_SERIAL_KEY { get; set; }

        [Required]
        [Display(Name = "體制")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string UNIVERSITY_TYPE { get; set; }
        
        [Required]
        [Display(Name = "學制代碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string SCHOOL_SYSTEM { get; set; }

        [Required]
        [Display(Name = "學制名稱")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string SYSTEM_NAME { get; set; }

        [Required]
        [Display(Name = "日夜別")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string SYSTEM_TYPE { get; set; }

        [Required]
        [Display(Name = "學位代碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string DATA_ID { get; set; }

        [Required]
        [Display(Name = "統計處日夜別")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string STATIC_DNS { get; set; }

        [Required]
        [Display(Name = "統計處等級別")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string STATIC_LEVEL { get; set; }

        [Required]
        [Display(Name = "基本資料庫代碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string DATABASE_DATA_CODE { get; set; }

        [Required]
        [Display(Name = "排序順序")]
        public int SORTING { get; set; }
    }

    public class SYS_SYSTEM_DET_LOG:BaseLogTable
    {
        [Key]
        [Display(Name = "識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string SYSTEM_DET_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int SYSTEM_DET_SERIAL_KEY { get; set; }

        [Required]
        [Display(Name = "體制")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string UNIVERSITY_TYPE { get; set; }

        [Required]
        [Display(Name = "學制代碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string SCHOOL_SYSTEM { get; set; }

        [Required]
        [Display(Name = "學制名稱")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string SYSTEM_NAME { get; set; }

        [Required]
        [Display(Name = "日夜別")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string SYSTEM_TYPE { get; set; }

        [Required]
        [Display(Name = "學位代碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string DATA_ID { get; set; }

        [Required]
        [Display(Name = "統計處日夜別")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string STATIC_DNS { get; set; }

        [Required]
        [Display(Name = "統計處等級別")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string STATIC_LEVEL { get; set; }

        [Required]
        [Display(Name = "基本資料庫代碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string DATABASE_DATA_CODE { get; set; }

        [Required]
        [Display(Name = "排序順序")]
        public int SORTING { get; set; }
    }
    //public class SYS_B_NOTICE:BaseTable
    //{
    //    [Key]
    //    [Display(Name = "識別碼")]
    //    //[RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
    //    public string NOTICE_KEY { get; set; }

    //    [Display(Name = "修改次數")]
    //    public int NOTICE_SERIAL_KEY { get; set; }

    //    [Required]
    //    [Display(Name = "公告標題")]
    //    //[RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
    //    public string NOTICE_TITLE { get; set; }

    //    [Required]
    //    [Display(Name = "抬頭")]
    //    public string CONTENT_TITLE { get; set; }

    //    [Required]
    //    [Display(Name = "內容")]
    //    public string NOTICE_CONTENT { get; set; }

    //    [Required]
    //    [Display(Name = "公告分類")]
    //    public string NOTICE_GROUP { get; set; }

    //    [Display(Name = "末啟詞")]
    //    public string REGARDS { get; set; }

    //    [Display(Name = "單位")]
    //    //[RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
    //    public string UNIT { get; set; }


    //}
    #endregion

    #region Game
    /// <summary>
    /// 使用者
    /// </summary>
    //public class SYS_B_USER : BaseTable
    //{
    //    [Key]
    //    [Display(Name = "識別碼")]
    //    public string USER_KEY { get; set; }

    //    [Display(Name = "修改次數")]
    //    public int USER_SERIAL_KEY { get; set; }

    //    [Display(Name = "帳號")]
    //    [Required]
    //    public string USER_ID { get; set; }

    //    [Display(Name = "姓名")]
    //    [Required]
    //    [StringLength(255, MinimumLength = 2)]
    //    public string USER_NAME { get; set; }

    //    [Display(Name = "職稱")]
    //    [Required]
    //    [StringLength(255, MinimumLength = 2)]
    //    public string JOB_TITLE { get; set; }

    //    [Display(Name = "密碼")]
    //    [StringLength(255, MinimumLength = 3)]
    //    public string PASSWORD { get; set; }

    //    [Display(Name = "電子信箱")]
    //    [StringLength(255, MinimumLength = 3)]
    //    public string E_MAIL { get; set; }

    //    [Display(Name = "聯絡電話")]
    //    [StringLength(255, MinimumLength = 3)]
    //    public string TELEPHONE { get; set; }

    //    [Display(Name = "分機")]
    //    [StringLength(255, MinimumLength = 3)]
    //    public string EXTENSION { get; set; }

    //    [Display(Name = "手機")]
    //    [StringLength(255, MinimumLength = 3)]
    //    public string MOBILE_PHONE { get; set; }

    //    [Display(Name = "IP位址")]
    //    [StringLength(15, MinimumLength = 7)]
    //    public string IP_ADR { get; set; }

    //    [Display(Name = "是否初次登入")]
    //    [StringLength(1, MinimumLength = 1)]
    //    public string FIRST_TIME { get; set; }
        


    //}
    /// <summary>
    /// 群組
    /// </summary>
    //public class SYS_B_USER_GROUP : BaseTable
    //{
    //    [Key]
    //    [Display(Name = "識別碼")]
    //    public string USER_GROUP_KEY { get; set; }
    //    [Display(Name = "修改次數")]
    //    public int USER_GROUP_SERIAL_KEY { get; set; }
    //    [Display(Name = "群組代碼")]
    //    public string USER_GROUP_ID { get; set; }
    //    [Display(Name = "群組名稱")]
    //    public string USER_GROUP_NAME { get; set; }
    //    [Display(Name = "群組描述")]
    //    public string USER_GROUP_DESC { get; set; }
    //}
    /// <summary>
    /// 使用者對應群組
    /// </summary>
    //public class SYS_B_USER_USER_GROUP:BaseTable
    //{
    //    [Key]
    //    [Display(Name = "識別碼")]
    //    public string USER_USER_GROUP_KEY { get; set; }
    //    [Display(Name = "修改次數")]
    //    public int USER_USER_GROUP_SERIAL_KEY { get; set; }
    //    [Display(Name = "使用者識別碼")]
    //    public string USER_KEY { get; set; }
    //    [Display(Name = "群組識別碼")]
    //    public string USER_GROUP_KEY { get; set; }
    //}

    public class SYS_B_IMPORT_ERROR:BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string IMPORT_ERROR_KEY { get; set; }
        [Display(Name = "修改次數")]
        public int IMPORT_ERROR_SERIAL_KEY { get; set; }
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY { get; set; }
        [Display(Name = "表格名稱")]
        public string TABLE_NAME { get; set; }
        [Display(Name = "資料識別碼")]
        public string DATA_KEY { get; set; }
        [Display(Name = "錯誤表冊")]
        public string ERROR_DATA_FORM { get; set; }
        [Display(Name = "錯誤代碼")]
        public string ERROR_DATA_KIND { get; set; }
        [Display(Name = "備註")]
        public string COMMENT { get; set; }
    }
    /// <summary>
    /// 教師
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
        [Display(Name = "學系名稱")]
        public string DEPARTMENT_NAME { get; set; }
        [Display(Name = "專兼任")]
        public string REGULAR { get; set; }
        [Display(Name = "專兼任代碼")]
        public string POSITION { get; set; }
        [Display(Name = "借調")]
        public string TRANSFER { get; set; }
        [Display(Name = "聘書職級")]
        public string RANKNO { get; set; }
        [Display(Name = "聘書職級代碼")]
        public string RANK { get; set; }
        [Display(Name = "教師姓名")]
        public string TEACHER_NAME { get; set; }
        [Display(Name = "學術專長")]
        public string EXPERTISE { get; set; }
        [Display(Name = "學系網址")]
        public string WEB_ADDRESS { get; set; }
        [Display(Name = "檢核狀態")]
        public string CHECK_STATUS { get; set; }

        [Display(Name = "清單項目")]
        public virtual ICollection<SYS_B_ERROR_LIST> ErrorList { get; set; }
    }

    /// <summary>
    /// 教師
    /// </summary>
    public class SYS_RPT_TEACHER_QUERY_TEMP : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string TEACHER_QUERY_KEY { get; set; }
        [Display(Name = "修改次數")]
        public int TEACHER_QUERY_SERIAL_KEY { get; set; }
        [Display(Name = "學年度")]
        public int YEAR { get; set; }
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
        [Display(Name = "學系名稱")]
        public string DEPARTMENT_NAME { get; set; }
        [Display(Name = "專兼任")]
        public string REGULAR { get; set; }
        [Display(Name = "專兼任代碼")]
        public string POSITION { get; set; }
        [Display(Name = "借調")]
        public string TRANSFER { get; set; }
        [Display(Name = "聘書職級")]
        public string RANKNO { get; set; }
        [Display(Name = "聘書職級代碼")]
        public string RANK { get; set; }
        [Display(Name = "教師姓名")]
        public string TEACHER_NAME { get; set; }
        [Display(Name = "學術專長")]
        public string EXPERTISE { get; set; }
        [Display(Name = "學系網址")]
        public string WEB_ADDRESS { get; set; }
        [Display(Name = "檢核狀態")]
        public string CHECK_STATUS { get; set; }
        
        [Display(Name = "清單項目")]
        public virtual ICollection<SYS_B_ERROR_LIST> ErrorList { get; set; }
    }
    /// <summary>
    /// 學術專長錯誤清單
    /// </summary>
    public class SYS_B_ERROR_LIST : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string ERROR_KEY { get; set; }
        [Display(Name = "修改次數")]
        public int ERROR_SERIAL_KEY { get; set; }
        [Display(Name = "教師代碼")]
        public string TEACHER_QUERY_KEY { get; set; }
        [Display(Name = "錯誤欄位")]
        public string ERROR_COLUMN { get; set; }
        [Display(Name = "錯誤代碼")]
        public string ERROR_ID { get; set; }
        [Display(Name = "備註")]
        public string COMMENT { get; set; }
    }

    /// <summary>
    /// 紙本錯誤清單
    /// </summary>
    public class SYS_PAPER_ERROR_LIST : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string ERROR_KEY { get; set; }
        [Display(Name = "修改次數")]
        public int ERROR_SERIAL_KEY { get; set; }
        [Display(Name = "教師代碼")]
        public string UNIVERSITY_KEY { get; set; }
        [Display(Name = "錯誤欄位")]
        public string ERROR_KIND { get; set; }
        [Display(Name = "錯誤代碼")]
        public string ERROR_ID { get; set; }
        [Display(Name = "備註")]
        public string COMMENT { get; set; }
    }

    /// <summary>
    /// 學校
    /// </summary>
    public class SYS_B_UNIVERSITY:BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string UNIVERSITY_KEY { get; set; }
        [Display(Name = "修改次數")]
        public int UNIVERSITY_SERIAL_KEY { get; set; }
        [Display(Name = "自定義學校代碼")]
        public string CUSTOMIEZ_UNIVERSITY_ID{ get; set; }
        [Display(Name = "學年度")]
        public string RPT_MST_KEY { get; set; }
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID{ get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME{ get; set; }
        [Display(Name = "簡稱")]
        public string SHORT_NAME{ get; set; }
        [Display(Name = "英文名稱")]
        public string ENGLISH_NAME{ get; set; }
        [Display(Name = "體制")]
        public string UNIVERSITY_TYPE{ get; set; }
        [Display(Name = "分類")]
        public string UNIVERSITY_SORT{ get; set; }
        [Display(Name = "公私立")]
        public string UNIVERSITY_KIND{ get; set; }
        [Display(Name = "網址")]
        public string WEB_ADDRESS{ get; set; }
        [Display(Name = "簡史")]
        public string COMMENT{ get; set; }
        [Display(Name = "匯入期間")]
        public string IMPORT_TYPE { get; set; }

        [Display(Name = "紙本檢核清單項目")]
        public virtual ICollection<SYS_PAPER_ERROR_LIST> PaperList { get; set; }

        [Display(Name = "學術專長檢核清單項目")]
        [ForeignKey("UNIVERSITY_ID")]
        public virtual ICollection<SYS_RPT_TEACHER_QUERY> TeacherList { get; set; }
        
    }
    /// <summary>
    /// 學系
    /// </summary>
    public class SYS_B_DEPARTMENT:BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string DEPARTMENT_KEY { get; set; }
        [Display(Name = "修改次數")]
        public int DEPARTMENT_SERIAL_KEY { get; set; }
        [Display(Name = "期數代碼")]
        public string RPT_MST_KEY { get; set; }
        [Display(Name = "資料庫自定義代碼")]
        public string CUSTOMIEZ_DEPARTMENT_ID { get; set; }
        [Display(Name = "統計處學系代碼")]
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
        [Display(Name = "分機")]
        public string EXTENSION { get; set; }
        [Display(Name = "網址")]
        public string WEB_ADDRESS { get; set; }
        [Display(Name = "匯入期間")]
        public string IMPORT_TYPE { get; set; }
    }

    public class SYS_RPT_LINK_QUERY : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string LINK_QUERY_KEY { get; set; }
        [Display(Name = "修改次數")]
        public int LINK_QUERY_SERIAL_KEY { get; set; }
        [Display(Name = "公私立")]
        public string UNIVERSITY_KIND { get; set; }
        [Display(Name = "體制")]
        public string UNIVERSITY_TYPE { get; set; }
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }
        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }
        [Display(Name = "學院名稱")]
        public string COLLEGE_NAME { get; set; }
        [Display(Name = "學系識別碼")]
        public string DEPARTMENT_KEY { get; set; }
        [Display(Name = "學系代碼")]
        public string DEPARTMENT_ID { get; set; }
        [Display(Name = "學系名稱")]
        public string DEPARTMENT_NAME { get; set; }
        [Display(Name = "網址")]
        public string WEB_ADDRESS { get; set; }
        [Display(Name = "檢核狀態")]
        public string CHECK_STATUS { get; set; }
        [Display(Name = "清單項目")]
        public virtual ICollection<SYS_LINK_ERROR_LIST> ErrorList { get; set; }
    }

    /// <summary>
    /// 網址錯誤清單
    /// </summary>
    public class SYS_LINK_ERROR_LIST : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string ERROR_KEY { get; set; }
        [Display(Name = "修改次數")]
        public int ERROR_SERIAL_KEY { get; set; }
        [Display(Name = "資料代碼")]
        public string LINK_QUERY_KEY { get; set; }
        [Display(Name = "錯誤欄位")]
        public string ERROR_COLUMN { get; set; }
        [Display(Name = "錯誤代碼")]
        public string ERROR_ID { get; set; }
        [Display(Name = "備註")]
        public string COMMENT { get; set; }
    }

    public class SYS_EMPIRE_CASTLE : BaseTable
    {

        [Key]
        public string CASTLE_KEY { get; set; }

        public int CASTLE_SERIAL_KEY { get; set; }

        public string USER_KEY { get; set; }

        [Required]
        [Display(Name = "地區")]
        [StringLength(255, MinimumLength = 2)]
        public string AREA { get; set; }


        [Display(Name = "城堡分類")]
        [StringLength(255, MinimumLength = 2)]
        public string CASTLE_TYPE { get; set; }


        [Display(Name = "城堡名稱")]
        [Required]
        public string CASTLE_NAME { get; set; }

        [Display(Name = "X座標")]
        [Required]
        public int COORDINATES_X { get; set; }
        [Required]
        [Display(Name = "Y座標")]
        public int COORDINATES_Y { get; set; }
        [Required]
        [Display(Name = "糧食產量")]
        public decimal FOOD_OUTPUT { get; set; }
        [Required]
        [Display(Name = "木材產量")]
        public decimal WOOD_OUTPUT { get; set; }
        [Required]
        [Display(Name = "石材產量")]
        public decimal STONE_OUTPUT { get; set; }
    }

    public class SYS_EMPIRE_ARMY_UNIT : BaseTable
    {
        [Key]
        public string ARMY_INFO_KEY { get; set; }
        public int ARMY_INFO_SERIAL_KEY { get; set; }
        [Required]
        [Display(Name = "名稱")]
        [StringLength(255, MinimumLength = 2)]
        public string NAME { get; set; }
        [Required]
        [Display(Name = "種類")]
        [StringLength(255, MinimumLength = 1)]
        public string UNIT_TYPE { get; set; }
        [Required]
        [Display(Name = "攻擊力")]
        public int POWER { get; set; }
        [Required]
        [Display(Name = "對抗近戰")]
        public int DEFENCE_MELEE { get; set; }
        [Required]
        [Display(Name = "對抗遠戰")]
        public int DEFENCE_RANGE { get; set; }
        [Required]
        [Display(Name = "掠奪能力")]
        public int LOOTING_CAPACITY { get; set; }
        [Required]
        [Display(Name = "巡遊速度")]
        public int TRAVEL_SPEED { get; set; }
        [Required]
        [Display(Name = "食物消耗")]
        public int FOOD_CONSUMPTION { get; set; }
        [Required]
        [Display(Name = "費用")]
        public int COST { get; set; }
    }

    public class SYS_EMPIRE_OFFICER : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string OFFICER_KEY { get; set; }
        [Display(Name = "修改次數")]
        public int OFFICER_SERIAL_KEY { get; set; }
        [Required]
        [Display(Name = "使用者帳號")]
        public string USER_ID { get; set; }
        [Required]
        [Display(Name = "指揮官代碼")]
        public string OFFICER_ID { get; set; }
        [Required]
        [Display(Name = "指揮官名稱")]
        public string OFFICER_NAME { get; set; }
        [Required]
        [Display(Name = "指揮官類型")]
        public string OFFICER_TYPE { get; set; }

        [Display(Name = "技能")]
        public virtual ICollection<SYS_EMPIRE_OFFICER_SKILL> Skills { get; set; }

    }

    public class SYS_EMPIRE_OFFICER_SKILL : BaseTable
    {
        [Key]
        [Display(Name = "識別碼")]
        public string SKILL_KEY { get; set; }
        [Display(Name = "修改次數")]
        public int SKILL_SERIAL_KEY { get; set; }
        [Required]
        [Display(Name = "指揮官識別碼")]
        public string OFFICER_KEY { get; set; }
        [Required]
        [Display(Name = "技能代碼")]
        public string SKILL_ID { get; set; }
        [Required]
        [Display(Name = "能力數值")]
        public decimal NUMBER { get; set; }

    }


    #endregion 
}