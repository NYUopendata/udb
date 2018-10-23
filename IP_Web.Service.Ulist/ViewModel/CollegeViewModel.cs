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
    public class CollegeViewModel : BaseViewModel
    {
        //學年度 系統定義學校PK    系統定義學院PK 學院名稱
        //        UNIVERSITY_KEY
        //
        //
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "識別碼為必填欄位")]
        public string COLLEGE_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
        public int COLLEGE_SERIAL_KEY { get; set; }

        [Display(Name = "學年度")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學年度為必填欄位")]
        public int YEAR { get; set; }
        [Display(Name = "學校識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學校識別碼為必填欄位")]
        public string UNIVERSITY_KEY { get; set; }
        [Display(Name = "學院識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學院識別碼為必填欄位")]
        public string CUSTOMIEZ_COLLEGE_ID { get; set; }
        [Display(Name = "學院名稱")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學院名稱為必填欄位")]
        public string COLLEGE_NAME { get; set; }

    }
}
