using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Ulist.Contracts
{
    public class AddUnitCommand
    {
        public string ExternalId { get; set; }
        public string UniversityName { get; set; }
        public string UnitId { get; set; }
        public string Name { get; set; }
        public string UnitType { get; set; }
        public string Url { get; set; }
        public string AreaPhone { get; set; }
        public string Phone { get; set; }
        public string PhoneExtension { get; set; }
        public string AreaFax { get; set; }
        public string Fax { get; set; }
        public string FaxExtension { get; set; }
        public string Email { get; set; }
        public string IsInDependentEngage { get; set; }
        public string IsIndependentResearch { get; set; }

    }
}
