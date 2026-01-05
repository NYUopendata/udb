using ImportExcel.Kernal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.School
{
    public class DirectorAndSupervisor:ValueObject
    {
        public string DataSource { get; set; }

        public string Year { get; set; }

        public string UniversityId { get; set; }

        public string UniversityName { get; set; }

        public string UniversityKey { get; set; }

        public string CorporateName { get; set; }

        public string JobTitle { get; set; }

        public string Gender { get; set; }

        public string Name { get; set; }

        public string Period { get; set; }

        public string BeginDate { get; set; }

        public string EndDate { get; set; }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return DataSource ;
            yield return Year ;
            yield return UniversityId ;
            yield return UniversityName;
            yield return UniversityKey ;
            yield return CorporateName ;
            yield return JobTitle ;
            yield return Gender ;
            yield return Name ;
            yield return Period ;
            yield return BeginDate ;
            yield return EndDate ;
        }
    }
}