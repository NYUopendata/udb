using IP_Web.Domain.Common.ViewModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.Ulist.ViewModel
{
    public class DepartmentTeacherGroupViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "識別碼為必填欄位")]
        public string DEP_TEA_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
        public int DEP_TEA_SERIAL_KEY { get; set; }

        [Display(Name = "學系識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學系識別碼為必填欄位")]
        public string DEPARTMENT_KEY { get; set; }

        [Display(Name = "教師識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "教師為必填欄位")]
        public string TEACHER_KEY { get; set; }

        [Display(Name = "專兼任")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "專兼任為必填欄位")]
        public string REGULAR { get; set; }
    }
}
