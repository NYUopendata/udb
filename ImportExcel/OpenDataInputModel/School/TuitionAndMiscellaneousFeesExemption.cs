using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.School
{
    public class TuitionAndMiscellaneousFeesExemption
    {
        public TuitionAndMiscellaneousFeesExemption()
        {
            ExemptionKindList = new List<ExemptionKind>();
        }

        public string DataSource { get; set; }

        public string Year { get; set; }

        public string Semester { get; set; }

        public string PeriodKey { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string UniversityKey { get; set; }

        public List<ExemptionKind> ExemptionKindList { get; set; }
    }

    public class ExemptionKind
    {
        public string Kind { get; set; }

        public int Count { get; set; }
    }
}