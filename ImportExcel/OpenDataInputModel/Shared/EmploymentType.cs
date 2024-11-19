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
    public class EmploymentType : ValueObject
    {
        public string Id { get; private set; }

        public string Value { get; private set; }

        protected EmploymentType()
        { }

        internal EmploymentType(string id, string value)
        {
            Id = id;
            Value = value;
        }

        public static EmploymentType FullTime() => EmploymentType.FromString("專任");

        public static EmploymentType PartTime() => EmploymentType.FromString("兼任");

        public static EmploymentType NoRegular() => new EmploymentType();

        public static EmploymentType FromString(string value) => new EmploymentType(TransferToId(value), value);

        public const string RegularPattern = "專任|兼任|(?i)Full|(?i)Part";

        private static string TransferToId(string value)
        {
            switch (value)
            {
                case "專任":
                    return "Full";

                case "兼任":
                    return "Part";

                default:
                    return value;
            }
        }

        public IEnumerable<IErrorResult> Validate()
        {
            var result = new List<IErrorResult>();
            if (string.IsNullOrEmpty(Value))
                result.Add(ErrorResult.Validation(nameof(EmploymentType), "專兼任不可為空"));
            if (!Regex.IsMatch(Value, RegularPattern))
                result.Add(ErrorResult.Validation(nameof(EmploymentType), "專兼任無法轉換為正確代碼"));
            return result;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
        }
    }
}