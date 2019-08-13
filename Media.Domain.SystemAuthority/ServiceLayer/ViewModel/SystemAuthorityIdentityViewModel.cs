using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemAuthority.ServiceLayer.ViewModel
{
    public class SystemAuthorityIdentityViewModel
	{
        [Display(Name = "權限類型編號")]
        public string UK_idno { get; set; }

        [Display(Name = "權限類型名稱")]
        public string UK_name { get; set; }
		      
        [Display(Name = "權限類型說明")]
        public string UK_note { get; set; }

        [Display(Name = "權限類型等級")]
        public string UK_level_NO { get; set; }

        [Display(Name = "異動人員")]
        public string UK_user { get; set; }

        [Display(Name = "異動時間")]
        public DateTime UK_time { get; set; }

      
	}
}