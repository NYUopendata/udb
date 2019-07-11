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
        [Display(Name = "身份編號")]
        public string UK_idno { get; set; }

        [Display(Name = "身份")]
        public string UK_name { get; set; }
		      
        [Display(Name = "身份敘述")]
        public string UK_note { get; set; }

        [Display(Name = "UK_level_NO")]
        public string UK_level_NO { get; set; }

        [Display(Name = "UK_user")]
        public string UK_user { get; set; }

        [Display(Name = "UK_time")]
        public DateTime UK_time { get; set; }

      
	}
}