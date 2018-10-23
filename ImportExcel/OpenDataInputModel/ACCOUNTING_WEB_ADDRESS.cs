using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class ACCOUNTING_WEB_ADDRESS
    {
        



        [Display(Name = "年度")]
        public string YEAR;
        [Display(Name = "識別碼")]
        public string WEB_ADDRESS_KEY;
        [Display(Name = "修改次數")]
        public int WEB_ADDRESS_SERIAL_KEY;
        [Display(Name = "總表識別碼")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;
        [Display(Name = "財務公告網址")]
        public string WEB_ADDRESS;
    }
}
