
using IP_Web.Domain.Common.ViewModel;
using IP_Web.Extension.Pagination;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportBase.ViewModel
{
    public class ReportGroupViewModel: BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RPT_SEQ { get; set; }
        [Key]
        public string REPORT_GROUP_KEY { get; set; }
        [Display(Name = "修改次數")]
        public int REPORT_GROUP_SERIAL_KEY { get; set; }

        [Required]
        [Display(Name = "群組分類")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(40, ErrorMessage = "群組分類不可超過40個字元")]
        public string GROUP_TYPE { get; set; }

        [Display(Name = "分類代碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "分類代碼為必填欄位")]
        public string GROUP_ID { get; set; }
        [Display(Name = "分類名稱")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "分類名稱為必填欄位")]
        public string GROUP_NAME { get; set; }
        [Display(Name = "分類描述")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "分類描述為必填欄位")]
        public string GROUP_DESC { get; set; }
        [Display(Name = "分類順序")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "分類順序為必填欄位")]
        [RegularExpression("^\\+?[1-9][0-9]*$", ErrorMessage = "只能輸入非0的正整數 ")]
        [DataType(DataType.Text)]
        public int GROUP_SEQ { get; set; }

        //public RptGeoupInfo RptGeoupInfo { get { return new RptGeoupInfo(); } }
    }
}
