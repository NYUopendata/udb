using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemMaintainance.ServiceLayer.ViewModel
{
    public class SystemMaintainanceContentTypeViewModel
	{
        [Display(Name = "內容類型編號")]
        public string PT_idno { get; set; }

        [Display(Name = "內容類型編號")]
        public string PT_name { get; set; }
	}
}