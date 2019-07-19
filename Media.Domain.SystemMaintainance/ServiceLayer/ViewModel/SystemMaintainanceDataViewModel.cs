using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemMaintainance.ServiceLayer.ViewModel
{
    public class SystemMaintainanceDataViewModel
	{
        [Display(Name = "選項大類編號")]
        public string PG_idno { get; set; }

        [Display(Name = "網站選項編號")]
        public string PD_idno { get; set; }
		        
        [Display(Name = "網站選項名稱")]
        public string PD_name { get; set; }

        [Display(Name = "網站選項排序")]
        public int PD_sort { get; set; }	     

        
    }
}