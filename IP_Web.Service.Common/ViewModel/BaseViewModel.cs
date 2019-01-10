using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Common.ViewModel
{
    public abstract class BaseViewModel
    {
        [Display(Name = "資料狀態")]
        public string ACTIVE { get; set; }
        [Display(Name = "交易類別")]
        public string TRX_MODE { get; set; }
        [Display(Name = "修改日期")]
        public string TRX_DATE { get; set; }
        [Display(Name = "最後修改人員")]
        public string TRX_USER_KEY { get; set; }
        [Display(Name = "最後修改次數")]
        public int TRX_USER_SERIAL_KEY { get; set; }
        [Display(Name = "IP")]
        public string LOCAL_HOST_IP { get; set; }
        [Display(Name = "電腦名稱")]
        public string LOCAL_HOST_NAME { get; set; }
    }
}