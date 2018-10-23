using IP_Web.Domain.Common.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.System.ViewModel
{
    public class SysFileViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "識別碼為必填欄位")]
        public string FILE_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
        public int FILE_SERIAL_KEY { get; set; }

        [Display(Name = "資料繫結識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料繫結識別碼為必填欄位")]
        public string DATA_KEY { get; set; }

        [Display(Name = "檔案代碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "檔案代碼為必填欄位")]
        public string FILE_ID { get; set; }

        [Display(Name = "檔案名稱")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "檔案名稱為必填欄位")]
        public string FILE_NAME { get; set; }

        [Display(Name = "檔案路徑")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "檔案路徑為必填欄位")]
        public string FILE_PATH { get; set; }
        [Display(Name = "檔案大小")]
        [Required(AllowEmptyStrings = false, ErrorMessage = "檔案大小為必填欄位")]
        public int FILE_SIZE { get; set; }
    }
}
