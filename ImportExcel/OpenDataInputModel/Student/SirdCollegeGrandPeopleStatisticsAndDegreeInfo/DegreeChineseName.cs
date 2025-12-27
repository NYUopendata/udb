using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdCollegeGrandPeopleStatisticsAndDegreeInfo
{
    public class DegreeChineseName
    {
        public string Value { get; private set; }

        protected DegreeChineseName() { }
        internal DegreeChineseName(string value)
        {
            Value = value;
        }

        public static DegreeChineseName NoName() => new DegreeChineseName();

        public static DegreeChineseName FromString(string value) => new DegreeChineseName(value);

        public DegreeChineseName UpdateName(string value)
        {
            Value = value;
            return this;
        }
        public IEnumerable<IErrorResult> Validate()
        {
            var result = new List<IErrorResult>();
            if (string.IsNullOrEmpty(Value))
                result.Add(ErrorResult.Validation(nameof(DegreeChineseName), "學位中文名稱空白"));
            string pattern = "士$";
            if(!Regex.IsMatch(Value,pattern))
                result.Add(ErrorResult.Validation(nameof(DegreeChineseName), "非學位名稱"));
            return result;
        }

        public static implicit operator string(DegreeChineseName name) => name.Value;
    }
}
