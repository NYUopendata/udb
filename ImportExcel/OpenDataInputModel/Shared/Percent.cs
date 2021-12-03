using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class Percent:ValueObject
    {
        public decimal Value { get; private set; }
        protected Percent() { }
        internal Percent(decimal value)
        {
            Value = value;
        }
        public static Percent Parse(decimal value) => new Percent(value);

        public const string PercentPattern = @"^\d{1,3}(\.\d*)?$";
        public static Percent Parse(string value)
        {
            if (!Regex.IsMatch(value, PercentPattern))
                throw new ArgumentException(nameof(value), "Count cannot transfer to decimal");
            return new Percent(decimal.Parse(value));
        }

        public static implicit operator decimal(Percent percent) => percent.Value;

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}
