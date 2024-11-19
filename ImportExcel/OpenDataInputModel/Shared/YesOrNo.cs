using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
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
            switch(value)
            {
                case "是":
                    Value = "Y";
                    break;
                case "否":
                    Value = "N";
                    break;
                default:
                    Value = value.ToUpper();
                    break;
            }
        }

        public static YesOrNo NoValue() => new YesOrNo("-");

        public static YesOrNo FromString(string value) => new YesOrNo(value);

        public IEnumerable<IErrorResult> Validate()
        {
            var result = new List<IErrorResult>();
            string pattern = "^([YNyn是否-])$";
            if (!Regex.IsMatch(Value,pattern))
                result.Add(ErrorResult.Validation(nameof(YesOrNo), "預設值為-，或值必須是Y 或 N"));
            return result;
        }

        public static implicit operator string(YesOrNo yesOrNo)=>yesOrNo.Value;
        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}
