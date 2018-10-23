using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.DataAccess.Base
{
    public class BaseTable
    {
        [StringLength(1, MinimumLength = 1)]
        [Display(Name = "資料狀態")]
        //[RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed")]
        [ScaffoldColumn(false)]
        public string ACTIVE { get; set; }

        [StringLength(19, MinimumLength = 19)]
        [Display(Name = "最後修改日期")]
        [ScaffoldColumn(false)]
        public string TRX_DATE { get; set; }

        [StringLength(12, MinimumLength = 12)]
        [Display(Name = "最後修改人員")]
        //[RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed")]
        [ScaffoldColumn(false)]
        public string TRX_USER_KEY { get; set; }

        [Display(Name = "最後修改人員次數")]
        //[RegularExpression(@"(\S)+", ErrorMessage = "White space is not allowed")]
        [ScaffoldColumn(false)]
        public int TRX_USER_SERIAL_KEY { get; set; }
    }
}
