using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemLog.ServiceLayer.ViewModel
{
    public class SystemLogOperationViewModel
	{
        [Display(Name = "OL_SID")]
        public int OL_SID { get; set; }

        [Display(Name = "UP_user")]
        public string UP_user { get; set; }
		        
        [Display(Name = "OL_Type")]
        public string OL_Type { get; set; }

        [Display(Name = "UD_idno")]
        public string UD_idno { get; set; }

        [Display(Name = "OL_Description")]
        public string OL_Description { get; set; }

        [Display(Name = "OL_Sys_Note")]
        public string OL_Sys_Note { get; set; }

        [Display(Name = "UP_IP")]
        public string UP_IP { get; set; }
      
        [Display(Name = "異動時間")]
        public DateTime UP_time { get; set; }

        
    }
}