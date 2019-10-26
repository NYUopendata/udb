using Infrastructure.UI.Pagination;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Common.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.ViewModel
{
    public class SysStepUserViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Display(Name = "序號")]
        public int ID { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string STEP_USER_KEY { get; set; }

        [Required]
        [Display(Name = "修改次數")]
        public int STEP_USER_SERIAL_KEY { get; set; }

        [Required]
        [Display(Name = "步驟識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(12, ErrorMessage = "步驟識別碼不可超過12個字元")]
        public string STEP_KEY { get; set; }

        [Display(Name = "步驟代碼")]
        public string STEP_ID { get; set; }

        [Display(Name = "步驟名稱")]
        public string STEP_NAME { get; set; }

        [Required]
        [Display(Name = "人員類型")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(12, ErrorMessage = "人員類型不可超過12個字元")]
        public string USER_TYPE { get; set; }

        [Required]
        [Display(Name = "使用者識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(12, ErrorMessage = "使用者識別碼不可超過12個字元")]
        public string USER_KEY { get; set; }

        [Display(Name = "使用者代碼")]
        public string USER_ID { get; set; }

        [Display(Name = "使用者名稱")]
        public string USER_NAME { get; set; }

        [Display(Name = "使用者群組名稱")]
        public string USER_GROUP_NAME { get; set; }

        [Display(Name = "最後修改人員")]
        public string TRX_USER_NAME { get; set; }

        public virtual IPagination<SBRM_STEP_USER> StepUserList { get; set; }
    }
}