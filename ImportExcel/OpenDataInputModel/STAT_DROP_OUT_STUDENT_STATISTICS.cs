using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    /// <summary>
    /// 學生退學人數統計表
    /// </summary>
    public class STAT_DROP_OUT_STUDENT_STATISTICS: BaseInputModel
    {
        public STAT_DROP_OUT_STUDENT_STATISTICS()
        {
            DetailFactor = new List<FactorCount>();
        }
        [Display(Name = "學年度")]
        public string YEAR;
        [Display(Name = "學期")]
        public string SEMESTER;
        [Display(Name = "識別碼")]
        public string DROP_OUT_KEY;
        [Display(Name = "修改次數")]
        public int DROP_OUT_SERIAL_KEY;
        [Display(Name = "總表識別碼")]
        public string RPT_MST_KEY;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;
        [Display(Name = "學系代碼")]
        public string DEPARTMENT_ID;
        [Display(Name = "學系名稱")]
        public string DEPARTMENT_NAME;
        [Display(Name = "等級別")]
        public string LEVEL;
        [Display(Name = "日夜別")]
        public string DNS;
        [Display(Name = "性別")]
        public string GENDER;
        [Display(Name = "班次")]
        public string CLASS;
        

        public List<FactorCount> DetailFactor;
    }
}
