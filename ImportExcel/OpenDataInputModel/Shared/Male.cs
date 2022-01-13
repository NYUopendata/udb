using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class Male:Count
    {
        public string Gender = nameof(Male);
        public static Male Create(int count) => new Male(count);
        public static Male NoNumber() => new Male(-1);
        protected Male() { }
        protected Male(int value) : base(value)
        {
        }

        public IEnumerable<ValidationResult> Validate()
        {
            var result = new List<ValidationResult>();
            if (Value<0)
                result.Add(ValidationResult.CreateNew(nameof(Male), "數字不可小於0"));
            return result;
        }
    }
}
