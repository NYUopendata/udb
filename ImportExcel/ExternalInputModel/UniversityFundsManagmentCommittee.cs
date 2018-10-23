using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.ExternalInputModel
{
    public class UniversityFundsManagmentCommittee
    {
        public string FUNDS_MANAGEMENT_KEY { get; set; }
        public int FUNDS_MANAGEMENT_SERIAL_KEY { get; set; }
        public string YEAR { get; set; }
        public string SEMESTER { get; set; }
        public string RPT_MST_KEY { get; set; }
        public string UNIVERSITY_ID { get; set; }
        public string UNIVERSITY_NAME { get; set; }
        public string UNIVERSITY_KEY { get; set; }
        public string DEPUTY { get; set; }
        public string PERIOD { get; set; }
        public string GENDER { get; set; }
        public int COUNT { get; set; }
        public int MALE_COUNT { get; set; }
        public int FEMALE_COUNT { get; set; }
    }
}
