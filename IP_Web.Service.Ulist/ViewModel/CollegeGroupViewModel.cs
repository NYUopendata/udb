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
    public class CollegeGroupViewModel : BaseViewModel
    {
        //        COLLEGE_KEY
        //DEPARTMENT_KEY
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "識別碼為必填欄位")]
        public string COLLEGE_GROUP_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
        public int COLLEGE_GROUP_SERIAL_KEY { get; set; }

        [Display(Name = "學院識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學院識別碼為必填欄位")]
        public string COLLEGE_KEY { get; set; }

        [Display(Name = "學院名稱")]
        [DataType(DataType.Text)]
        public string COLLEGE_NAME { get; set; }


        [Display(Name = "學系識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學系識別碼為必填欄位")]
        public string DEPARTMENT_KEY { get; set; }

        [Display(Name = "學系名稱")]
        [DataType(DataType.Text)]
        public string DEPARTMENT_NAME { get; set; }

    }
}
