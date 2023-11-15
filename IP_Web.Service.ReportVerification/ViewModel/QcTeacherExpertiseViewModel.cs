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
    public class QcTeacherExpertiseViewModel: BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Display(Name = "序號")]
        public int ID { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "識別碼為必填欄位")]
        public string QC_TEACHER_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
        public int QC_TEACHER_SERIAL_KEY { get; set; }

        [Display(Name = "期數識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "期數識別碼為必填欄位")]
        public string PERIOD_KEY { get; set; }

        [Display(Name = "學年度")]
        public int YEAR { get; set; }

        [Display(Name = "學期")]
        public int SEMESTER { get; set; }

        [Display(Name = "學校識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學校識別碼為必填欄位")]
        public string UNIVERSITY_KEY { get; set; }

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }

        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }

        [Display(Name = "單位名稱")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "單位名稱為必填欄位")]
        public string UNIT_NAME { get; set; }

        [Display(Name = "教師識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "教師識別碼為必填欄位")]
        public string TEACHER_KEY { get; set; }

        [Display(Name = "教師姓名")]
        public string TEACHER_NAME { get; set; }

        [Display(Name = "學術專長")]
        public string EXPERTISE { get; set; }

        [Display(Name = "學術專長歷史資料")]
        public string HIS_EXPERTISE { get; set; }

        [Display(Name = "是否驗證")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "是否驗證為必填欄位")]
        public string CHECK_STATUS { get; set; }

        [Display(Name = "教師資料來源")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "是否驗證為必填欄位")]
        public string DATA_SOURCE { get; set; }

        public string TrxUser { get; set; }
    }
}
