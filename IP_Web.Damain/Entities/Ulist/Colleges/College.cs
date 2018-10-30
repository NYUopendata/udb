using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Entities.Ulist
{
    public class College : Organize
    {
        public string StatUniverstityID { get; set; }

        private readonly List<Department> _Department = new List<Department>();
        public List<Department> Department => _Department;
    }
}