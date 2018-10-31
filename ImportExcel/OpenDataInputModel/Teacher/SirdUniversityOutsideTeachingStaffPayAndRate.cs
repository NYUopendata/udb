using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher
{
    public class SirdUniversityOutsideTeachingStaffPayAndRate
    {
        public SirdUniversityOutsideTeachingStaffPayAndRate()
        {
            StaffPayAndRateList = new List<StaffPayAndRate>();
        }

        public string Period { get; set; }

        public string DataSource { get; set; }
        public string Year { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string UniversityKey { get; set; }

        public List<StaffPayAndRate> StaffPayAndRateList { get; set; }
    }

    public class StaffPayAndRate
    {
        public string ContractRank { get; set; }

        public int SalaryAvg { get; set; }

        public decimal CompareRate { get; set; }
    }
}