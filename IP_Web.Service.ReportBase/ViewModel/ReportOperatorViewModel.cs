using IP_Web.Domain.Common.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportBase.ViewModel
{
    public class ReportOperatorViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RPT_SEQ { get; set; }

        [Key]
        public string REPORT_OPERATOR_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int REPORT_OPERATOR_SERIAL_KEY { get; set; }

        [Display(Name = "表冊對應識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "表冊對應識別碼為必填欄位")]
        public string REPORT_DISPLAY_KEY { get; set; }

        [Display(Name = "表冊代碼")]
        [DataType(DataType.Text)]
        public string REPORT_ID { get; set; }

        [Display(Name = "表冊名稱")]
        [DataType(DataType.Text)]
        public string REPORT_NAME { get; set; }

        [Display(Name = "操作者識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "操作者識別碼為必填欄位")]
        public string OPERATOR_KEY { get; set; }

        [Display(Name = "學校代碼")]
        [DataType(DataType.Text)]
        public string OPERATOR_ID { get; set; }

        [Display(Name = "學校名稱")]
        [DataType(DataType.Text)]
        public string OPERATOR_NAME { get; set; }

        public string USER_KEY { get; set; }

        public string USER_ID { get; set; }

        public string USER_NAME { get; set; }

        [Display(Name = "操作者分類")]
        [DataType(DataType.Text)]
        public string OPERATOR_TYPE { get; set; }

        [Display(Name = "操作者身份")]
        [DataType(DataType.Text)]
        public string OPERATOR_STATUS { get; set; }

        [Display(Name = "表冊順序")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "表冊順序為必填欄位")]
        [RegularExpression("^\\+?[1-9][0-9]*$", ErrorMessage = "只能輸入非0的正整數 ")]
        [DataType(DataType.Text)]
        public int REPORT_SEQ { get; set; }
    }
}