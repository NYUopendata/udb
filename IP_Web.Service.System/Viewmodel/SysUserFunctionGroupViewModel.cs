using IP_Web.DataAccess.IP;
using IP_Web.Domain.Common.ViewModel;
using IP_Web.Extension.Pagination;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.ViewModel
{
    public class SysUserGroupFunctionViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
       
        public int RPT_SEQ { get; set; }
        [Display(Name = "序號")]
        public int ID { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string USER_GROUP_FUN_KEY { get; set; }

        [Required]
        [Display(Name = "修改次數")]
        public int USER_GROUP_FUN_SERIAL_KEY { get; set; }

        [Required]
        [Display(Name = "使用者群組識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(12, ErrorMessage = "使用者群組識別碼不可超過12個字元")]
        public string USER_GROUP_KEY { get; set; }

        [Display(Name = "使用者群組代碼")]
        public string USER_GROUP_ID { get; set; }

        [Display(Name = "使用者群組名稱")]
        public string USER_GROUP_NAME { get; set; }

        [Display(Name = "使用者群組描述")]
        public string USER_GROUP_DESC { get; set; }
        [Required]
        [Display(Name = "功能識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(12, ErrorMessage = "功能識別碼不可超過12個字元")]
        public string FUNCTION_KEY { get; set; }

        [Display(Name = "功能代碼")]
        public string FUNCTION_ID { get; set; }

        [Display(Name = "功能名稱")]
        public string FUNCTION_NAME { get; set; }

        [Display(Name = "功能描述")]
        public string FUNCTION_DESC { get; set; }


        [Display(Name = "最後修改人員")]
        public string TRX_USER_NAME { get; set; }


        public virtual IPagination<SYS_B_USER_GROUP_FUNCTION> UserGroupFunctionList { get; set; }
    }
}
