using ImportExcel.Kernal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdStudentInternshipSituation.Entity
{
    public class TotalHour : ValueObject
    {
        public string Id { get; }
        public decimal Value { get;}
        internal TotalHour(string id, decimal value)
        {
            Id = id;
            Value = value;
        }

        public static TotalHour FromString(string id, string value)
                => new TotalHour(id, decimal.Parse(value));

        public override IEnumerable<object> GetAtomicValues()
        {
            throw new NotImplementedException();
        }
    }
}
