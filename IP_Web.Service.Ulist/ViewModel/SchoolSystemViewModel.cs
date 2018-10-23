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
    public class SchoolSystemViewModel: BaseViewModel
    {
        //系統定義學校PK 系統定義學院PK    系統定義學系PK 學系代碼（統計處代碼）	班別名稱 
        //    學制代碼    學制名稱 學位  畢業學分 一般修業年限  最高修業年限 學制狀態    學制異動類別 補充說明
        //        
        //
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int RPT_SEQ { get; set; }

        [Key]
        [Display(Name = "識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "識別碼為必填欄位")]
        public string DEP_DET_KEY { get; set; }

        [Display(Name = "資料修改次數")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "資料修改次數為必填欄位")]
        public int DEP_DET_SERIAL_KEY { get; set; }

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

        [Display(Name = "學系識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學系識別碼為必填欄位")]
        public string DEPARTMENT_KEY { get; set; }

        [Display(Name = "基本資料庫學制識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "基本資料庫學系識別碼為必填欄位")]
        public string CUSTOMIEZ_SYSTEM_ID { get; set; }

        [Display(Name = "學制識別碼")]
        [DataType(DataType.Text)]
        [Required(AllowEmptyStrings = false, ErrorMessage = "學系識別碼為必填欄位")]
        public string DEP_DET_ID { get; set; }

        [Display(Name = "班別名稱")]
        [DataType(DataType.Text)]
        public string DEP_CLASS_NAME { get; set; }

        [Display(Name = "學制名稱")]
        [DataType(DataType.Text)]
        public string DEP_DET_NAME { get; set; }

        [Display(Name = "學位")]
        [DataType(DataType.Text)]
        public string DEGREE { get; set; }

        [Display(Name = "最高畢業學分")]
        [DataType(DataType.Text)]
        public int MAX_REQUIRED_CREDIT { get; set; }

        [Display(Name = "畢業學分")]
        [DataType(DataType.Text)]
        public int REQUIRED_CREDIT { get; set; }

        [Display(Name = "最高修業年限")]
        [DataType(DataType.Text)]
        public decimal MAX_REQUIRED_YEAR { get; set; }

        [Display(Name = "修業年限")]
        [DataType(DataType.Text)]
        public decimal REQUIRED_YEAR { get; set; }

        [Display(Name = "補充說明")]
        [DataType(DataType.Text)]
        public decimal COMMENT { get; set; }

        [Display(Name = "學制狀態")]
        [DataType(DataType.Text)]
        public decimal STATUS { get; set; }
    }
}
