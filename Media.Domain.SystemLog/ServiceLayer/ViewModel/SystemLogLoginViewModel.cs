using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemLog.ServiceLayer.ViewModel
{
    public class SystemLogLoginViewModel
	{
		[Display(Name = "系統編號")]
		public string SY_idno { get; set; }

		[Display(Name = "登入編號")]
        public int LL_idno { get; set; }

        [Display(Name = "登入帳號")]
        public string LL_lacc { get; set; }
		        
        //[Display(Name = "LL_lpwd")]
        //public string LL_lpwd { get; set; }

        [Display(Name = "伺服器位址")]
        public string LL_svip { get; set; }

        [Display(Name = "使用端位址")]
        public string LL_clip { get; set; }

        [Display(Name = "使用瀏覽器")]
        public string LL_brower { get; set; }

        [Display(Name = "使用端系統")]
        public string LL_plattform { get; set; }

        [Display(Name = "登入狀況")]
        public string LL_login { get; set; }

        [Display(Name = "登入時間")]
        public DateTime UP_time { get; set; }

        
    }
}