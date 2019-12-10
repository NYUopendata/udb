using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Service.ReportVerification.ViewModel
{
    public class AuditResultViewModel
    {
        public int Year { get; private set; }
        public string UniversityName { get; private set; }
        public string Deadline { get; private set; }
        public IEnumerable<QaOpenDataStatFormAuditViewModel> ReportList { get; private set; }

        public AuditResultViewModel(int year,string universityName,string deadline, IEnumerable<QaOpenDataStatFormAuditViewModel> reportlist)
        {
            Year = year;
            UniversityName = universityName;
            Deadline = deadline;
            ReportList = reportlist;
        }
    }
}
