using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher
{
    public class SirdUniversityRegularResearchers
    {
        public SirdUniversityRegularResearchers()
        {
            RegularResearcherList = new List<RegularResearcher>();
        }

        public string Period { get; set; }

        public string DataSource { get; set; }

        public string Year { get; set; }

        public string Semester { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string UniversityKey { get; set; }

        public string NationArea { get; set; }

        public List<RegularResearcher> RegularResearcherList { get; set; }
    }

    public class RegularResearcher
    {
        public string Level { get; set; }

        public int Count { get; set; }
    }
}