using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class ACCOUNTING_FINANCIAL_RATIO
    {
        public ACCOUNTING_FINANCIAL_RATIO()
        {
            RatioTypeList = new List<RatioType>();
        }
        [Display(Name = "年度")]
        public int YEAR;
        [Display(Name = "識別碼")]
        public string FINANCIAL_RATIO_KEY;
        [Display(Name = "修改次數")]
        public int FINANCIAL_RATIO_SERIAL_KEY;
        [Display(Name = "總表識別碼")]
        public string YEAR_TYPE;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;
        [Display(Name = "分類項目")]
        public string ITEM;

        public List<RatioType> RatioTypeList { get; set; }


    }
    public class RatioType
    {
        [Display(Name = "比率分類")]
        public string RATIO_TYPE;
        [Display(Name = "燈號")]
        public string LIGHT;
        [Display(Name = "比率")]
        public decimal RATIO;
    }
}
