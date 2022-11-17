using Infrastructure.Helper.Validation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.School.SirdDirectorAndSupervisor
{
    public class Date
    {
        public string Value { get; private set; }

        internal Date (string value)
        {
            Value = value;
        }

        public static Date NoDate() => new Date("2021/10/15");

        public static Date FromValue(string value)
        {
            string periodYear, periodMonth, periodDay = string.Empty;
            if (!string.IsNullOrEmpty(value.ToString()) && Regex.IsMatch(value, RegularExpressPattern.DateTimeNumberFormat))
            {
                DateTime BeginDate = DateTime.FromOADate(double.Parse(value));
                return new Date(BeginDate.ToString("yyyy/MM/dd"));
            }
            if (Regex.IsMatch(value, RegularExpressPattern.AdDateTimeFormat))
            {
                var match = Regex.Match(value, RegularExpressPattern.AdDateTimeFormat, RegexOptions.IgnoreCase);
                var date = $"{match.Groups["year"]}/{match.Groups["month"]}/{match.Groups["date"]}";
                return new Date(date);
            }
            if (Regex.IsMatch(value, RegularExpressPattern.ROCDateTimeFormat))
            {
                periodYear = (int.Parse(value.Substring(0, 3)) + 1911).ToString();
                periodMonth = value.Substring(3, 2);
                periodDay = value.Substring(5, 2);
                return new Date($"{periodYear}/{periodMonth}/{periodDay}");
            }
            return NoDate();
        }

        public static implicit operator string(Date date) => date.Value;
    }
}
