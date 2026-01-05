using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Student.SirdCollegeGrandPeopleStatisticsAndDegreeInfo
{
    public class DegreeEnglishName
    {
        public string  Value { get; private set; }

        protected DegreeEnglishName() { }
        internal DegreeEnglishName(string value)
        {
            Value = value;
        }

        public static DegreeEnglishName NoName() => new DegreeEnglishName();

        public static DegreeEnglishName FromString(string name) => new DegreeEnglishName(name);

        public DegreeEnglishName UpdateName(string name)
        {
            Value = name;
            return this;
        }

        public IEnumerable<IErrorResult> Validate()
        {
            var result = new List<IErrorResult>();
            if (string.IsNullOrEmpty(Value))
                result.Add(ErrorResult.Validation(nameof(DegreeEnglishName), "學位英文名稱空白"));
            return result;
        }

        public static implicit operator string (DegreeEnglishName name)=>name.Value;

    }
}
