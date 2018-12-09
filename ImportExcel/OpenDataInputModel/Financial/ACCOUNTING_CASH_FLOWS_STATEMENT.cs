using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    /// <summary>
    /// 公立學校可用資金、本年度現金增減情形
    /// </summary>
    public class ACCOUNTING_CASH_FLOWS_STATEMENT : BaseInputModel
    {
        [Display(Name = "年度")]
        public int YEAR;

        [Display(Name = "識別碼")]
        public string CASH_FLOWS_KEY;

        [Display(Name = "修改次數")]
        public int CASH_FLOWS_SERIAL_KEY;

        [Display(Name = "總表識別碼")]
        public string YEAR_TYPE;

        [Display(Name = "資料來源")]
        public string DATA_SOURCE;

        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;

        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;

        [Display(Name = "學校可用資金")]
        public decimal AVAILABLE_FUNDS;

        [Display(Name = "業務活動之淨現金流入")]
        public decimal BUSINESS;

        [Display(Name = "投資活動之淨現金流入")]
        public decimal INVESTMENT;

        [Display(Name = "融資活動之淨現金流入")]
        public decimal FINANCING;

        [Display(Name = "匯率變動影響數")]
        public decimal REMITTANCE_SPREAD;

        [Display(Name = "合計")]
        public decimal TOTAL;
    }
}