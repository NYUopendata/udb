using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Media.Domain.SystemLog.ServiceLayer.ViewModel
{
    public class SystemLogErrorMessageViewModel
	{
        [Display(Name = "cip")]
        public string LE_clip { get; set; }

        [Display(Name = "sip")]
        public string LE_svip { get; set; }

        /// <summary>
        /// 學校識別碼
        /// </summary>
        [Display(Name = "LE_source")]
        public string LE_source { get; set; }

        [Display(Name = "browser")]
        public string LE_browser { get; set; }

        [Display(Name = "platform")]
        public string LE_platform { get; set; }

        [Display(Name = "message")]
        public string LE_message { get; set; }

        [Display(Name = "stackTrace")]
        public string LE_stackTrace { get; set; }

        [Display(Name = "UpdateUser")]
        public string UP_user { get; set; }

        [Display(Name = "UpdateTime")]
        public DateTime UP_time { get; set; }

        
    }
}