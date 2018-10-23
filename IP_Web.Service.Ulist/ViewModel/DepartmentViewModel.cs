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
    public class DepartmentViewModel : BaseViewModel
    {
        //學年度 系統定義學校PK    系統定義學院PK 系統定義學系PK    領域代碼 學門代碼    
        //    學類代碼 學系代碼    學系名稱 電子郵件    電話區碼 電話號碼    分機號碼 傳真區碼    傳真號碼 學系網址
        //        RPT_MST_KEY
        //CUSTOMIEZ_DEPARTMENT_ID
        //DEPARTMENT_ID
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "識別碼為必填欄位")]
        public string DEPARTMENT_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
        public int DEPARTMENT_SERIAL_KEY { get; set; }

        [Display(Name = "期數識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "期數識別碼為必填欄位")]
        public string RPT_MST_KEY { get; set; }

        [Display(Name = "學年度")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學年度為必填欄位")]
        public int YEAR { get; set; }

        [Display(Name = "基本資料庫學校代碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "基本資料庫學校代碼為必填欄位")]
        public string CUSTOMIEZ_UNIVERSITY_ID { get; set; }

        [Display(Name = "基本資料庫學院識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "基本資料庫學院識別碼為必填欄位")]
        public string CUSTOMIEZ_COLLEGE_ID { get; set; }

        [Display(Name = "基本資料庫學系識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "基本資料庫學系識別碼為必填欄位")]
        public string CUSTOMIEZ_DEPARTMENT_ID { get; set; }

        [Display(Name = "統計處學系代碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "統計處學系代碼為必填欄位")]
        public string DEPARTMENT_ID { get; set; }

        [Display(Name = "學系名稱")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學系名稱為必填欄位")]
        public string DEPARTMENT_NAME { get; set; }

        [Display(Name = "電子信箱")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "電子信箱為必填欄位")]
        public string E_MAIL { get; set; }

        [Display(Name = "電話區碼")]
        [DataType(DataType.Text)]
        public string AREA_PHONE_NUMBER { get; set; }

        [Display(Name = "電話號碼")]
        [DataType(DataType.Text)]
        public string PHONE { get; set; }

        [Display(Name = "分機")]
        [DataType(DataType.Text)]
        public string EXTENSION { get; set; }

        [Display(Name = "傳真號碼")]
        [DataType(DataType.Text)]
        public string AREA_FAX_NUMBER { get; set; }

        [Display(Name = "傳真")]
        [DataType(DataType.Text)]
        public string FAX { get; set; }

        [Display(Name = "學系網址")]
        [DataType(DataType.Text)]
        public string WEB_ADDRESS { get; set; }

        [Display(Name = "匯入時間")]
        [DataType(DataType.Text)]
        public string IMPORT_TYPE { get; set; }
    }
}
