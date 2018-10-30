using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Entities.Ulist
{
    public class ServicePosition : BaseEntity
    {
        public string OrganID { get; set; }

        public Staff Staff { get; set; }

        public string StaffType { get; set; }

        public string JobTile { get; set; }

        public string IsAgent { get; set; }

        public string AgentName { get; set; }

        public string AreaPhoneNumber { get; set; }

        public string Phone { get; set; }

        public string AreaFaxNumber { get; set; }

        public string Fax { get; set; }

        public string Email { get; set; }
    }
}