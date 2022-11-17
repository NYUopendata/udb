using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Ulist.Contracts
{
    public class AddEduSystemCommand
    {
        public string Year { get; set; }
        public string ExternalId { get; set; }
        public string UniversityName { get; set; }
        public string CollegeId { get; set; }
        public string CollegeName { get; set; }
        public string ExternalDepartmentId { get; set; }
        public string ISCEDId { get; set; }
        public string DepartmentName { get; set; }
        public string EduSystemId { get; set; }
        public string EduSystemName { get; set; }
        public string ClassName { get; set; }
        public string RequiredYear { get; set; }
        public string MaxRequiredYear { get; set; }
        public string RequiredCredit { get; set; }
        public string Status { get; set; }
        public string Comment { get; set; }
        public string Additional { get; set; }

        public string SchoolSystemType { get; set; }
    }
}
