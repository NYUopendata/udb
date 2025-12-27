using ImportExcel.Kernal;
using ImportExcel.Kernal.Error;
using ImportExcel.Report;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ImportExcel.OpenDataInputModel.Shared
{
    public enum StatIdType
    {
        University, Department
    }
    public class StatId : ValueObject, IValidate
    {
        public string Value { get; private set; }

        public StatIdType Type { get; private set; }

        protected StatId() { }
        internal StatId(string statId, StatIdType type)
        {
            Value = statId;
            Type = type;
        }

        public static StatId University(string id)
            => new StatId(id, StatIdType.University);

        public static StatId Department(string id)
            => new StatId(id, StatIdType.Department);

        public IEnumerable<IErrorResult> Validate()
        {
            var errors = new List<IErrorResult>();
            if (string.IsNullOrEmpty(Value))
                errors.Add(ErrorResult.Validation(nameof(StatId), "Stat id must be has value"));
            string pattern;
            switch (Type)
            {
                case StatIdType.University:
                    pattern = @"(^[0-9][AR][0-9]{2}$)|(^[0-9]{4}$)";
                    break;
                case StatIdType.Department:
                    pattern = @"^\d{6,8}$";
                    break;
                default:
                    pattern = string.Empty;
                    break;
            };

            if (string.IsNullOrEmpty(pattern))
                errors.Add(ErrorResult.Validation(nameof(StatId), "Pattern cannot be null"));

            if (!Regex.IsMatch(Value, pattern))
                errors.Add(ErrorResult.Validation(nameof(StatId), $"{Type} StatId has wrong format"));
            return errors;
        }

        public static implicit operator string(StatId statId) => statId.Value;

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
    }
}
