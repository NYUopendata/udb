using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel
{
    public class SIRD_RESEARCH_AUTHORIZATION_STATISTICS : BaseInputModel
    {
        public SIRD_RESEARCH_AUTHORIZATION_STATISTICS()
        {
            AuthorizationList = new List<Authorization>();
        }
        [Display(Name = "學年度")]
        public int YEAR;
        [Display(Name = "學期")]
        public string SEMESTER;
        [Display(Name = "識別碼")]
        public string RESEARCH_AUTH_KEY;
        [Display(Name = "修改次數")]
        public int RESEARCH_AUTH_SERIAL_KEY;
        [Display(Name = "資料來源")]
        public string DATA_SOURCE;
        [Display(Name = "學校代碼")]
        public string UNIVERSITY_ID;
        [Display(Name = "學校識別碼")]
        public string UNIVERSITY_KEY;

        public List<Authorization> AuthorizationList { get; set; }
    }

    public class Authorization
    {
        [Display(Name = "審查國家")]
        public string INVESTIGATE;
        [Display(Name = "授權分類")]
        public string TYPE;
        [Display(Name = "已授權之專利數與新品種數合計")]
        public int COUNT;
    }
}
