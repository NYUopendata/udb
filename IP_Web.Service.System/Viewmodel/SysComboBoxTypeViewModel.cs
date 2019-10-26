using Infrastructure.UI.Pagination;
using IP_Web.DataAccess.IP;
using IP_Web.Domain.Common.ViewModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IP_Web.Service.System.ViewModel
{
    public class SysComboBoxTypeViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string COMBOBOX_TYPE_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int COMBOBOX_TYPE_SERIAL_KEY { get; set; }

        [Required]
        [Display(Name = "選單分類代碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string DATA_TYPE { get; set; }

        [Required]
        [Display(Name = "選單分類名稱")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string DATA_TYPE_NAME { set; get; }

        [Required]
        [Display(Name = "是否可顯示於選單中")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string DATA_TYPE_DISPLAN { get; set; }

        [Display(Name = "碼長")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "匯入格式順序為必填欄位")]
        [RegularExpression("^\\+?[1-9][0-9]*$", ErrorMessage = "只能輸入非0的正整數 ")]
        [DataType(DataType.Text)]
        public int DATA_LENGTH { get; set; }

        [Display(Name = "預留欄位")]
        public string RESERVE { get; set; }

        [Display(Name = "清單項目")]
        public virtual IPagination<SSYS_COMBOBOX_LIST_TYPE> ComboBoxType { get; set; }
    }
}