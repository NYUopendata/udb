using ImportExcel.Kernal;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudentInternshipSituation.Entity
{
    public class PeriodStat : ValueObject
    {
        public string Id { get; }
        public Gender Gender { get; }
        public Count Count { get; }

        internal PeriodStat( string id ,Gender gender , Count count)
        {
            Id = id;
            Gender = gender;
            Count = count;
        }
        public static PeriodStat FromString(string id, string gender, string value)
            => new PeriodStat(id, Gender.FromValue(gender), Count.FromString(value));
        public override IEnumerable<object> GetAtomicValues()
        {
            throw new NotImplementedException();
        }
    }
}
