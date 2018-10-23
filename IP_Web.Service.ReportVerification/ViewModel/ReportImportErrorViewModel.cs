using IP_Web.DataAccess.IP;
using IP_Web.Domain.Common.ViewModel;
using IP_Web.Extension.Pagination;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportVerification.ViewModel
{
    public class ReportImportErrorViewModel: BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "識別碼為必填欄位")]
        public string IMPORT_ERROR_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
        public int IMPORT_ERROR_SERIAL_KEY { get; set; }

        [Display(Name = "學校識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學校識別碼為必填欄位")]
        public string UNIVERSITY_KEY { get; set; }

        [Display(Name = "資料庫表格名稱")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料庫表格名稱為必填欄位")]
        public string TABLE_NAME { get; set; }

        [Display(Name = "錯誤資料識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "錯誤資料識別碼為必填欄位")]
        public string DATA_KEY { get; set; }

        [Display(Name = "錯誤表冊識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "錯誤表冊識別碼為必填欄位")]
        public string ERROR_DATA_FORM { get; set; }

        [Display(Name = "錯誤代碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "錯誤代碼為必填欄位")]
        public string ERROR_DATA_KIND { get; set; }

        [Display(Name = "備註說明")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "備註說明為必填欄位")]
        public string COMMENT { get; set; }
    }
}
