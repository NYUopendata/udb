using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Ulist.Contracts
{
    public class AddAdminTeacherCommand
    {
        public string Year { get; set; }
        public string ExternalId { get; set; }
        public string UniversityName { get; set; }
        public string UnitId { get; set; }
        public string UnitName { get; set; }
        public string TeacherId { get; set; }
        public string Name { get; set; }
        public string Gender { get; set; }
        public string ContractRank { get; set; }
        public string EmploymentType { get; set; }
        public string Secondment { get; set; }
        public string Status { get; set; }
        public string HighestEducationOrganization { get; set; }
        public string HighestEducationDepartment { get; set; }
        public string HighestEducationLevel { get; set; }
        public string Expertise { get; set; }
    }
}
