using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public delegate string GetPeriodKey(string year,string semester);
    public class Period : ValueObject
    {
        public  string Key { get; private set; }
        public AcademicYear Year { get; private set; }
        public string Semester { get; private set; }

        protected Period() { }
        internal Period(AcademicYear year,string semester)
        {
            Year = year;
            Semester = semester;
        }

        internal Period(string year,string semester,string key=null)
        {
            Year = AcademicYear.FromValue(year);
            Semester = semester;
            Key = key;
        }

        public static Period NoPeriod() => new Period();

        public static Period FromString(string year, string semester, IPeriodQueryService periodQueryService)
        {
            var _semester = Transfer(semester);
            var periodKey = periodQueryService.Find(year, _semester)?.PeriodKey;
            return new Period(year, _semester, periodKey);
         }

        private static string Transfer(string value)
        {
            switch (value)
            {
                case "上":
                    return "1";
                case "下":
                    return  "2";
                default:
                    return value;
            };
        }

        public IEnumerable<IErrorResult> Validate()
        {
            var result = new List<IErrorResult>();
            string pattern = "^([上下12])$";
            if (Year == null | Semester == null)
                result.Add(ErrorResult.Validation(nameof(Period), "學年度、學期為必槙選項"));
            else
            {
                if (!Regex.IsMatch(Semester, pattern))
                    result.Add(ErrorResult.Validation(nameof(Semester), "無法轉換學期，請確認格式"));
                if (string.IsNullOrEmpty(Key))
                    result.Add(ErrorResult.Validation(nameof(Key), "無此學年度學期選項"));
            }
            return result;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Key;
            yield return Year.Value;
            yield return Semester;
        }
    }
}
