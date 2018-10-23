using IP_Web.DataAccess.IP;
using IP_Web.Domain.Common.ViewModel;
using IP_Web.Extension.Pagination;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IP_Web.Service.System.ViewModel
{
    public class SysComboBoxListViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string COMBOBOX_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int COMBOBOX_SERIAL_KEY { get; set; }

        [Required]
        [Display(Name = "清單分類項目代碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string DATA_TYPE { get; set; }

        [Required]
        [Display(Name = "清單項目代碼")]
        public string DATA_ID { get; set; }

        [Required]
        [Display(Name = "清單項目名稱")]
        public string DATA_NAME { get; set; }

        [Required]
        [Display(Name = "排列順序")]
        [DataType(DataType.Text)]
        public int SORTING_CODE { get; set; }

        [Display(Name = "預設值")]
        public string DEFAULT_VALUE { get; set; }

        [Display(Name = "保留欄位")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string RESERVE { get; set; }

        public virtual IPagination<SSYS_COMBOBOX_LIST> ComboBoxlist { get; set; }
    }
}
