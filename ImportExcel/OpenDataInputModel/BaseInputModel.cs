using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public abstract class BaseInputModel
    {
        [Display(Name = "本表是否有資料")]
        public string HAVE_DATA { get; set; }
        [Display(Name = "資料狀態")]
        public string ACTIVE { get; set; }
        [Display(Name = "修改日期")]
        public string TRX_DATE { get; set; }
        [Display(Name = "最後修改人員")]
        public string TRX_USER_KEY { get; set; }
        [Display(Name = "最後修改次數")]
        public int TRX_USER_SERIAL_KEY { get; set; }
    }
}
