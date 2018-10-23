using IP_Web.Domain.Common.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportVerification.ViewModel
{
    public class QcTExpertiseErrorViewModel: BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Display(Name = "序號")]
        public int ID { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [DataType(DataType.Text)]
        [StringLength(12, ErrorMessage = "識別碼字串長度不可超出12個字元")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "識別碼為必填欄位")]
        public string EXPERTISE_ERROR_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
        [Range(0, int.MaxValue, ErrorMessage = "請輸入數字")]
        public int EXPERTISE_ERROR_SERIAL_KEY { get; set; }

        [Display(Name = "教師識別碼")]
        [DataType(DataType.Text)]
        [StringLength(12, ErrorMessage = "教師識別碼字串長度不可超出12個字元")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "教師識別碼為必填欄位")]
        public string TEACHER_KEY { get; set; }

        [Display(Name = "錯誤欄位識別碼")]
        [DataType(DataType.Text)]
        [StringLength(12, ErrorMessage = "錯誤欄位識別碼字串長度不可超出12個字元")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "錯誤欄位識別碼為必填欄位")]
        public string ERROR_COLUMN { get; set; }

        [Display(Name = "錯誤欄位")]
        public string ERROR_COLUMN_NAME { get; set; }

        [Display(Name = "錯誤識別碼")]
        [DataType(DataType.Text)]
        [StringLength(12, ErrorMessage = "錯誤識別碼字串長度不可超出12個字元")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "錯誤識別碼為必填欄位")]
        public string ERROR_ID { get; set; }

        [Display(Name = "錯誤名稱")]
        public string ERROR_NAME { get; set; }

        [Display(Name = "備註")]
        [DataType(DataType.Text)]
        [StringLength(200, ErrorMessage = "備註字串長度不可超出200個字元")]
        public string COMMENT { get; set; }

        [Display(Name = "最後修改人員")]
        public string TRX_USER_NAME { get; set; }


    }

    public class ValidationErrorMessageCombine
    {

        public static string ColumnValueStringLength1
        {
            get { return ValidationErrorMessageCombine.ColumnValueStringLength("123", 12); }
        }

        public static string ColumnValueStringLength(string column,int limit)
        {
            return string.Format("{0}欄位字串長度不可超出200個字元", column, limit);
        }
    }
}
