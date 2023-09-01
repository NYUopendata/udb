using IP_Web.Domain.Common.ViewModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IP_Web.Service.ReportBase.ViewModel
{
    public class ReportDisplayViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RPT_SEQ { get; set; }

        [Key]
        public string REPORT_DISPLAY_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int REPORT_DISPLAY_SERIAL_KEY { get; set; }

        [Display(Name = "群組對應識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "群組對應識別碼為必填欄位")]
        public string REPORT_GROUP_KEY { get; set; }

        [Display(Name = "群組分類識別碼")]
        [DataType(DataType.Text)]
        public string REPORT_GROUP_ID { get; set; }

        [Display(Name = "群組分類名稱")]
        [DataType(DataType.Text)]
        public string REPORT_GROUP_NAME { get; set; }

        [Display(Name = "表冊代碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "表冊代碼為必填欄位")]
        public string REPORT_ID { get; set; }

        [Display(Name = "表冊名稱")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "表冊名稱為必填欄位")]
        public string REPORT_NAME { get; set; }

        [Display(Name = "表冊描述")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "表冊描述為必填欄位")]
        public string REPORT_DESC { get; set; }

        [Display(Name = "聯絡窗口")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "聯絡窗口為必填欄位")]
        public string CONTACT { get; set; }

        [Display(Name = "聯絡電話")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "聯絡電話為必填欄位")]
        public string CONTACT_PHONE { get; set; }

        [Display(Name = "資料來源")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料來源為必填欄位")]
        public string REPORT_SOURCE { get; set; }

        [Display(Name = "表冊使用狀態")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "是否呈現於資訊公開為必填欄位")]
        public string DISPLAY_ON_OPENDATA { get; set; }

        [Display(Name = "表冊收集時間")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "表冊收集時間為必填欄位")]
        public string COLLECTION_TIME { get; set; }

        [Display(Name = "表冊順序")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "表冊順序為必填欄位")]
        [RegularExpression("^\\+?[1-9][0-9]*$", ErrorMessage = "只能輸入非0的正整數 ")]
        [DataType(DataType.Text)]
        public int REPORT_SEQ { get; set; }
 
        [Display(Name = "跳行")]
        public string LINE_WRAP { get; set; }

        [Display(Name = "學年度")]
        public string DATA_YEAR { get; set; }
    }
}