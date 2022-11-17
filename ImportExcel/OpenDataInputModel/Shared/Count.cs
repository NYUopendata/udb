using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class Count:ValueObject
    {
        public int Value { get; private set; }
        protected Count() { }
        protected Count(int value)
        {
            Value = value;
        }
        public static Count Parse(int value) => new Count(value);

        public static Count Parse(string value)
        {
            string pattern = @"^\d+$";
            if (!Regex.IsMatch(value, pattern))
                throw new ArgumentException(nameof(value), "Count cannot transfer to integer");
            return new Count(int.Parse(value));
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            throw new NotImplementedException();
        }

        public static implicit operator int(Count count) => count.Value;

        public static implicit operator Count(int value) => new Count(value);
    }
}
