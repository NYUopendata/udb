using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemMaintainance.ServiceLayer.ViewModel
{
    public class SystemMaintainanceGroupViewModel
	{
        [Display(Name = "選項大類編號")]
        public string PG_idno { get; set; }

        [Display(Name = "選項大類名稱")]
        public string PG_name { get; set; }
		        
        [Display(Name = "選項大類排序")]
        public int PG_sort { get; set; }
    
    }
}