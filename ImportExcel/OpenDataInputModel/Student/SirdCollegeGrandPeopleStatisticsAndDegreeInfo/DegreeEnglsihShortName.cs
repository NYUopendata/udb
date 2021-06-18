using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdCollegeGrandPeopleStatisticsAndDegreeInfo
{
    public class DegreeEnglsihShortName
    {
        public string Value { get;private set; }

        internal DegreeEnglsihShortName(string value)
        {
            Value = value;
        }

        public static DegreeEnglsihShortName FromString(string name) => new DegreeEnglsihShortName(name);

        public IEnumerable<ValidationResult> Validate()
        {
            var result = new List<ValidationResult>();
            if (string.IsNullOrEmpty(Value))
                result.Add(ValidationResult.CreateNew(nameof(DegreeChineseName), "學位英文簡稱空白"));
            return result;
        }

        public static implicit operator string (DegreeEnglsihShortName name)=>name.Value;
    }
}
