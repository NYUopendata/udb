using IP_Web.Damain.Helper.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Entities.Ulist
{
    public class Staff : IAggregateRoot
    {
        public string RootId => throw new NotImplementedException();

        public string StaffID { get; set; }
        public string StaffType { get; set; }

        public string ExternalStaffID { get; set; }

        public string Name { get; set; }

        public string Gender { get; set; }

        public string ContractRank { get; set; }

        public string Expertisies { get; set; }

        public string EducationSchool { get; set; }

        public string EducationDepartment { get; set; }

        public string EducationDegree { get; set; }

        public string EmployedState { get; set; }

        public string TransferState { get; set; }

        private readonly List<ServicePosition> _ServicePosition = new List<ServicePosition>();
        public List<ServicePosition> ServicePosition => _ServicePosition;
    }
}