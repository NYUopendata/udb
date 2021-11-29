using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.DelayGraduation.Entity
{
    public class DelayFactor
    {
        public string Factor { get; private set; }

        public int Count { get; private set; }

        public static int Capacity => Factors.Count();

        internal DelayFactor(string factor, int count) => (Factor, Count) = (SwitchValue(factor), count);

        public static DelayFactor FromValue(string factor, int count) => new DelayFactor(factor, count);

        private string SwitchValue(string factor)
        {
            if (Factors.ContainsKey(factor))
                return Factors[factor];
            else
                return factor;
        }

        public static Dictionary<string, string> Factors => new Dictionary<string, string>
            {
                {"NotEnough","1"},
                {"DoNotPass","2" },
                {"DoubleMajor","3"},
                {"Minor","4"},
                {"CrossSchool","5"},
                {"StudyAbroad","6"},
                {"Other","7"},
                {"TeacherEducationProgram","8"},
                {"Sick","9"},
                {"Personal","10"},
            };
    }
}
