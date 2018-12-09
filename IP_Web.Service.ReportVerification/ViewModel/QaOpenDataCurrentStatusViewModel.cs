using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportVerification.ViewModel
{
    public class QaOpenDataCurrentStatusViewModel
    {
        [Display(Name = "學年")]
        [DataType(DataType.Text)]
        public int YEAR { get; set; }

        [Display(Name = "學期")]
        [DataType(DataType.Text)]
        public int SEMESTER { get; set; }

        [Display(Name = "作業階段")]
        [DataType(DataType.Text)]
        public string SECTION { get; set; }

        [Display(Name = "學校識別碼")]
        [DataType(DataType.Text)]
        public string UNIVERSITY_KEY { get; set; }

        [Display(Name = "學校統計處代碼")]
        [DataType(DataType.Text)]
        public string STAT_UNIVERSITY_ID { get; set; }

        [Display(Name = "學校名稱")]
        [DataType(DataType.Text)]
        public string UNIVERSITY_CHT_NAME { get; set; }

        [Display(Name = "已檢核數量")]
        [DataType(DataType.Text)]
        public int FINISH_COUNT { get; set; }

        [Display(Name = "未檢核數量")]
        [DataType(DataType.Text)]
        public int UNDONE_COUNT { get; set; }

        [Display(Name = "寄信通知次數")]
        [DataType(DataType.Text)]
        public int NOTIFY_COUNT { get; set; }

        [Display(Name = "是否已上傳檔案")]
        [DataType(DataType.Text)]
        public string HAVE_FILE { get; set; }

        [Display(Name = "是否完成")]
        [DataType(DataType.Text)]
        public string STATUS { get; set; }
    }
}