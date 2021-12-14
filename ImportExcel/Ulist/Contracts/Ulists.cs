using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.Ulist.Contracts
{
    public static class Ulists
    {
        public static class V1
        {
            public class AddUniversity
            {
                public string Year { get; set; }
                public string ExternalId { get; set; }
                public string  StatId { get; set; }
                public string  ChtName { get; set; }
                public string EngName { get; set; }
                public string BuildType { get; set; }
                public string UniversityType { get; set; }
                public string Url { get; set; }
                public string History { get; set; }
            }
        }
    }
}
