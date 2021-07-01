using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class AcademicDepartment : ValueObject
    {
        public string ISCED { get; private set; }
        public string Name { get; private set; }
        protected AcademicDepartment() { }
        internal AcademicDepartment(string isced,string name)
        {
            ISCED = isced;
            Name = name;
        }

        public static AcademicDepartment NoDepartment() => new AcademicDepartment();
        public static AcademicDepartment FromString(string isced, string name) => new AcademicDepartment(isced, name);

        public void UpdateId(string id)
        {
            ISCED = id;
        }

        public void UpdateName(string name)
        {
            Name = name;
        }
        public override IEnumerable<object> GetAtomicValues()
        {
            yield return ISCED;
            yield return Name;
        }
    }
}
