using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class ACCOUNTING_PRIVATE_ALL_INCOMES
    {
        public ACCOUNTING_PRIVATE_ALL_INCOMES()
        {
            IncomesList = new List<Incomes>();
        }

        [Display(Name = "年度")]
        public int YEAR;
        [Display(Name = "識別碼")]
        public string PRIVATE_ALL_INCOMES_KEY;
        [Display(Name = "修改次數")]
        public int PRIVATE_ALL_INCOMES_SERIAL_KEY;
        [Display(Name = "總表識別碼")]
        public string YEAR_TYPE;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;

        public List<Incomes> IncomesList { get; set; }
    }

    public class Incomes
    {
        [Display(Name = "收入種類")]
        public string INCOMES_TYPE;
        [Display(Name = "金額")]
        public decimal NT;
        [Display(Name = "比例")]
        public decimal PERCENT;
    }
}
