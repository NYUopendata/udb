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
    public class SysUserGroupViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string USER_GROUP_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int USER_GROUP_SERIAL_KEY { get; set; }

        [Required]
        [Display(Name = "使用者群組代碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(40, ErrorMessage = "使用者群組代碼不可超過40個字元")]
        public string USER_GROUP_ID { get; set; }

        [Required]
        [Display(Name = "使用者群組名稱")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(80, ErrorMessage = "使用者群組名稱不可超過80個字元")]
        public string USER_GROUP_NAME { get; set; }

        [Required]
        [Display(Name = "群組描述")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(200, ErrorMessage = "群組描述不可超過200個字元")]
        public string USER_GROUP_DESC { get; set; }

        public virtual IPagination<SYS_B_USER_GROUP> UserGrouplist { get; set; }
    }
}