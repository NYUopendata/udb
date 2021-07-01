using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class YesOrNo : ValueObject
    {
        public string Value { get; private set; }
        protected YesOrNo() { }
        internal YesOrNo(string value)
        {
            Value = value;
        }

        public static YesOrNo NoValue() => new YesOrNo();

        public static YesOrNo Yes() => new YesOrNo("Y");
        public static YesOrNo No() => new YesOrNo("N");
        public static YesOrNo FromString(string value) => new YesOrNo(value);

        public IEnumerable<ValidationResult> Validate()
        {
            var result = new List<ValidationResult>();
            string pattern = "^([YNyn])$";
            if (!Regex.IsMatch(Value,pattern))
                result.Add(ValidationResult.CreateNew(nameof(YesOrNo), "值必須是Y 或 N"));
            return result;
        }
        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}
