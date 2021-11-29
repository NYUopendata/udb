using ImportExcel.OpenDataInputModel.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Teacher.StatTeacherReportStatistics
{
    public class Regular : ValueObject
    {
        public string  Id { get; private set; }

        public string Value { get; private set; }

        protected Regular() { }

        internal Regular(string id,string value)
        {
            Id = id;
            Value = value;
        }

        public static Regular FromString(string value) => new Regular(TransferToId(value), value);

        private static string TransferToId(string value)
        {
            switch(value)
            {
                case "專任":
                    return "Full";
                case "兼任":
                    return "Part";
                default:
                    return string.Empty;
            }
        }

        public IEnumerable<ValidationResult> Validate()
        {
            var result = new List<ValidationResult>();
            if (string.IsNullOrEmpty(Value))
                result.Add(ValidationResult.CreateNew(nameof(Regular), "專兼任不可為空"));
            if (!string.IsNullOrEmpty(Value) && string.IsNullOrEmpty(Id))
                result.Add(ValidationResult.CreateNew(nameof(Regular), "專兼任無法轉換為正確代碼"));
            return result;
        }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Id;
            yield return Value;
        }
    }
}
