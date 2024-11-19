using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class AcademicYear:ValueObject, IValidate
    {
        public int Value { get; private set; }

        protected AcademicYear() { }

        protected AcademicYear(int value)
        {
            Value = value;
        }

        public static AcademicYear NoYear() => new AcademicYear(-1);

        public static AcademicYear FromValue(int value) => new AcademicYear(value);

        public static AcademicYear FromValue(string value)
        {
            string pattern = @"^\d+$";
            if (!Regex.IsMatch(value, pattern))
                throw new ArgumentException(nameof(value), "學年度為數字格式，請確認欄位值");
            return new AcademicYear(int.Parse(value));
        }

        public IEnumerable<IErrorResult> Validate()
        {
            var result = new List<IErrorResult>();
            if (Value < 0)
                result.Add(ErrorResult.Validation(nameof(Value), "數字不可小於0"));
            return result;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }

        public static implicit operator int (AcademicYear year) => year.Value;
    }
}
