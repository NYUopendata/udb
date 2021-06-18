using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdCollegeGrandPeopleStatisticsAndDegreeInfo
{
    public class DegreeChineseName
    {
        public string Value { get; private set; }
        internal DegreeChineseName(string value)
        {
            Value = value;
        }
        public static DegreeChineseName FromString(string value) => new DegreeChineseName(value);
        public IEnumerable<ValidationResult> Validate()
        {
            var result = new List<ValidationResult>();
            if (string.IsNullOrEmpty(Value))
                result.Add(ValidationResult.CreateNew(nameof(DegreeChineseName), "學位中文名稱空白"));
            return result;
        }

        public static implicit operator string(DegreeChineseName name) => name.Value;
    }
}
