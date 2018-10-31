using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student
{
    public class SirdParticipationStatisticscs
    {
        public SirdParticipationStatisticscs()
        {
            ParticipationList = new List<Participation>();
        }

        public string Year { get; set; }
        public string Period { get; set; }
        public string DataSource { get; set; }

        public string BuildType { get; set; }

        public string UniversityType { get; set; }

        public string UniversityId { get; set; }

        public string UniversityKey { get; set; }

        public string UniversityName { get; set; }

        public string IscedId { get; set; }

        public string DepartmentName { get; set; }

        public string SchoolSystem { get; set; }

        public string InSchool { get; set; }

        public List<Participation> ParticipationList { get; set; }
    }

    public class Participation
    {
        public string Item { get; set; }
        public string Area { get; set; }
        public string Articles { get; set; }
        public int Count { get; set; }
    }
}