using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemLog.ServiceLayer.ViewModel
{
    public class SystemLogLoginViewModel
	{
        [Display(Name = "id")]
        public int LL_idno { get; set; }

        [Display(Name = "sip")]
        public string LL_lacc { get; set; }
		        
        [Display(Name = "LL_lpwd")]
        public string LL_lpwd { get; set; }

        [Display(Name = "LL_svip")]
        public string LL_svip { get; set; }

        [Display(Name = "LL_clip")]
        public string LL_clip { get; set; }

        [Display(Name = "LL_brower")]
        public string LL_brower { get; set; }

        [Display(Name = "LL_plattform")]
        public string LL_plattform { get; set; }

        [Display(Name = "LL_login")]
        public string LL_login { get; set; }

        [Display(Name = "UpdateTime")]
        public DateTime UP_time { get; set; }

        
    }
}