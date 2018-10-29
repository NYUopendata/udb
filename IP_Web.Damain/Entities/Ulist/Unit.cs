using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Entities.Ulist
{
    public class Unit : BaseEntity
    {
        public string ExternalUnitID { get; set; }

        public string UnitName { get; set; }

        public string Email { get; set; }

        public string AreaPhoneNumber { get; set; }

        public string Phone { get; set; }

        public string PhoneExtension { get; set; }

        public string AreaFaxNumber { get; set; }

        public string Fax { get; set; }
        public string WebAddress { get; set; }
    }
}