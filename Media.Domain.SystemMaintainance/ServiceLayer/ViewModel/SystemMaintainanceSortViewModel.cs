using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemMaintainance.ServiceLayer.ViewModel
{
    public class SystemMaintainanceSortViewModel
	{
        [Display(Name = "分類編號")]
        public string PS_idno { get; set; }

        [Display(Name = "分類名稱")]
        public string PS_name { get; set; }
   
    }
}