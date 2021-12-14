using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Ulist.Contracts
{
    public class AddCollegeDto
    {
        public string  ExternalId { get; set; }
        public string  StatId { get; set; }

        public string  UniversityName { get; set; }
        public string CollegeId { get; set; }
        public string CollegeName { get; set; }
    }
}
