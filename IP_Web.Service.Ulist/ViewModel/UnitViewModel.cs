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
    public class UnitViewModel : BaseViewModel
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "識別碼為必填欄位")]
        public string UNIT_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
        public int UNIT_SERIAL_KEY { get; set; }

        [Display(Name = "學校資料識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學校資料識別碼為必填欄位")]
        public string UNIVERSITY_KEY { get; set; }

        [Display(Name = "資料庫單位識別碼")]
        [DataType(DataType.Text)]
        public string CUSTOMIEZ_UNIT_ID { get; set; }

        [Display(Name = "單位名稱")]
        [DataType(DataType.Text)]
        public string UNIT_NAME { get; set; }

        [Display(Name = "單位類別")]
        [DataType(DataType.Text)]
        public string UNIT_TYPE { get; set; }

        [Display(Name = "電子郵件")]
        [DataType(DataType.Text)]
        public string E_MAIL { get; set; }

        [Display(Name = "傳真區碼")]
        [DataType(DataType.Text)]
        public string AREA_FAX_NUMBER { get; set; }

        [Display(Name = "傳真號碼")]
        [DataType(DataType.Text)]
        public string FAX { get; set; }

        [Display(Name = "電話區碼")]
        [DataType(DataType.Text)]
        public string AREA_PHONE_NUMBER { get; set; }

        [Display(Name = "電話號碼")]
        [DataType(DataType.Text)]
        public string PHONE { get; set; }

        [Display(Name = "分機號碼")]
        [DataType(DataType.Text)]
        public string EXTENSION { get; set; }

        [Display(Name = "網址")]
        [DataType(DataType.Text)]
        public string WEB_ADDRESS { get; set; }

        [Display(Name = "獨立聘任")]
        [DataType(DataType.Text)]
        public string INDEPENDENT_ENGAGE { get; set; }

        [Display(Name = "獨立研究")]
        [DataType(DataType.Text)]
        public string INDEPENDENT_RESEARCH { get; set; }

    }
}
