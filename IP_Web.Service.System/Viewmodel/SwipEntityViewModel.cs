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
    public class SwipEntityViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        public int ID { get; set; }

        [Display(Name = "識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string ENTITY_KEY { get; set; }

        [Display(Name = "學年度")]
        public int Year { get; set; }

        [Display(Name = "學期")]
        public int Semester { get; set; }

        private string _ImportType;

        [Display(Name = "作業階段")]
        public string ImportType
        {
            get
            {
                switch (_ImportType)
                {
                    case "FIRST":
                        return "第一次匯入";

                    case "SECOND":
                        return "第二次匯入";

                    default:
                        return _ImportType;
                }
            }
            set { _ImportType = value; }
        }

        [Required]
        [Display(Name = "修改次數")]
        public int ENTITY_SERIAL_KEY { get; set; }

        [Display(Name = "資料代碼")]
        [MaxLength(40, ErrorMessage = "資料名稱不可超過40個字元")]
        public string ENTITY_ID { get; set; }

        [Display(Name = "學校體制順位")]
        public int UNIVERSITY_SEQ { get; set; }

        [Display(Name = "資料名稱")]
        [MaxLength(50, ErrorMessage = "資料名稱不可超過50個字元")]
        public string ENTITY_NAME { get; set; }

        [Display(Name = "資料狀態")]
        [MaxLength(20, ErrorMessage = "資料狀態不可超過20個字元")]
        public string ENTITY_STATUS { get; set; }

        [Display(Name = "資料分類")]
        [MaxLength(20, ErrorMessage = "資料分類不可超過20個字元")]
        public string ENTITY_TYPE { get; set; }

        [Display(Name = "流程識別碼")]
        [MaxLength(12, ErrorMessage = "流程識別碼不可超過12個字元")]
        public string FLOW_KEY { get; set; }

        [Display(Name = "流程修改次數")]
        public int FLOW_SERIAL_KEY { get; set; }

        [Display(Name = "工單識別碼")]
        [MaxLength(12, ErrorMessage = "工單識別碼不可超過12個字元")]
        public string WORK_KEY { get; set; }

        [Display(Name = "目前站別識別碼")]
        [MaxLength(12, ErrorMessage = "目前站別識別碼不可超過12個字元")]
        public string STEP_KEY { get; set; }

        [Display(Name = "目前站別代碼")]
        public string STEP_ID { get; set; }

        [Display(Name = "目前站別名稱")]
        public string STEP_NAME { get; set; }

        [Display(Name = "備註")]
        [MaxLength(200, ErrorMessage = "備註不可超過200個字元")]
        public string COMMENT { get; set; }

        public string TRX_USER_NAME { get; set; }

        [Display(Name = "檢驗人員數量")]
        public int QC_USER_COUNT { get; set; }

        [Display(Name = "預計數量")]
        public int PLAN_COUNT { get; set; }

        [Display(Name = "完工數量")]
        public int FINISH_COUNT { get; set; }

        public virtual IPagination<SWIP_ENTITY> SwipEntityList { get; set; }
    }
}