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
        [Display(Name = "SY_idno")]
        public string SY_idno { get; set; }

        [Display(Name = "FD_idno")]
        public string FD_idno { get; set; }

        /// <summary>
        /// 學校識別碼
        /// </summary>
        [Display(Name = "FD_with")]
        public string FD_with { get; set; }

        [Display(Name = "功能")]
        public string FD_name { get; set; }

        [Display(Name = "FD_link")]
        public string FD_link { get; set; }

        [Display(Name = "FD_icon")]
        public string FD_icon { get; set; }

        [Display(Name = "AD_user")]
        public string AD_user { get; set; }

        [Display(Name = "UP_user")]
        public string UP_user { get; set; }

        [Display(Name = "AD_time")]
        public DateTime AD_time { get; set; }

        [Display(Name = "UP_time")]
        public DateTime UP_time { get; set; }
       
    }
}