using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class ACCOUNTING_FINANCIAL_SITUATION
    {
        public ACCOUNTING_FINANCIAL_SITUATION()
        {
            SituationList = new List<Situation>();
        }

        [Display(Name = "年度")]
        public int YEAR;
        [Display(Name = "識別碼")]
        public string FINANCIAL_SITUATION_KEY;
        [Display(Name = "修改次數")]
        public int FINANCIAL_SITUATION_SERIAL_KEY;
        [Display(Name = "總表識別碼")]
        public string YEAR_TYPE;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;
        [Display(Name = "再查範圍")]
        public string AUDIT_RANGE;
        [Display(Name = "查核結果")]
        public string RESULT;
        [Display(Name = "備註")]
        public string COMMENT;

        public List<Situation> SituationList { get; set; }
    }

    public class Situation
    {
        [Display(Name = "查核狀況")]
        public string SITUATION;
        [Display(Name = "原因")]
        public string FACTOR;
        [Display(Name = "件數")]
        public int COUNT;
    }
}
