using IP_Web.Domain.Common.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace IP_Web.Service.ReportVerification.ViewModel
{
    public class QaOpendataStatAuditSignatureViewModel : BaseViewModel
    {
        public QaOpendataStatAuditSignatureViewModel()
        {
            Files = new List<HttpPostedFileBase>();
        }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Display(Name = "序號")]
        public int ID { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "識別碼為必填欄位")]
        public string AUDIT_SIGNATURE_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
        public int AUDIT_SIGNATURE_SERIAL_KEY { get; set; }

        [Display(Name = "期數識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "期數識別碼為必填欄位")]
        public string PERIOD_KEY { get; set; }

        [Display(Name = "學年度")]
        public int YEAR { get; set; }

        [Display(Name = "學期")]
        public int SEMESTER { get; set; }

        [Display(Name = "學校識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學校識別碼為必填欄位")]
        public string UNIVERSITY_KEY { get; set; }

        public string OPENDATA_UNIVERSITY_KEY { get; set; }

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }

        [Display(Name = "學校類別代碼")]
        public string UNIVERSITY_TYPE { get; set; }

        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }

        [Display(Name = "簽名檔案")]
        [Required]
        public HttpPostedFileBase FILE { get; set; }

        [Display(Name = "作業階段")]
        public string SECTION { get; set; }

        [Display(Name = "是否已上傳")]
        public string HAVE_FILE { get; set; }

        [Display(Name = "備註說明(限200字內)")]
        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "檢核備註說明字串長度不可超出200個字元")]
        public string COMMENT { get; set; }

        [Display(Name = "作業狀態")]
        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "作業狀態字串長度不可超出25個字元")]
        public string ENTITY_STATUS;

        public List<HttpPostedFileBase> Files { get; set; }
    }
}