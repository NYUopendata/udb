using ImportExcel.Kernal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class Percent : ValueObject
    {
        public decimal Value { get; private set; }

        protected Percent()
        { }

        internal Percent(decimal value)
        {
            Value = value;
        }

        public static Percent Parse(decimal value) => new Percent(value);

        public const string HavetoTime100PercentPattern = @"(^[1]{1}$)|(^0\.\d{2,}$)|(^1\.\d{2,4}$)";
        public const string DoNotTimes100PercentPattern = @"^(?!^[0]{1}|^[1-9](\.\d)?$)\d{1,3}(\.\d+)?|^0$";

        public static Percent Parse(string value)
        {
            var havetoTime100 = Regex.IsMatch(value, HavetoTime100PercentPattern);
            var doNotTimes100 = Regex.IsMatch(value, DoNotTimes100PercentPattern);
            if (doNotTimes100 && havetoTime100)
                throw new ArgumentException(nameof(value), $"{value} Count cannot transfer to decimal");
            try
            {
                return new Percent(TransferToPercent(decimal.Parse(value), havetoTime100));
            }
            catch (ArgumentException ex)
            {
                return null;
            }
        }

        private static decimal TransferToPercent(decimal number, bool haveTimes = false)
            => Math.Round(haveTimes ? number * 100 : number, 2, MidpointRounding.AwayFromZero);

        public static implicit operator decimal(Percent percent) => percent.Value;

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}