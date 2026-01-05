using ImportExcel.Kernal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdJointDualDegreeStudentsStatistics.Entity
{
    public class CooperationUnit:ValueObject
    {
        public string ChtName { get; private set; }
        public string EngName { get; private set; }

        internal CooperationUnit(string cht,string eng)
        {
            ChtName = string.IsNullOrEmpty(cht)?"無":cht;
            EngName = string.IsNullOrEmpty(eng) ? "N/A" : eng;
        }

        public static CooperationUnit FromValue(string cht, string eng) => new CooperationUnit(cht, eng);

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return ChtName;
            yield return EngName;
        }
    }
}
