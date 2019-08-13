using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemAuthority.ServiceLayer.ViewModel
{
    public class SystemAuthorityFunctionViewModel
	{
        [Display(Name = "系統編號")]
        public string SY_idno { get; set; }

        [Display(Name = "功能編號")]
        public string FD_idno { get; set; }

        /// <summary>
        /// 學校識別碼
        /// </summary>
        [Display(Name = "功能從屬")]
        public string FD_with { get; set; }

        [Display(Name = "功能名稱")]
        public string FD_name { get; set; }

        [Display(Name = "功能連結")]
        public string FD_link { get; set; }

        [Display(Name = "功能圖標")]
        public string FD_icon { get; set; }

        [Display(Name = "建立人員")]
        public string AD_user { get; set; }

        [Display(Name = "異動人員")]
        public string UP_user { get; set; }

        [Display(Name = "建立時間")]
        public DateTime AD_time { get; set; }

        [Display(Name = "異動時間")]
        public DateTime UP_time { get; set; }
       
    }
}