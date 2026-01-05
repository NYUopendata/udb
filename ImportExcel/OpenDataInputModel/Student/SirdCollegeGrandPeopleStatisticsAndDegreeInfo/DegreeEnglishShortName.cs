using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdCollegeGrandPeopleStatisticsAndDegreeInfo
{
    public class DegreeEnglishShortName
    {
        public string Value { get;private set; }

        protected DegreeEnglishShortName() { }

        internal DegreeEnglishShortName(string value)
        {
            Value = value;
        }

        public static DegreeEnglishShortName NoName() => new DegreeEnglishShortName();

        public static DegreeEnglishShortName FromString(string name) => new DegreeEnglishShortName(name);

        public DegreeEnglishShortName UpdateName(string name)
        {
            Value = name;
            return this;
        }

        public IEnumerable<IErrorResult> Validate()
        {
            var result = new List<IErrorResult>();
            if (string.IsNullOrEmpty(Value))
                result.Add(ErrorResult.Validation(nameof(DegreeChineseName), "學位英文簡稱空白"));
            return result;
        }

        public static implicit operator string (DegreeEnglishShortName name)=>name.Value;
    }
}
