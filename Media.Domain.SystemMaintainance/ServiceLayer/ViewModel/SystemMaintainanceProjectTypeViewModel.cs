using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemMaintainance.ServiceLayer.ViewModel
{
    public class SystemMaintainanceProjectTypeViewModel
	{
        [Display(Name = "內容類型編號")]
        public string PD_idno { get; set; }

        [Display(Name = "網站選項編號")]
        public string PT_idno { get; set; }
    }
}