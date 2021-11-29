using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics
{
    public class Number:Count
    {
        public static Number Create(int count) => new Number(count);
        public static Number NoNumber() => new Number(-1);
        protected Number() { }
        protected Number(int value) : base(value)
        {
        }

        public IEnumerable<ValidationResult> Validate()
        {
            var result = new List<ValidationResult>();
            if (Value < 0)
                result.Add(ValidationResult.CreateNew(nameof(Number), "數字不可小於0"));
            return result;
        }
    }
}
