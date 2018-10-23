using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.ExternalInputModel
{
    public class GraduateCreditStructure
    {
        public string CREDIT_STRUCTURE_KEY { get; set; }
        public int CREDIT_STRUCTURE_SERIAL_KEY { get; set; }
        public string YEAR { get; set; }
        public string SEMESTER { get; set; }
        public string RPT_MST_KEY { get; set; }
        public string UNIVERSITY_ID { get; set; }
        public string UNIVERSITY_NAME { get; set; }
        public string UNIVERSITY_KEY { get; set; }
        public string COLLAGE_NAME { get; set; }
        public string ISCED_ID { get; set; }
        public string DEPARTMENT_ID { get; set; }
        public string DEPARTMENT_NAME { get; set; }
        public string DEP_DET_ID { get; set; }
        public decimal PROFESSION_COMPULSORY { get; set; }
        public decimal PROFESSOPN_ELECTIVE { get; set; }
        public decimal COMMON_COMPULSORY { get; set; }
        public decimal COMMON_ELECTIVE { get; set; }
        public decimal IN_PRACTICAL_COMPULSORY { get; set; }
        public decimal IN_PRACTICAL_ELECTIVE { get; set; }
        public decimal OUTSIDE_PRACTICAL_COMPULSORY { get; set; }
        public decimal OUTSIDE_PRACTICAL_ELECTIVE { get; set; }
        public decimal OTHER { get; set; }
        public decimal TOTAL { get; set; }
    }
}
