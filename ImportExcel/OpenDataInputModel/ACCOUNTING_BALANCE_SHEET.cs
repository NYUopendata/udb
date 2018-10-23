using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    /// <summary>
    /// 負債占資產比例比率
    /// </summary>
    public class ACCOUNTING_BALANCE_SHEET: BaseInputModel
    {
        [Display(Name = "年度")]
        public int YEAR;
        [Display(Name = "識別碼")]
        public string BALANCE_SHEET_KEY;
        [Display(Name = "修改次數")]
        public int BALANCE_SHEET_SERIAL_KEY;
        [Display(Name = "總表識別碼")]
        public string YEAR_TYPE;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;
        [Display(Name = "負債金額")]
        public decimal LIABILITIES;
        [Display(Name = "資產金額")]
        public decimal ASSETS;
        [Display(Name = "比例")]
        public decimal BALANCE_PERCENT;

        





    }
}
