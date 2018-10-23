using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.ExternalInputModel
{
    public class MonthlyOfQuotasForSpecialPersonnel
    {
        public string SPECIAL_PERSONNEL_KEY { get; set; }
        public int SPECIAL_PERSONNEL_SERIAL_KEY { get; set; }
        public string YEAR { get; set; }
        public string SEMESTER { get; set; }
        public string RPT_MST_KEY { get; set; }
        public string UNIVERSITY_ID { get; set; }
        public string UNIVERSITY_NAME { get; set; }
        public string UNIVERSITY_KEY { get; set; }
        public int DATA_YEAR { get; set; }
        public int DATA_MONTH { get; set; }
        public int SUM_OF_EMPLOYEES { get; set; }
        public int SUM_OF_ASSISTANTS { get; set; }
        public int SHOULD_BE_HIRED { get; set; }
        public int HAS_BEEN_HIRED { get; set; }
        public int FEE_PAYABLE { get; set; }
    }
}
