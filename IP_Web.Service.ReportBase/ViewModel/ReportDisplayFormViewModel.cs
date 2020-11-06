using IP_Web.Domain.Common.ViewModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IP_Web.Service.ReportBase.ViewModel
{
    public class ReportDisplayFormViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RPT_SEQ { get; set; }

        [Key]
        public int REPORT_DISPLAY_FORM_KEY { get; set; }

        [Display(Name = "表冊年度")]
         public int YEAR { get; set; }

        [Display(Name = "表冊代碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "表冊代碼為必填欄位")]
        public string REPORT_ID { get; set; }

        [Display(Name = "表冊名稱")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "表冊名稱為必填欄位")]
        public string REPORT_NAME { get; set; }

        [Display(Name = "使用版本")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "使用版本為必填欄位")]
        public string VERSION { get; set; }

        [Display(Name = "欄位代碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "欄位代碼為必填欄位")]
        public string SHEET_COLUMN { get; set; }

        [Display(Name = "欄位名稱")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "欄位名稱為必填欄位")]
        public string SHEET_HEADER { get; set; }

        [Display(Name = "欄位順序")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "表冊順序為必填欄位")]
        [RegularExpression("^\\+?[1-9][0-9]*$", ErrorMessage = "只能輸入非0的正整數 ")]
        [DataType(DataType.Text)]
        public int SHEET_SEQ { get; set; }

        [Display(Name = "狀態")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "狀態為必填欄位")]
        public string STATUS { get; set; }
    }
}