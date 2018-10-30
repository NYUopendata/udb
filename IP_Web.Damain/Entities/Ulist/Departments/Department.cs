using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Entities.Ulist
{
    public class Department : Organize
    {
        public string StatUniverstityID { get; set; }

        public string IscedID { get; set; }

        public string StatDepartmentID { get; set; }

        public string ExtenalDepartmentID { get; set; }

        private readonly List<SchoolSystem> _SchoolSystem = new List<SchoolSystem>();
        public List<SchoolSystem> SchoolSystem => _SchoolSystem;
    }
}