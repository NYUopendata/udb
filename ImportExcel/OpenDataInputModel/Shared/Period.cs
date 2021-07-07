using ImportExcel.Queries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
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

        internal Period(string year,string semester,string key)
        {
            Year = AcademicYear.FromValue(year);
            Semester = semester;
            Key = key;
        }

        public static Period NoPeriod() => new Period();

        public static Period FromString(string year, string semester)
        {
            switch(semester)
            {
                case "上":
                    return new Period(AcademicYear.FromValue(year), "1");
                case "下":
                    return new Period(AcademicYear.FromValue(year), "2");
                default:
                    return new Period(AcademicYear.FromValue(year), semester);
            };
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

        public void UpdateYear(string year)
        { 
            Year = AcademicYear.FromValue(year);
            Bind();
        }

        public void UpdateSemester(string semester)
        {
            Semester = Transfer(semester);
            Bind();
        }

        public void Bind()
        {
            if(Year!=null && Semester!=null)
            Key = PeriodQuerySerivce.ActiveService.FindPeriod(Year.Value.ToString(), Semester).Key;
        }
        
        public IEnumerable<ValidationResult> Validate()
        {
            var result = new List<ValidationResult>();
            string pattern = "^([上下12])$";
            if (!Regex.IsMatch(Semester, pattern))
                throw new ArgumentException(nameof(Semester), "無法轉換學期，請確認格式");
            if (string.IsNullOrEmpty(Key))
                result.Add(ValidationResult.CreateNew(nameof(Male), "無此學年度學期選項"));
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
