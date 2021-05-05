using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    /// <summary>
    /// 學雜費占總收入比率
    /// </summary>
    public class ACCOUNTING_TUITIONS_FEES_INCOME: BaseInputModel
    {
        [Display(Name = "年度")]
        public int YEAR;
        [Display(Name = "識別碼")]
        public string INCOME_KEY;
        [Display(Name = "修改次數")]
        public int INCOME_SERIAL_KEY;
        [Display(Name = "總表識別碼")]
        public string YEAR_TYPE;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;
        [Display(Name = "學雜費收入")]
        public decimal TUITION_INCOME;
        [Display(Name = "總收入")]
        public decimal TOTAL_INCOME;
        [Display(Name = "比例")]
        public decimal INCOME_PERCENT;
    }
}
