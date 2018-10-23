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
    public class UniversityDetailViewModel : BaseViewModel
    {
        //系統定義學校PK 統計處學校代碼 學校名稱 學校沿革    年月
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "識別碼為必填欄位")]
        public string DETAIL_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
        public int DETAIL_SERIAL_KEY { get; set; }

        [Display(Name = "學校識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學校識別碼為必填欄位")]
        public string UNIVERSITY_KEY { get; set; }

        [Display(Name = "基本資料庫學校代碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "基本資料庫學校代碼為必填欄位")]
        public string CUSTOMIEZ_UNIVERSITY_ID { get; set; }

        [Display(Name = "統計處學校代碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "統計處學校代碼為必填欄位")]
        public string UNIVERSITY_ID { get; set; }

        [Display(Name = "制度分類")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "制度分類為必填欄位")]
        public string MODFIY_TYPE { get; set; }

        [Display(Name = "年月")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "年月為必填欄位")]
        public string DATE { get; set; }

        [Display(Name = "備註")]
        [DataType(DataType.Text)]
        public string COMMENT { get; set; }


    }
}
