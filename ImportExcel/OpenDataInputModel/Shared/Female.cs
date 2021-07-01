using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class Female:Count
    {
        public  string Gender=nameof(Female);
        public static Female Create(int count) => new Female(count);
        public static Female NoNumber() => new Female(-1);
        protected Female() { }
        protected Female(int value) : base(value)
        {
        }

        public IEnumerable<ValidationResult> Validate()
        {
            var result = new List<ValidationResult>();
            if (Value < 0)
                result.Add(ValidationResult.CreateNew(nameof(Male), "數字不可小於0"));
            return result;
        }
    }
}
