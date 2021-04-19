using Infrastructure.UI.Pagination;
using IP_Web.DataAccess.IP;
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
    public class SysUserViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string USER_KEY { get; set; }

        [Display(Name = "修改次數")]
        public int USER_SERIAL_KEY { get; set; }

        [Required]
        [Display(Name = "使用者帳號")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(40, ErrorMessage = "使用者帳號不可超過40個字元")]
        public string USER_ID { get; set; }

        [Required]
        [Display(Name = "使用者名稱")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(80, ErrorMessage = "使用者名稱不可超過80個字元")]
        public string USER_NAME { get; set; }

        [Required]
        [Display(Name = "職稱")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(40, ErrorMessage = "職稱不可超過40個字元")]
        public string JOB_TITLE { get; set; }

        [Display(Name = "單位代碼")]
        //[RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(8, ErrorMessage = "單位代碼不可超過8個字元")]
        public string ORGAN_ID { get; set; }

        [Display(Name = "單位名稱")]
        //[RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(40, ErrorMessage = "單位名稱不可超過40個字元")]
        public string ORGAN_NAME { get; set; }

        [Required]
        [Display(Name = "密碼")]
        //[RegularExpression("^\\+?[1-9][0-9]*$", ErrorMessage = "只能輸入非0的正整數 ")]
        //[MinLength(8, ErrorMessage = "密碼不可少於8個字元")]
        //[MaxLength(40, ErrorMessage = "密碼不可超過40個字元")]
        [DataType(DataType.Text)]
        public string PASSWORD { get; set; }

        [Display(Name = "新密碼")]
        //[RegularExpression("^\\+?[1-9][0-9]*$", ErrorMessage = "只能輸入非0的正整數 ")]
        //[MinLength(8, ErrorMessage = "密碼不可少於8個字元")]
        //[MaxLength(40, ErrorMessage = "密碼不可超過40個字元")]
        [DataType(DataType.Text)]
        public string NewPassWord { get; set; }

        [Display(Name = "確認新密碼")]
        //[RegularExpression("^\\+?[1-9][0-9]*$", ErrorMessage = "只能輸入非0的正整數 ")]
        //[MinLength(8, ErrorMessage = "密碼不可少於8個字元")]
        //[MaxLength(40, ErrorMessage = "密碼不可超過40個字元")]
        [DataType(DataType.Text)]
        public string ConfirmPassWord { get; set; }

        [Required]
        [Display(Name = "密碼")]
        //[RegularExpression("^\\+?[1-9][0-9]*$", ErrorMessage = "只能輸入非0的正整數 ")]
        //[MinLength(8, ErrorMessage = "密碼不可少於8個字元")]
        //[MaxLength(40, ErrorMessage = "密碼不可超過40個字元")]
        [DataType(DataType.Text)]
        public string PWD { get; set; }

        [Display(Name = "電子郵件")]
        [MaxLength(100, ErrorMessage = "電子郵件不可超過100個字元")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string E_MAIL { get; set; }

        [Display(Name = "電話號碼")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(40, ErrorMessage = "電話號碼不可超過40個字元")]
        public string TELEPHONE { get; set; }

        [Display(Name = "電話分機")]
        [MaxLength(40, ErrorMessage = "電話分機不可超過40個字元")]
        public string EXTENSION { get; set; }

        [Display(Name = "IP位址")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MinLength(7, ErrorMessage = "IP位址不可少於7個字元")]
        [MaxLength(15, ErrorMessage = "IP位址不可超過15個字元")]
        public string IP_ADR { get; set; }

        [Display(Name = "手機號碼")]
        //[RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        [MaxLength(40, ErrorMessage = "手機號碼不可超過40個字元")]
        public string MOBILE_PHONE { get; set; }

        [Display(Name = "初次登入")]
        [RegularExpression(@"(\S)+", ErrorMessage = "不可空白")]
        public string FIRST_TIME { get; set; }

        [Display(Name ="錯誤次數")]
        public int ERROR_TIMES { get; set; }

        public virtual IPagination<SYS_B_USER> Userlist { get; set; }
    }
}