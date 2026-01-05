using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdJointDualDegreeStudentsStatistics.Entity
{
    public enum StudyType
    {
        None, Native, Opposite, NativeEarned, OppositeEarned
    }

    public class StudeyDetail : ValueObject
    {
        public Gender Gender { get; private set; }
        public Count NativeCount { get; private set; }
        public Count OppositeCount { get; private set; }
        public Count NativeEarnedCount { get; private set; }
        public Count OppositeEarnedCount { get; private set; }

        internal StudeyDetail(string name, string native, string opposite, string nativeEarned, string oppositeEarned)
        {
            if (Regex.IsMatch(name, @"^Male*"))
                Gender = Gender.Male();
            else
                Gender = Gender.Female();
            NativeCount = Count.FromString(native);
            OppositeCount = Count.FromString(opposite);
            NativeEarnedCount = Count.FromString(nativeEarned);
            OppositeEarnedCount = Count.FromString(oppositeEarned);
        }

        private StudyType SwitchValue(string name)
        {
            foreach (string type in Types.Keys)
            {
                if (name.Contains(type))
                    return Types[type];
            }
            return StudyType.None;
        }

        public static StudeyDetail FromValue(string name, string native, string opposite, string nativeEarned, string oppositeEarned) => new StudeyDetail(name, native, opposite, nativeEarned, oppositeEarned);

        public static Dictionary<string, StudyType> Types => new Dictionary<string, StudyType>()
        {
            {"修讀學生數本國學生",StudyType.Native},
            {"修讀學生數對方學校學生",StudyType.Opposite},
            {"已取得學位之累計學生數本國學生",StudyType.NativeEarned},
            {"已取得學位之累計學生數對方學校學生",StudyType.OppositeEarned},
        };

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Gender;
            yield return NativeCount;
            yield return OppositeCount;
            yield return NativeEarnedCount;
            yield return OppositeEarnedCount;
        }
    }
}
