using Infrastructure.UI.Pagination;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Common.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.ViewModel
{
    public class SqcmUniversityViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        public int ID { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string QC_ENTITY_KEY { get; set; }

        [Required]
        [Display(Name = "修改次數")]
        public int QC_ENTITY_SERIAL_KEY { get; set; }

        [Display(Name = "檢測類型")]
        [MaxLength(10, ErrorMessage = "檢測類型不可超過10個字元")]
        public string QC_TYPE { get; set; }

        [Display(Name = "檢測類型名稱")]
        public string QC_TYPE_NAME { get; set; }

        [Display(Name = "學校輸入資料類型")]
        [MaxLength(10, ErrorMessage = "學校輸入資料類型不可超過10個字元")]
        public string UNIVERSITY_DATA_TYPE { get; set; }

        [Display(Name = "輸入資料類型名稱")]
        public string UNIVERSITY_DATA_TYPE_NAME { get; set; }

        [Display(Name = "學校識別碼")]
        [MaxLength(12, ErrorMessage = "學校識別碼不可超過12個字元")]
        public string UNIVERSITY_KEY { get; set; }

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID { get; set; }

        [Display(Name = "學校名稱")]
        public string UNIVERSITY_NAME { get; set; }

        [Display(Name = "學校修改次數")]
        public int UNIVERSITY_SERIAL_KEY { get; set; }

        [Display(Name = "工單識別碼")]
        [MaxLength(12, ErrorMessage = "工單識別碼不可超過12個字元")]
        public string WORK_KEY { get; set; }

        [Display(Name = "工單修改次數")]
        public int WORK_SERIAL_KEY { get; set; }

        [Display(Name = "目前站別識別碼")]
        [MaxLength(12, ErrorMessage = "目前站別識別碼不可超過12個字元")]
        public string STEP_KEY { get; set; }

        [Display(Name = "目前站別代碼")]
        public string STEP_ID { get; set; }

        [Display(Name = "目前站別名稱")]
        public string STEP_NAME { get; set; }

        [Display(Name = "工單修改次數")]
        public int STEP_SERIAL_KEY { get; set; }

        [Display(Name = "檢驗人員識別碼")]
        [MaxLength(12, ErrorMessage = "檢驗人員識別碼不可超過12個字元")]
        public string QC_USER_KEY { get; set; }

        [Display(Name = "檢驗人員帳號")]
        public string QC_USER_ID { get; set; }

        [Display(Name = "檢驗人員名稱")]
        public string QC_USER_NAME { get; set; }

        [Display(Name = "檢驗人員修改次數")]
        public int QC_USER_SERIAL_KEY { get; set; }

        [Display(Name = "檢驗時間")]
        [MaxLength(19, ErrorMessage = "檢驗時間不可超過19個字元")]
        public string QC_DATE { get; set; }

        [Display(Name = "最後修改人員名稱")]
        public string TRX_USER_NAME { get; set; }

        public virtual IPagination<SQCM_UNIVERSITY> SqcmUniversityList { get; set; }
    }
}