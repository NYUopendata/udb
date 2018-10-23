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

namespace IP_Web.Service.System.ViewModel
{
    public class SysFunctionViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "識別碼為必填欄位")]
        public string FUNCTION_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
        public int FUNCTION_SERIAL_KEY { get; set; }

        [Display(Name = "功能代碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "功能代碼為必填欄位")]
        public string FUNCTION_ID { get; set; }

        [Display(Name = "功能名稱")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "功能名稱為必填欄位")]
        public string FUNCTION_NAME { get; set; }

        [Display(Name = "功能描述")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "功能描述為必填欄位")]
        public string FUNCTION_DESC { get; set; }

        [Display(Name = "功能類型")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "功能類型為必填欄位")]
        public string FUNCTION_TYPE { get; set; }

        [Display(Name = "節點類型")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "節點類型為必填欄位")]
        public string ROOT_TYPE { get; set; }

        [Display(Name = "父階功能識別碼")]
        [DataType(DataType.Text)]
        //[Required(AllowEmptyStrings = false, ErrorMessage = "父階功能識別碼為必填欄位")]
        public string FATHER_FUNCTION_KEY { get; set; }

        [Display(Name = "排列序號")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "排列序號為必填欄位")]
        public string SEQUENCE { get; set; }

        [Display(Name = "是否為子項目")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "是否為子項目為必填欄位")]
        public string SUB_ITEM { get; set; }

        [Display(Name = "控制器名稱")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "控制器名稱為必填欄位")]
        public string CONTROLLER { get; set; }

        [Display(Name = "動作名稱")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "動作名稱為必填欄位")]
        public string ACTION { get; set; }

        public string ROUTEVALUE { get; set; }

        public virtual IPagination<SYS_B_FUNCTION> Functionlist { get; set; }

    }
}
