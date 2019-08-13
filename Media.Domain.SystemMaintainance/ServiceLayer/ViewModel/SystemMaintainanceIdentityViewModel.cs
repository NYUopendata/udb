using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemMaintainance.ServiceLayer.ViewModel
{
    public class SystemMaintainanceIdentityViewModel
	{
        [Display(Name = "身分編號")]
        public string PR_idno { get; set; }

        [Display(Name = "身分名稱")]
        public string PR_name { get; set; }
    }
}