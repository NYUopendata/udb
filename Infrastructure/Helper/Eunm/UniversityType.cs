using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Helper.Eunm
{
    /// <summary>
    /// Enumeration for university type (Regular/Religious/Tech)
    /// </summary>
    public class UniversityType : Enumeration
    {
        public static readonly UniversityType Regular = new UniversityType(1, "Reg");
        public static readonly UniversityType Religious = new UniversityType(2, "Rel");
        public static readonly UniversityType Tech = new UniversityType(3, "Tech");

        public UniversityType() : base()
        {
        }

        private UniversityType(int value, string displayName) : base(value, displayName)
        {
        }
    }
}
