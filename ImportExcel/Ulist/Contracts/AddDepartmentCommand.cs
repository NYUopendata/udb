using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Ulist.Contracts
{
    public class AddDepartmentCommand
    {
        public string Year { get; set; }
        public string ExternalId { get; set; }
        public string StatId { get; set; }
        public string UniversityName { get; set; }
        public string CollegeId { get; set; }
        public string CollegeName { get; set; }
        public string ExternalDepartmentId { get; set; }
        public string ISCEDId { get; set; }
        public string DepartmentName { get; set; }
        public string Url { get; set; }
        public string Email { get; set; }
        public string AreaPhoneNumber { get; set; }
        public string PhoneNumber { get; set; }
        public string PhoneExtension { get; set; }
        public string AreFax { get; set; }
        public string Fax { get; set; }
        public string FaxExtension { get; set; }

    }
}
