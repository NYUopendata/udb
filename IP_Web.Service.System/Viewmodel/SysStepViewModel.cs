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
    public class SysStepViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string STEP_KEY { get; set; }

        [Required]
        [Display(Name = "修改次數")]
        public int STEP_SERIAL_KEY { get; set; }

        [Required]
        [Display(Name = "步驟代碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(50, ErrorMessage = "步驟代碼不可超過50個字元")]
        public string STEP_ID { get; set; }

        [Display(Name = "步驟名稱")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(50, ErrorMessage = "步驟名稱不可超過50個字元")]
        public string STEP_NAME { get; set; }

        [Required]
        [Display(Name = "步驟分類")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(20, ErrorMessage = "步驟分類不可超過20個字元")]
        public string STEP_TYPE { get; set; }

        [Required]
        [Display(Name = "步驟描述")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(80, ErrorMessage = "步驟描述不可超過80個字元")]
        public string STEP_DESC { get; set; }

        [Required]
        [Display(Name = "控制器名稱")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(50, ErrorMessage = "控制器名稱不可超過50個字元")]
        public string CONTROLLER { get; set; }

        [Required]
        [Display(Name = "動作名稱")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(80, ErrorMessage = "動作名稱不可超過50個字元")]
        public string ACTION { get; set; }

        [Display(Name = "備註")]
        [MaxLength(200, ErrorMessage = "備註不可超過200個字元")]
        public string COMMENT { get; set; }

        public virtual IPagination<SBRM_STEP> StepList { get; set; }
    }
}