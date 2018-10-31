using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student
{
    public class SirdFreshmanSourceStatistics
    {
        public SirdFreshmanSourceStatistics()
        {
            FreshmanList = new List<Freshman>();
        }

        public string Year { get; set; }
        public string Period { get; set; }
        public string DataSource { get; set; }

        public string BuildType { get; set; }

        public string UniversityType { get; set; }

        public string UniversityId { get; set; }

        public string UniversityKey { get; set; }

        public string UniversityName { get; set; }

        public string SchoolSystem { get; set; }

        public string County { get; set; }

        public string AdministrativeDistrict { get; set; }

        public List<Freshman> FreshmanList { get; set; }
    }

    public class Freshman
    {
        public string Gender { get; set; }

        public int Count { get; set; }
    }
}