using IP_Web.Domain.Common.Interface;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Domain.Common.ViewModel
{
    public class NoticeViewModel : BaseViewModel
    {
        [Display(Name = "識別碼")]
        [Key]
        public string NOTICE_KEY { get; set; }

        [Display(Name = "網站系統")]
        public string WEB_SITE { get; set; }

        [Display(Name = "公告標題")]
        public string NOTICE_TITLE { get; set; }

        [Display(Name = "啟事敬辭")]
        public string CONTENT_TITLE { get; set; }

        [Display(Name = "內容")]
        public string NOTICE_CONTENT { get; set; }

        [Display(Name = "敬祝語")]
        public string REGARDS { get; set; }

        [Display(Name = "單位")]
        public string UNIT { get; set; }

        //[Display(Name = "最後修改日期")]
        //public string TRX_DATE { get; set; }

        [Display(Name = "最後修改人員")]
        public string USER_NAME { get; set; }
    }
}