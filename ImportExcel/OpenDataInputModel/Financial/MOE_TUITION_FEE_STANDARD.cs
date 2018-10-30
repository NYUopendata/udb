using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class MOE_TUITION_FEE_STANDARD
    {

        public MOE_TUITION_FEE_STANDARD()
        {
            ClassificationList = new List<Classification>();
        }
        [Display(Name = "學年度")]
        public string YEAR;
        [Display(Name = "學期")]
        public string SEMESTER;
        [Display(Name = "識別碼")]
        public string TUITION_FEE_STANDARD_KEY;
        [Display(Name = "修改次數")]
        public int TUITION_FEE_STANDARD_SERIAL_KEY;
        [Display(Name = "總表識別碼")]
        public string RPT_MST_KEY;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;
        
        public List<Classification> ClassificationList { get; set; }
    }

    public class Classification
    {
        [Display(Name = "學科分類")]
        public string CLASSIFICATION;
        [Display(Name = "收費棟準")]
        public string FEE;
    }
}
