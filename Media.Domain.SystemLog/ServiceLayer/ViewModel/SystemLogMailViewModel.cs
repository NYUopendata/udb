using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemLog.ServiceLayer.ViewModel
{
    public class SystemLogMailViewModel
	{
        [Display(Name = "系統編號")]
        public string SY_idno { get; set; }

        [Display(Name = "郵寄編號")]
        public int LM_idno { get; set; }
		        
        [Display(Name = "使用端位址")]
        public string LM_clip { get; set; }

        [Display(Name = "伺服器位址")]
        public string LM_svip { get; set; }

        [Display(Name = "郵寄伺服器")]
        public string LM_smpt { get; set; }

        [Display(Name = "郵寄種類")]
        public string LM_kind { get; set; }

		[Display(Name = "郵寄狀況")]
		public string LM_type { get; set; }

		[Display(Name = "異動人員")]
        public string UP_user { get; set; }
      
        [Display(Name = "異動時間")]
        public DateTime UP_time { get; set; }

        
    }
}