using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
//    
//
//DATA_SOURCE
//RPT_MST_KEY
//UNIVERSITY_KEY
//SERVICE_KIND
//HAVE_LICENSE
//COUNSELOR
//EMPLOYMENT_COUNSELOR

    //輔導人員統計表
    public class SIRD_EMPLOYMENT_COUNSELOR: BaseInputModel
    {
        [Display(Name = "學年度")]
        public string YEAR;
        [Display(Name = "學期")]
        public string SEMESTER;
        [Display(Name = "識別碼")]
        public string EMPLOYMENT_COUNSELOR_KEY;
        [Display(Name = "修改次數")]
        public int EMPLOYMENT_COUNSELOR_SERIAL_KEY;
        [Display(Name = "總表識別碼")]
        public string RPT_MST_KEY;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;

        public string UniversityName { get; set; }
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;
        [Display(Name = "專任、兼任")]
        public string SERVICE_KIND;
        [Display(Name = "是否具專業證照")]
        public string HAVE_LICENSE;
        [Display(Name = "輔導人員數")]
        public int COUNSELOR;
        [Display(Name = "就業輔導人員數")]
        public int EMPLOYMENT_COUNSELOR;
    }
}
