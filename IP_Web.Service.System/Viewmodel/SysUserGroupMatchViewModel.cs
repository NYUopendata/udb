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
    public class SysUserGroupMatchViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string USER_GROUP_MATCH_KEY { get; set; }

        [Required]
        [Display(Name = "修改次數")]
        public int USER_GROUP_MATCH_SERIAL_KEY { get; set; }

        [Required]
        [Display(Name = "使用者代碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(12, ErrorMessage = "使用者代碼不可超過12個字元")]
        public string USER_KEY { get; set; }

        [Display(Name = "帳號")]
        public string USER_ID { get; set; }

        [Display(Name = "使用者名稱")]
        public string USER_NAME { get; set; }

        [Display(Name = "職稱")]
        public string JOB_TITLE { get; set; }

        [Required]
        [Display(Name = "使用者群組代碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(12, ErrorMessage = "使用者群組代碼不可超過12個字元")]
        public string USER_GROUP_KEY { get; set; }

        public virtual IPagination<SYS_B_USER_GROUP_MATCH> UserGroupMatchlist { get; set; }
    }
}