using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemLog.ServiceLayer.ViewModel
{
    public class SystemLogDownloadViewModel
	{
        [Display(Name = "系統編號")]
        public string SY_idno { get; set; }

        [Display(Name = "下載編號")]
        public int LD_idno { get; set; }
		        
        [Display(Name = "使用端位址")]
        public string LD_clip { get; set; }

        [Display(Name = "伺服器位址")]
        public string LD_svip { get; set; }

        [Display(Name = "下載種類")]
        public string LD_kind { get; set; }

        [Display(Name = "下載格式")]
        public string LD_form { get; set; }

        [Display(Name = "異動人員")]
        public string UP_user { get; set; }
      
        [Display(Name = "異動時間")]
        public DateTime UP_time { get; set; }

        
    }
}