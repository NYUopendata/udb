using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class ACCOUNTING_BALANCE_OF_PAYMENTS
    {
        [Display(Name = "年度")]
        public int YEAR;

        [Display(Name = "識別碼")]
        public string BALANCE_PAYMENTS_KEY;

        [Display(Name = "修改次數")]
        public int BALANCE_PAYMENTS_SERIAL_KEY;

        [Display(Name = "總表識別碼")]
        public string YEAR_TYPE;

        [Display(Name = "資料來源")]
        public string DATA_SOURCE;

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;

        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;

        [Display(Name = "各項收入")]
        public decimal INCOME;

        [Display(Name = "各項支出")]
        public decimal EXPENDITURE;

        [Display(Name = "本期餘絀")]
        public decimal SURPLUS_OR_DEFICIT;

        [Display(Name = "累積餘絀")]
        public decimal ACCUMULATED_PROFIT_AND_LOSS;
    }
}