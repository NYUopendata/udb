using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class Currency : ValueObject
    {
        public decimal Value { get; private set; }
        protected Currency() { }
        protected Currency(decimal value)
        {
            Value = value;
        }
        public static Currency Parse(decimal value) => new Currency(value);

        public static Currency Parse(string value)
        {
            string pattern = @"^[0-9]{1,}([.,][0-9]{1,})?$";
            if (!Regex.IsMatch(value, pattern))
                throw new ArgumentException(nameof(value), "Count cannot transfer to integer");
            return new Currency(decimal.Parse(value));
        }

        public static implicit operator decimal(Currency count) => count.Value;

        public static implicit operator Currency(decimal value) => new Currency(value);

        public override IEnumerable<object> GetAtomicValues()
        {
            throw new NotImplementedException();
        }
    }
}
