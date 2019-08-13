using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemAuthority.ServiceLayer.ViewModel
{
    public class SystemAuthorityIdentityFunctionViewModel
	{
        [Display(Name = "功能編號")]
        public string FD_idno { get; set; }

        [Display(Name = "權限類型編號")]
        public string UK_idno { get; set; }		      
          
	}
}