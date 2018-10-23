using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IP_Web.Damain.Entities.Report
{
    public class Contact
    {
        public string ReportID { get; set; }
        public string SourceID { get; set; }
        public string Name { get; set; }

        public string Phone { get; set; }

        public string Email { get; set; }
    }
}