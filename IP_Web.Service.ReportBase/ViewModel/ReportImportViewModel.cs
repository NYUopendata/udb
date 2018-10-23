using IP_Web.Domain.Common.ViewModel;
using IP_Web.Extension.Pagination;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IP_Web.Service.ReportBase.ViewModel
{
    public class ReportImportViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RPT_SEQ { get; set; }

        [Key]
        public string REPORT_IMPORT_KEY { get; set; }
        [Display(Name = "修改次數")]
        public int REPORT_IMPORT_SERIAL_KEY { get; set; }
        [Display(Name = "匯入格式代碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "匯入格式代碼為必填欄位")]
        public string REPORT_ID { get; set; }
        [Display(Name = "匯入格式名稱")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "匯入格式名稱為必填欄位")]
        public string REPORT_NAME { get; set; }
        [Display(Name = "匯入格式描述")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "匯入格式描述為必填欄位")]
        public string REPORT_DESC { get; set; }
        [Display(Name = "匯入格式順序")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "匯入格式順序為必填欄位")]
        [RegularExpression("^\\+?[1-9][0-9]*$", ErrorMessage = "只能輸入非0的正整數 ")]
        [DataType(DataType.Text)]
        public int REPORT_SEQ { get; set; }
    }
}
