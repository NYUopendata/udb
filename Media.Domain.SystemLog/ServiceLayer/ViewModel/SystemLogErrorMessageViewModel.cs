using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemLog.ServiceLayer.ViewModel
{
    public class SystemLogErrorMessageViewModel
	{
		[Display(Name = "系統編號")]
		public string SY_idno { get; set; }

		[Display(Name = "錯誤編號")]
		public string LE_idno { get; set; }

		[Display(Name = "錯誤功能")]
		public string LE_source { get; set; }

		[Display(Name = "使用端位址")]
        public string LE_clip { get; set; }

        [Display(Name = "伺服器位址")]
        public string LE_svip { get; set; }

      
        [Display(Name = "使用瀏覽器")]
        public string LE_browser { get; set; }

        [Display(Name = "使用端系統")]
        public string LE_platform { get; set; }

        [Display(Name = "錯誤訊息")]
        public string LE_message { get; set; }

        [Display(Name = "錯誤堆疊")]
        public string LE_stackTrace { get; set; }

        [Display(Name = "異動人員")]
        public string UP_user { get; set; }

        [Display(Name = "異動時間")]
        public DateTime UP_time { get; set; }

        
    }
}