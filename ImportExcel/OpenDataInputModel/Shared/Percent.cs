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
        public const string HavetoTime100PercentPattern = @"(^[1]{1}$)|(^0\.\d{2,}$)|(^1\.\d{2,4}$)";
        public const string DoNotTimes100PercentPattern = @"^(?!^[0]{1}|^[1-9](\.\d)?$)\d{1,3}(\.\d+)?|^0$";
        public const string DecimalNumberPattern = @"^-?(0(\.\d+)?|[1-9]\d*(\.\d+)?)$";

        public static Percent Parse(string value, bool isNeedTimes100 = true)
        {
            //var havetoTime100 = Regex.IsMatch(value, HavetoTime100PercentPattern);
            //var doNotTimes100 = Regex.IsMatch(value, DoNotTimes100PercentPattern);
            //if (isNeedTimes100 && doNotTimes100 && havetoTime100)
            //    throw new ArgumentException(nameof(value), $"{value} Count cannot transfer to decimal");
            if (Regex.IsMatch(value, DecimalNumberPattern) is false)
                throw new ArgumentException(nameof(value), $"{value} cannot transfer to decimal");
            try
            {
                var percent = isNeedTimes100 ? new Percent(TransferToPercent(decimal.Parse(value), isNeedTimes100)) 
                    : new Percent(TransferToPercent(decimal.Parse(value)));

                return percent;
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