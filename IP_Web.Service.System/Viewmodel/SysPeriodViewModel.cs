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
    public class SysPeriodViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string PERIOD_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int PERIOD_SERIAL_KEY { get; set; }

        [Required]
        [Display(Name = "學年度")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [DataType(DataType.Text)]
        public int YEAR { get; set; }

        [Required]
        [Display(Name = "學期")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [DataType(DataType.Text)]
        public int SEMESTER { get; set; }

        public virtual IPagination<SYS_B_PERIOD> Periodlist { get; set; }
    }
}