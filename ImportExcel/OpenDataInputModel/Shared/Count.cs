using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
using ImportExcel.Report;
using Infrastructure.Helper.Result;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class Count : ValueObject, IValidate
    {
        public int Value { get; private set; }
        public string OriginalValue { get; private set; }
        protected Count() { }
        internal Count(string origin)
        {
            int.TryParse(origin, out int newValue);
            Value = newValue;
            OriginalValue = origin;
        }
        public static Count FromString(string value)=>new Count(value);

        public override IEnumerable<object> GetAtomicValues()
        {
            throw new NotImplementedException();
        }

        public IEnumerable<IErrorResult> Validate()
        {
            var errors = new List<IErrorResult>();
            string pattern = @"^\d+$";
            if (!Regex.IsMatch(OriginalValue, pattern))
                errors.Add(ErrorResult.Validation(nameof(OriginalValue), "Count cannot transfer to integer"));
            if (Value < 0)
                errors.Add(ErrorResult.Validation(nameof(Value), "數字不可小於0"));
            return errors;
        }

        public static implicit operator int(Count count) => count.Value;

        public static implicit operator Count(string value) => new Count(value);
    }
}
