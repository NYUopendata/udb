using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class SIRD_DELAY_GRADUATION_STATISTICS
    {
        public SIRD_DELAY_GRADUATION_STATISTICS()
        {
            FactorList = new List<Factor>();
        }


        [Display(Name = "學年度")]
        public string YEAR;
        [Display(Name = "學期")]
        public string SEMESTER;
        [Display(Name = "識別碼")]
        public string DELAY_GRADUATION_KEY;
        [Display(Name = "修改次數")]
        public int DELAY_GRADUATION_SERIAL_KEY;
        [Display(Name = "總表識別碼")]
        public string RPT_MST_KEY;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;
        [Display(Name = "學院名稱")]
        public string COLLAGE_NAME;
        [Display(Name = "國際標準學科代碼")]
        public string ISCED_ID;
        [Display(Name = "學系代碼")]
        public string DEPARTMENT_ID;
        [Display(Name = "學系名稱")]
        public string DEPARTMENT_NAME;
        [Display(Name = "學制代碼")]
        public string SYSTEM_ID;
        [Display(Name = "性別")]
        public string GENDER;
        [Display(Name = "狀態")]
        public string STATUS;
        [Display(Name = "修業年限")]
        public string DELAY_TIME;

        public List<Factor> FactorList { get; set; }
    }

    public class Factor
    {
        [Display(Name = "因素")]
        public string FACTOR;
        [Display(Name = "人數")]
        public int COUNT;
    }
}
