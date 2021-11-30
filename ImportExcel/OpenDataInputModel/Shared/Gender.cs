using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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

        private static string TransferToId(string value)
        {
            switch(value)
            {
                case "男":
                    return "Male";
                case "女":
                    return "Female";
                default:
                    return value;
            }
        }

        public IEnumerable<ValidationResult> Validate()
        {
            var result = new List<ValidationResult>();
            if (string.IsNullOrEmpty(Value))
                result.Add(ValidationResult.CreateNew(nameof(Gender), "性別不可為空"));
            if (!string.IsNullOrEmpty(Value) && string.IsNullOrEmpty(Id))
                result.Add(ValidationResult.CreateNew(nameof(Gender), "性別無法轉換為正確代碼"));
            return result;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
        }
    }
}
