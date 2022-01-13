using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudySituation.Entity
{
    public class Situation : ValueObject
    {
        public SituationType Type { get; private set; }
        public Count Count { get; private set; }

        protected Situation(SituationType type, int count)
        {
            Type = type;
            Count = Count.Parse(count);
        }

        public static Situation CreateNew(SituationType type, int count)
            => new Situation(type, count);

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Type;
            yield return Count;
        }
    }
}
