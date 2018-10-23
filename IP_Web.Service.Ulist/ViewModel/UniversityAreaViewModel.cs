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
    public class UniversityAreaViewModel : BaseViewModel
    {
        //系統定義學校PK 系統定義校區PK    校區分類 校區名稱    縣市別 縣市別代碼   
        //鄉鎮市區 郵遞區號    公函發送地 地址  電話區碼 電話號碼    分機號碼 傳真區碼    傳真號碼
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "識別碼為必填欄位")]
        public string UNIVERSITY_AREA_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數")]
        public string UNIVERSITY_AREA_SERIAL_KEY { get; set; }

        [Display(Name = "學校識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學校識別碼為必填欄位")]
        public string UNIVERSITY_KEY { get; set; }

        [Display(Name = "校區名稱")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "校區名稱為必填欄位")]
        public string AREA_NAME { get; set; }

        [Display(Name = "校區分類")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "校區分類為必填欄位")]
        public string UNIVERSITY_TYPE { get; set; }

        [Display(Name = "縣市別")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "縣市別為必填欄位")]
        public string COUNTY_ID { get; set; }

        [Display(Name = "郵遞區號")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "郵遞區號為必填欄位")]
        public string ADDRESS_NUMBER { get; set; }

        [Display(Name = "地址")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "地址為必填欄位")]
        public string ADDRESS { get; set; }

        [Display(Name = "電話區碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "地址為必填欄位")]
        public string AREA_PHONE_NUMBER { get; set; }

        [Display(Name = "電話號碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "電話號碼為必填欄位")]
        public string PHONE { get; set; }

        [Display(Name = "分機號碼")]
        [DataType(DataType.Text)]
        public string EXTENSION { get; set; }

        [Display(Name = "傳真區碼")]
        [DataType(DataType.Text)]
        public string AREA_FAX_NUMBER;

        [Display(Name = "傳真號碼")]
        [DataType(DataType.Text)]
        public string FAX { get; set; }

        [Display(Name = "學校網址")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學校網址為必填欄位")]
        public string WEB_ADDRESS { get; set; }

        [Display(Name = "公函發送地")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "公函發送地為必填欄位")]
        public string COL_OF_LEETER { get; set; }

    }
}
