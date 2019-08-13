using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemSetting.ServiceLayer.ViewModel
{
    public class SystemSettingBaseViewModel
	{
        [Display(Name = "系統編號")]
        public string SY_idno { get; set; }

        [Display(Name = "系統名稱")]
        public string SY_name { get; set; }
		        
        [Display(Name = "系統呈現名稱")]
        public string SY_show { get; set; }        
    }
}