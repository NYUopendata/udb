using ImportExcel.Kernal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.UlistInputModel.Domain
{
    public class UniversityType : Enumeration
    {
        public static UniversityType Regular = new UniversityType(1, nameof(Regular).ToLowerInvariant());
        public static UniversityType Tech = new UniversityType(2, nameof(Tech).ToLowerInvariant());
        public static UniversityType Religion = new UniversityType(3, nameof(Religion).ToLowerInvariant());
        public static UniversityType Open = new UniversityType(4, nameof(Open).ToLowerInvariant());
        public UniversityType(int id, string name) : base(id, name)
        {
        }
    }
}
