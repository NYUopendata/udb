using IP_Web.Domain.Common.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportVerification.ViewModel
{
    public class QaOpenDataStatAuditNotifyViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        public string AUDIT_NOTIFY_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        public int AUDIT_NOTIFY_SERIAL_KEY { get; set; }

        [Display(Name = "期數識別碼")]
        public string PERIOD_KEY { get; set; }

        [Display(Name = "學年度")]
        public int YEAR { get; set; }

        [Display(Name = "學期")]
        public int SEMESTER { get; set; }

        [Display(Name = "作業階段")]
        public string SECTION { get; set; }

        [Display(Name = "學校識別碼")]
        public string UNIVERSTIY_KEY { get; set; }

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }

        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }

        [Display(Name = "寄件類型")]
        public string ITEM_TYPE { get; set; }

        [Display(Name = "次數")]
        public int NOTIFY_COUNT { get; set; }

        [Display(Name = "備註")]
        public string COMMENT { get; set; }
    }
}