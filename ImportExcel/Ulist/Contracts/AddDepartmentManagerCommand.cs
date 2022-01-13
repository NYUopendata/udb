using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Ulist.Contracts
{
    public class AddDepartmentManagerCommand
    {
        public string Year { get; set; }
        public string ExternalId { get; set; }
        public string UniversityName { get; set; }
        public string CollegeId { get; set; }
        public string CollegeName { get; set; }
        public string ExternalDepartmentId { get; set; }
        public string ISCEDId { get; set; }
        public string DepartmentName { get; set; }
        public string TeacherId { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public string JobTitle { get; set; }
        public string ContractRank { get; set; }
        public string AreaPhone { get; set; }
        public string Phone { get; set; }
        public string PhoneExtension { get; set; }
        public string AreaFax { get; set; }
        public string Fax { get; set; }
        public string FaxExtension { get; set; }
        public string Email { get; set; }
        public string IsAgency { get; set; }
        public string Agent { get; set; }
    }
}
