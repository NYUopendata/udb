using IP_Web.Domain.Common.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportVerification.ViewModel
{
    public class QaOpenDataStatAuditResultViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Display(Name = "序號")]
        public int ID { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "識別碼為必填欄位")]
        public string AUDIT_RESULT_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
        public int AUDIT_RESULT_SERIAL_KEY { get; set; }

        [Display(Name = "核章表冊識別碼")]
        [DataType(DataType.Text)]
        [StringLength(12, ErrorMessage = "核章表冊識別碼字串長度不可超出12個字元")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "教師識別碼為必填欄位")]
        public string QA_OPENDATA_STAT_KEY { get; set; }

        [Display(Name = "學校識別碼")]
        [DataType(DataType.Text)]
        public string UNIVERSITY_KEY { get; set; }

        [Display(Name = "學校統計處代碼")]
        [DataType(DataType.Text)]
        public string UNIVERSITY_ID { get; set; }

        [Display(Name = "學校名稱")]
        [DataType(DataType.Text)]
        public string UNIVERSITY_NAME { get; set; }

        [Display(Name = "檢核狀態")]
        [DataType(DataType.Text)]
        [StringLength(12, ErrorMessage = "錯誤識別碼字串長度不可超出12個字元")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "錯誤識別碼為必填欄位")]
        public string ERROR_ID { get; set; }

        [Display(Name = "錯誤名稱")]
        public string ERROR_NAME { get; set; }

        [Display(Name = "備註")]
        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "備註字串長度不可超出200個字元")]
        public string COMMENT { get; set; }

        [Display(Name = "最後修改人員")]
        public string TRX_USER_NAME { get; set; }
    }
}