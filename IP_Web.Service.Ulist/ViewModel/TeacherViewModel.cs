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
    public class TeacherViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RPT_SEQ { get; set; }

        [Display(Name = "學年度")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學年度為必填欄位")]
        public int YEAR { get; set; }

        [Key]
        [Display(Name = "教師識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "教師識別碼為必填欄位")]
        public string TEACHER_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
        public int TEACHER_SERIAL_KEY { get; set; }

        [Display(Name = "學年度識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學年度識別碼為必填欄位")]
        public string RPT_MST_KEY { get; set; }

        [Display(Name = "基本資料庫教師識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "基本資料庫教師識別碼為必填欄位")]
        public string CUSTOMIEZ_TEACHER_ID { get; set; }

        [Display(Name = "教師分類")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "教師分類為必填欄位")]
        public string TEACHER_TYPE { get; set; }

        [Display(Name = "教師姓名")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "教師姓名為必填欄位")]
        public string TEACHER_NAME { get; set; }

        [Display(Name = "職稱")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "職稱為必填欄位")]
        public string JOB_TITLE { get; set; }

        [Display(Name = "聘書職級")]
        [DataType(DataType.Text)]
        public string RANK { get; set; }

        [Display(Name = "單位")]
        [DataType(DataType.Text)]
        public string ORGAN { get; set; }

        [Display(Name = "學術專長及研究")]
        [DataType(DataType.Text)]
        public string EXPERTISE { get; set; }

        [Display(Name = "最高學歷學校")]
        [DataType(DataType.Text)]
        public string EDUCATION_SCHOOL { get; set; }

        [Display(Name = "最高學歷學系")]
        [DataType(DataType.Text)]
        public string EDUCATION_DEPARTMENT { get; set; }

        [Display(Name = "學位")]
        [DataType(DataType.Text)]
        public string EDUCATION_RANK { get; set; }

        [Display(Name = "單位識別碼")]
        [DataType(DataType.Text)]
        public string OFFICE { get; set; }

        [Display(Name = "電話區碼")]
        [DataType(DataType.Text)]
        public string AREA_PHONE_NUMBER { get; set; }

        [Display(Name = "電話號碼")]
        [DataType(DataType.Text)]
        public string PHONE { get; set; }

        [Display(Name = "分機")]
        [DataType(DataType.Text)]
        public string EXTENSION { get; set; }

        [Display(Name = "傳真區碼")]
        [DataType(DataType.Text)]
        public string AREA_FAX_NUMBER { get; set; }

        [Display(Name = "傳真號碼")]
        [DataType(DataType.Text)]
        public string FAX { get; set; }

        [Display(Name = "電子郵件")]
        [DataType(DataType.Text)]
        public string EMAIL { get; set; }

        [Display(Name = "借調")]
        [DataType(DataType.Text)]
        public string TRANSFER { get; set; }

        [Display(Name = "匯入時間")]
        [DataType(DataType.Text)]
        public string IMPORT_TYPE { get; set; }
    }
}
