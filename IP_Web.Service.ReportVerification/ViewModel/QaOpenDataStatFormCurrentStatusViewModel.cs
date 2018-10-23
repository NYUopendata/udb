using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportVerification.ViewModel
{
    public class QaOpenDataStatFormCurrentStatusViewModel
    {
        [Display(Name = "學校識別碼")]
        public string UniverstiyKey { get; set; }
        [Display(Name = "統計處學校代碼")]
        public string UniverstiyID { get; set; }

        [Display(Name = "學校名稱")]
        public string UniverstiyName { get; set; }

        [Display(Name = "資訊公開數據檢核作業狀態")]
        [DataType(DataType.Text)]
        public string Status { get; set; }
        [Display(Name = "已完成數量")]
        public int FinishCount { get; set; }
        [Display(Name = "未完成數量")]
        public int UndoneCount { get; set; }
    }
}
