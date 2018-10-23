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
    public class UniversityViewModel: BaseViewModel
    {
        //        學年度 系統定義學校PK	"學校代碼
        //"	學校中文名稱	學校英文名稱	國私立	學校類別	學校網址	學校簡史

        //        
        //
        //
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "學校識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學校識別碼為必填欄位")]
        public string UNIVERSITY_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
        public int UNIVERSITY_SERIAL_KEY { get; set; }

        [Display(Name = "學年度")]
        [DataType(DataType.Text)]
        //[Required(AllowEmptyStrings = false, ErrorMessage = "學年度為必填欄位")]
        public int YEAR { get; set; }

        [Display(Name = "期數識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "期數識別碼為必填欄位")]
        public string RPT_MST_KEY { get; set; }

        [Display(Name = "基本資料庫學校代碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "基本資料庫學校代碼為必填欄位")]
        public string CUSTOMIEZ_UNIVERSITY_ID { get; set; }

        [Display(Name = "公私立")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "公私立為必填欄位")]
        public string UNIVERSITY_KIND { get; set; }

        [Display(Name = "體制")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "體制為必填欄位")]
        public string UNIVERSITY_TYPE { get; set; }

        [Display(Name = "分類")]
        [DataType(DataType.Text)]
        public string UNIVERSITY_SORT { get; set; }

        [Display(Name = "統計處學校代碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "統計處學校代碼為必填欄位")]
        public string UNIVERSITY_ID { get; set; }

        [Display(Name = "學校名稱")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學校名稱為必填欄位")]
        public string UNIVERSITY_NAME { get; set; }

        [Display(Name = "簡稱")]
        [DataType(DataType.Text)]
        public string SHORT_NAME { get; set; }

        [Display(Name = "學校英文名稱")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學校英文名稱為必填欄位")]
        public string ENGLISH_NAME { get; set; }

        [Display(Name = "學校網址")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學校網址為必填欄位")]
        public string WEB_ADDRESS { get; set; }

        [Display(Name = "學校簡史")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學校簡史為必填欄位")]
        public string COMMENT { get; set; }

        [Display(Name = "匯入時間")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "匯入時間為必填欄位")]
        public string IMPORT_TYPE { get; set; }
    }
}
