using IP_Web.DataAccess.IP;
using IP_Web.Domain.Common.ViewModel;
using IP_Web.Extension.Pagination;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.ViewModel
{
    public class SysSystemDetailViewModel : BaseViewModel
    {
        [Key]
        [Display(Name = "識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "識別碼為必填欄位")]
        public string SYSTEM_DET_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
        public int SYSTEM_DET_SERIAL_KEY { get; set; }


        //[Required]
        [Display(Name = "體制")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "體制為必填欄位")]
        [MaxLength(40, ErrorMessage = "體制不可超過40個字元")]
        public string UNIVERSITY_TYPE { get; set; }

        //[Display(Name = "體制")]
        //[DataType(DataType.Text)]
        //[Required(AllowEmptyStrings = false, ErrorMessage = "體制為必填欄位")]
        //public string UNIVERSITY_TYPE;

        [Display(Name = "學制代碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學制代碼為必填欄位")]
        public string SCHOOL_SYSTEM { get; set; }

        [Display(Name = "學制名稱")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學制名稱為必填欄位")]
        public string SYSTEM_NAME { get; set; }

        [Display(Name = "日夜間")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "日夜間為必填欄位")]
        public string SYSTEM_TYPE { get; set; }

        [Display(Name = "學位代碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學位代碼為必填欄位")]
        public string DATA_ID { get; set; }

        [Display(Name = "統計處日夜別")]
        [DataType(DataType.Text)]
        public string STATIC_DNS { get; set; }

        [Display(Name = "統計處等級別")]
        [DataType(DataType.Text)]
        public string STATIC_LEVEL { get; set; }

        [Display(Name = "基本資料庫代碼")]
        [DataType(DataType.Text)]
        public string DATABASE_DATA_CODE { get; set; }

        [Display(Name = "排序")]
        [DataType(DataType.Text)]
        public int SORTING { get; set; }

        public virtual IPagination<SYS_SYSTEM_DET> SysSystemDetaillist { get; set; }
    }
}
