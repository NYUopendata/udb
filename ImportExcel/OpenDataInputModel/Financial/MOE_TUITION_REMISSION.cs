using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class MOE_TUITION_REMISSION
    {
        public MOE_TUITION_REMISSION()
        {
            TuitionRemissionTypeList = new List<TuitionRemissionType>();
        }

        [Display(Name = "學年度")]
        public string YEAR;
        [Display(Name = "學期")]
        public string SEMESTER;
        [Display(Name = "識別碼")]
        public string TUITION_REMISSION_KEY;
        [Display(Name = "修改次數")]
        public int TUITION_REMISSION_SERIAL_KEY;
        [Display(Name = "總表識別碼")]
        public string RPT_MST_KEY;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;

        public List<TuitionRemissionType> TuitionRemissionTypeList { get; set; }
    }

    public class TuitionRemissionType
    {
        [Display(Name = "身份")]
        public string KIND;
        [Display(Name = "分類")]
        public string TYPE;
        [Display(Name = "性別")]
        public string GENDER;
        [Display(Name = "人數")]
        public int COUNT;
        [Display(Name = "金額")]
        public int DOLLAR;
    }
}
