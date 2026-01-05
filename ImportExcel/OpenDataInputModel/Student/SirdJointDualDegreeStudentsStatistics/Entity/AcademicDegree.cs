using ImportExcel.Kernal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdJointDualDegreeStudentsStatistics.Entity
{
    public class AcademicDegree:ValueObject
    {
        public string Id { get; private set; }
        public string Value { get; private set; }

        public static int Capacity => Degrees.Count();

        internal AcademicDegree (string value)
        {
            Id = value;
            Value = value;
        }

        public static AcademicDegree FromValue(string value) => new AcademicDegree(SwitchValue(value));

        public static AcademicDegree FromId(string id)=> new AcademicDegree(id);

        private static string SwitchValue(string value)
        {
            if (Degrees.ContainsKey(value))
                return Degrees[value];
            else
                return value;
        }

        public static Dictionary<string, string> Degrees => new Dictionary<string, string>
        {
            {"學士","1" },
            {"碩士","2" },
            {"博士","3" },
            {"學士及碩士","4" },
            {"碩士及博士","5" },
            {"學士及碩士及博士","6" },
            {"副學士","7" },
            {"副學士及學士","8" },
        };

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
        }

    }
}
