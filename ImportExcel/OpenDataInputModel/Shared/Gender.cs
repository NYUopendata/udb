using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public class Gender : ValueObject
    {
        public string Id { get; private set; }
        public string Value { get; private set; }

        protected Gender() { }

        internal Gender (string id, string value)
        {
            Id = id;
            Value = value;
        }

        public static Gender FromValue(string value) => new Gender(TransferToId(value), value);

        public static Gender Male() => new Gender("Male", "男");

        public static Gender Female() => new Gender("Female", "女");

        public const string GenderPattern = "男|女|(?i)male|(?i)female|(?i)f|(?i)m";

        private static string TransferToId(string value)
        {
            switch(value.ToLower())
            {
                case "男":
                    return "Male";
                case "女":
                    return "Female";
                case "f":
                    return "Female";
                case "m":
                    return "Male";
                default:
                    return value;
            }
        }

        public IEnumerable<IErrorResult> Validate()
        {
            var result = new List<IErrorResult>();
            if (string.IsNullOrEmpty(Value))
                result.Add(ErrorResult.Validation(nameof(Gender), "性別不可為空"));
            if(!Regex.IsMatch(Value,GenderPattern))
                result.Add(ErrorResult.Validation(nameof(Gender), "性別無法轉換為正確代碼"));
            return result;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
        }
    }
}
