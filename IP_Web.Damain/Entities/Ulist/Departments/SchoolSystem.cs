using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Entities.Ulist
{
    public class SchoolSystem : BaseEntity
    {
        public string DepartmentKey { get; set; }
        public string SchoolSystemID { get; set; }

        public string SchoolSystemName { get; set; }

        public string ClassName { get; set; }

        public string Status { get; set; }

        public string Degree { get; set; }

        public decimal MaxRequiredCredit { get; set; }

        public decimal RequireCredit { get; set; }

        public decimal MaxRequiredYear { get; set; }

        public decimal RequiredYear { get; set; }

        public string Remark { get; set; }
    }
}