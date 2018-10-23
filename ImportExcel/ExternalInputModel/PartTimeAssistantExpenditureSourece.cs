using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.ExternalInputModel
{
    public class PartTimeAssistantExpenditureSourece
    {
        public string EXPENDITURE_SOURCE_KEY { get; set; }
        public int EXPENDITURE_SOURCE_SERIAL_KEY { get; set; }
        public string YEAR { get; set; }
        public string SEMESTER { get; set; }
        public string RPT_MST_KEY { get; set; }
        public string UNIVERSITY_ID { get; set; }
        public string UNIVERSITY_NAME { get; set; }
        public string UNIVERSITY_KEY { get; set; }
        public int MOE_FUND { get; set; }
        public int MOST_FUND { get; set; }
        public int SELF_FUND { get; set; }
        public int OTHER_GOV_FUND { get; set; }
    }
}
