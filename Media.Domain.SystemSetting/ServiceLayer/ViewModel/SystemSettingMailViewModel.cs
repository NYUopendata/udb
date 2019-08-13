using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemSetting.ServiceLayer.ViewModel
{
    public class SystemSettingMailViewModel
	{
        [Display(Name = "系統編號")]
        public string SY_idno { get; set; }

        [Display(Name = "系統對應位址")]
        public string SY_ipv4 { get; set; }

        /// <summary>
        /// 學校識別碼
        /// </summary>
        [Display(Name = "系統位址類型")]
        public string SY_kind { get; set; }

        [Display(Name = "郵寄伺服器")]
        public string SY_smpt_domain { get; set; }

        [Display(Name = "郵寄伺服器埠")]
        public string SY_smpt_port { get; set; }

        [Display(Name = "郵寄伺服器帳號")]
        public string SY_smpt_account { get; set; }

        [Display(Name = "郵寄伺服器密碼")]
        public string SY_smpt_password { get; set; }      

        
    }
}