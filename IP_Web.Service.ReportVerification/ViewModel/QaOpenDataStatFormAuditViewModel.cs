using IP_Web.DataAccess.IP;
using IP_Web.Domain.Common.ViewModel;
using IP_Web.Service.ReportBase.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportVerification.ViewModel
{
    public class QaOpenDataStatFormAuditViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Display(Name = "序號")]
        public int ID { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "識別碼為必填欄位")]
        public string QA_OPENDATA_STAT_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
        public int QA_OPENDATA_STAT_SERIAL_KEY { get; set; }

        [Display(Name = "期數識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "期數識別碼為必填欄位")]
        public string PERIOD_KEY { get; set; }

        [Display(Name = "學年度")]
        public int YEAR { get; set; }

        [Display(Name = "學期")]
        public int SEMESTER { get; set; }

        //[Display(Name = "學校識別碼")]
        //[DataType(DataType.Text)]
        //[Required(AllowEmptyStrings = false, ErrorMessage = "學校識別碼為必填欄位")]
        //public string UNIVERSITY_KEY { get; set; }

        public string OPENDATA_UNIVERSITY_KEY { get; set; }

        [Display(Name = "學校類型")]
        public string UNIVERSITY_TYPE { get; set; }

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }

        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }

        [Display(Name = "作業階段")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "作業階段為必填欄位")]
        public string SECTION { get; set; }

        [Display(Name = "表冊群組順序")]
        [DataType(DataType.Text)]
        public int GROUP_SEQ { get; set; }

        [Display(Name = "表冊識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "表冊識別碼為必填欄位")]
        public string FORM_KEY { get; set; }

        [Display(Name = "表冊代號")]
        [DataType(DataType.Text)]
        //[Required(AllowEmptyStrings = false, ErrorMessage = "表冊名稱為必填欄位")]
        public string REPORT_ID { get; set; }

        [Display(Name = "表冊名稱")]
        [DataType(DataType.Text)]
        //[Required(AllowEmptyStrings = false, ErrorMessage = "表冊名稱為必填欄位")]
        public string REPORT_NAME { get; set; }

        public string USER_KEY { get; set; }

        [Display(Name = "表冊順序")]
        [DataType(DataType.Text)]
        public int REPORT_SEQ { get; set; }

        [Display(Name = "聯絡窗口")]
        [DataType(DataType.Text)]
        public string REPORT_CONTACT { get; set; }

        [Display(Name = "資料來源")]
        [DataType(DataType.Text)]
        public string REPORT_SOURCE { get; set; }

        public virtual IList<SBR_REPORT_DISPLAY_CONTACT> ReportContact { get; set; }

        public virtual IList<AuditResult> AuditResult { get; set; }

        //[Display(Name = "控制器名稱")]
        //[DataType(DataType.Text)]
        //[Required(AllowEmptyStrings = false, ErrorMessage = "控制器名稱為必填欄位")]
        //public string CONTROLLER { get; set; }

        //[Display(Name = "動作名稱")]
        //[DataType(DataType.Text)]
        //[Required(AllowEmptyStrings = false, ErrorMessage = "動作名稱為必填欄位")]
        //public string ACTION { get; set; }

        [Display(Name = "檢核狀態")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "檢核狀態為必填欄位")]
        public string CHECK_STATUS { get; set; }

        [Display(Name = "檢核備註說明(限200字內)")]
        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "檢核備註說明字串長度不可超出200個字元")]
        public string COMMENT { get; set; }
    }

    public class AuditResult
    {
        public string QaOpenDataStatReportKey { get; set; }
        public string UserName { get; set; }
        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string ErrorId { get; set; }
        public string Comment { get; set; }
    }
}